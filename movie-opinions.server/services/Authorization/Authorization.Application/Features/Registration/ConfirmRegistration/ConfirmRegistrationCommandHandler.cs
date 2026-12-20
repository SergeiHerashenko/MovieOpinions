using Authorization.Application.Abstractions.Clock;
using Authorization.Application.Abstractions.Events;
using Authorization.Application.Abstractions.Orchestrator;
using Authorization.Application.Contracts.Common;
using Authorization.Application.Contracts.Notifications;
using Authorization.Application.Features.Registration.ConfirmRegistration.Errors;
using Authorization.Application.Features.Registration.ConfirmRegistration.Orchestration;
using Authorization.Application.Features.Registration.ConfirmRegistration.Preparation;
using Authorization.Application.Orchestration.Enums;
using Authorization.Domain.Common.Enums;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.UsersPendingRegistration.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Registration.ConfirmRegistration
{
    internal class ConfirmRegistrationCommandHandler
        : IRequestHandler<ConfirmRegistrationCommand, Result<ConfirmRegistrationResponse<Guid>>>
    {
        private static readonly TimeSpan ProcessingTimeout = TimeSpan.FromSeconds(30);

        private readonly ConfirmRegistrationPreconditions _confirmRegistrationPreconditions;
        private readonly ConfirmRegistrationPreparation _confirmRegistrationPreparation;
        private readonly ConfirmRegistrationTransactions _confirmRegistrationTransactions;
        private readonly IClock _clock;
        private readonly IOrchestrator<ConfirmRegistrationContext> _orchestrator;
        private readonly IDomainEventDispatcher _domainEventDispatcher;
        private readonly ILogger<ConfirmRegistrationCommandHandler> _logger;

        public ConfirmRegistrationCommandHandler(
            ConfirmRegistrationPreconditions confirmRegistrationPreconditions,
            ConfirmRegistrationPreparation confirmRegistrationPreparation,
            ConfirmRegistrationTransactions confirmRegistrationTransactions,
            IClock clock,
            IOrchestrator<ConfirmRegistrationContext> orchestrator,
            IDomainEventDispatcher domainEventDispatcher,
            ILogger<ConfirmRegistrationCommandHandler> logger)
        {
            _confirmRegistrationPreconditions = confirmRegistrationPreconditions;
            _confirmRegistrationPreparation = confirmRegistrationPreparation;
            _confirmRegistrationTransactions = confirmRegistrationTransactions;
            _clock = clock;
            _orchestrator = orchestrator;
            _domainEventDispatcher = domainEventDispatcher;
            _logger = logger;
        }

        public async Task<Result<ConfirmRegistrationResponse<Guid>>> Handle(
            ConfirmRegistrationCommand command,
            CancellationToken cancellationToken = default)
        {
            var now = _clock.UtcNow;

            var preconditionsResult = await _confirmRegistrationPreconditions.EnsureCanProceedAsync(
                command.RegistrationToken,
                cancellationToken
            );

            if (preconditionsResult.IsFailure)
            {
                return Result<ConfirmRegistrationResponse<Guid>>.Failure(preconditionsResult.Errors);
            }

            var registrationToken = preconditionsResult.Value;

            cancellationToken.ThrowIfCancellationRequested();

            var preparationResult = await _confirmRegistrationPreparation.PrepareAsync(
                registrationToken,
                command.VerificationValue,
                now,
                cancellationToken
            );

            if (preparationResult.IsFailure)
            {
                return Result<ConfirmRegistrationResponse<Guid>>.Failure(preparationResult.Errors);
            }

            cancellationToken.ThrowIfCancellationRequested();

            var newUser = preparationResult.Value.User;
            var pendingRegistrationId = preparationResult.Value.Pending.Id;

            var channel = newUser.Login.Type == LoginType.Email
                ? CommunicationChannel.Email
                : CommunicationChannel.Phone;

            var context = ConfirmRegistrationContext.Create(
                newUser.Id,
                newUser.Login,
                newUser.Role,
                channel,
                NotificationType.ConfirmRegistration
            );

            cancellationToken.ThrowIfCancellationRequested();

            using var processingCancellation = new CancellationTokenSource(ProcessingTimeout);

            var processingToken = processingCancellation.Token;

            var processingResult = await _confirmRegistrationTransactions.StartProcessingAsync(
                pendingRegistrationId,
                registrationToken,
                now,
                processingToken
            );

            if (processingResult.IsFailure)
            {
                return Result<ConfirmRegistrationResponse<Guid>>.Failure(processingResult.Errors);
            }

            _logger.LogInformation(
                "Registration confirmation processing started. PendingRegistrationId: {PendingRegistrationId}, " +
                "UserId: {UserId}.",
                pendingRegistrationId.Value,
                newUser.Id.Value
            );

            var integrationResult = await _orchestrator.RunIntegrationsAsync(context, processingToken);

            if (integrationResult.IsFailure)
            {
                var errors = integrationResult.ExecutionErrors
                    .Concat(integrationResult.CompensationErrors)
                    .ToList();

                if (integrationResult.Outcome == OrchestrationOutcome.FailedAndCompensated)
                {
                    var recoveryResult = await _confirmRegistrationTransactions.ReturnRegistrationToActiveAsync(
                        pendingRegistrationId,
                        registrationToken,
                        now
                    );

                    if (recoveryResult.IsSuccess)
                    {
                        _logger.LogWarning(
                            "Registration integrations failed and were compensated. " +
                            "Pending registration returned to Active. " +
                            "PendingRegistrationId: {PendingRegistrationId}, " +
                            "UserId: {UserId}, ErrorCodes: {ErrorCodes}.",
                            pendingRegistrationId.Value,
                            newUser.Id.Value,
                            string.Join(", ", integrationResult.ExecutionErrors
                                .Select(error => error.Code)
                                .Distinct()
                            )
                        );
                    }
                    else
                    {
                        _logger.LogError(
                            "Pending registration could not be returned to Active. " +
                            "PendingRegistrationId: {PendingRegistrationId}, " +
                            "UserId: {UserId}, ErrorCodes: {ErrorCodes}.",
                            pendingRegistrationId.Value,
                            newUser.Id.Value,
                            string.Join(", ", recoveryResult.Errors
                                .Select(error => error.Code)
                                .Distinct()
                            )
                        );
                    }

                    errors.AddRange(recoveryResult.Errors);
                }
                else
                {
                    errors.Add(ConfirmRegistrationErrors.RecoveryRequired<ConfirmRegistrationCommandHandler>());

                    LogRecoveryRequired(pendingRegistrationId, newUser, "ExternalCompensation");
                }

                return Result<ConfirmRegistrationResponse<Guid>>.Failure(errors);
            }

            var persistenceResult = await _confirmRegistrationTransactions.CompleteAsync(
                pendingRegistrationId,
                registrationToken,
                newUser,
                now,
                processingToken
            );

            if (persistenceResult.IsFailure)
            {
                LogRecoveryRequired(pendingRegistrationId, newUser, "FinalFlowValidation");

                return Result<ConfirmRegistrationResponse<Guid>>.Failure(
                    persistenceResult.Errors.Append(
                        ConfirmRegistrationErrors.RecoveryRequired<ConfirmRegistrationCommandHandler>()
                    )
                );
            }

            _logger.LogInformation(
                "Registration committed. UserId: {UserId}, PendingRegistrationId: {PendingRegistrationId}.",
                newUser.Id.Value,
                pendingRegistrationId.Value
            );

            await _domainEventDispatcher.DispatchAsync(newUser.DomainEvents, processingToken);

            newUser.ClearDomainEvents();

            var response = ConfirmRegistrationResponse.Success(
                newUser.Id,
                newUser.Role,
                preparationResult.Value.TokenResponse.AccessToken,
                preparationResult.Value.TokenResponse.UserRefreshToken.RefreshToken.Value
            );

            return Result<ConfirmRegistrationResponse<Guid>>.Success(response);
        }

        private void LogRecoveryRequired(UserPendingRegistrationId pendingRegistrationId, User newUser, string stage)
        {
            _logger.LogCritical(
                "Registration recovery required at {Stage}. " +
                "PendingRegistrationId: {PendingRegistrationId}, UserId: {UserId}.",
                stage,
                pendingRegistrationId.Value,
                newUser.Id.Value
            );
        }
    }
}
