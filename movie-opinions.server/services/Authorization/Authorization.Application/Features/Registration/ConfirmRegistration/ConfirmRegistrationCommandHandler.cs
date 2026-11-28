using Authorization.Application.Abstractions.AggregateChanges;
using Authorization.Application.Abstractions.Clock;
using Authorization.Application.Abstractions.Events;
using Authorization.Application.Abstractions.Orchestrator;
using Authorization.Application.Abstractions.Persistence;
using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Contracts.Common;
using Authorization.Application.Contracts.Notifications;
using Authorization.Application.Features.Registration.ConfirmRegistration.Errors;
using Authorization.Application.Features.Registration.ConfirmRegistration.Handler;
using Authorization.Application.Services.Orchestration.Enums;
using Authorization.Domain.Common.Enums;
using Authorization.Domain.Results;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.UsersPendingRegistration.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Registration.ConfirmRegistration
{
    /// <summary>
    /// Підтверджує реєстрацію та зберігає користувача і його сесію.
    ///
    /// (Confirms registration and persists the user and their session.)
    /// </summary>
    /// <remarks>
    /// HTTP-виклики виконуються між локальними транзакціями. Обробники AggregateChanges
    /// мають працювати зі спільними з'єднанням і транзакцією UnitOfWork та лише зберігати зміни.
    ///
    /// (HTTP calls run between local transactions. AggregateChanges handlers must use
    /// the UnitOfWork connection and transaction and perform persistence operations only.)
    /// </remarks>
    public class ConfirmRegistrationCommandHandler
        : IRequestHandler<ConfirmRegistrationCommand, Result<ConfirmRegistrationResponse<Guid>>>
    {
        private static readonly TimeSpan RecoveryTimeout = TimeSpan.FromSeconds(10);
        private static readonly TimeSpan ProcessingTimeout = TimeSpan.FromSeconds(30);

        private readonly ConfirmRegistrationPreconditions _confirmRegistrationPreconditions;
        private readonly ConfirmRegistrationPreparation _confirmRegistrationPreparation;

        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserPendingRegistrationWriteRepository _userPendingRegistrationWriteRepository;
        private readonly IUserWriteRepository _userWriteRepository;

        private readonly IClock _clock;
        private readonly IOrchestrator<ConfirmRegistrationContext> _orchestrator;
        private readonly IAggregateChangesDispatcher _aggregateChangesDispatcher;
        private readonly IDomainEventDispatcher _domainEventDispatcher;
        private readonly ILogger<ConfirmRegistrationCommandHandler> _logger;

        /// <summary>
        /// Приймає компоненти підготовки, збереження, інтеграцій і обробки подій підтвердження.
        ///
        /// (Accepts confirmation preparation, persistence, integration, and event-handling components.)
        /// </summary>
        public ConfirmRegistrationCommandHandler(
            ConfirmRegistrationPreconditions confirmRegistrationPreconditions,
            ConfirmRegistrationPreparation confirmRegistrationPreparation,
            IUnitOfWork unitOfWork,
            IUserPendingRegistrationWriteRepository userPendingRegistrationWriteRepository,
            IUserWriteRepository userWriteRepository,
            IClock clock,
            IOrchestrator<ConfirmRegistrationContext> orchestrator,
            IAggregateChangesDispatcher aggregateChangesDispatcher,
            IDomainEventDispatcher domainEventDispatcher,
            ILogger<ConfirmRegistrationCommandHandler> logger)
        {
            _confirmRegistrationPreconditions = confirmRegistrationPreconditions;
            _confirmRegistrationPreparation = confirmRegistrationPreparation;
            _unitOfWork = unitOfWork;
            _userPendingRegistrationWriteRepository = userPendingRegistrationWriteRepository;
            _userWriteRepository = userWriteRepository;
            _clock = clock;
            _orchestrator = orchestrator;
            _aggregateChangesDispatcher = aggregateChangesDispatcher;
            _domainEventDispatcher = domainEventDispatcher;
            _logger = logger;
        }

        /// <summary>
        /// Координує підготовку, захоплення потоку, інтеграції та фінальне збереження підтвердженої реєстрації.
        ///
        /// (Coordinates preparation, flow claiming, integrations, and final persistence of a confirmed
        /// registration.)
        /// </summary>
        /// <remarks>
        /// Підготовка використовує токен скасування запиту.
        /// Перехід у Processing, інтеграції, фінальне збереження та події
        /// виконуються зі спільним незалежним токеном із власним таймаутом.
        /// Доменні події передаються після успішного commit.
        ///
        /// (Preparation uses the request cancellation token.
        /// The transition to Processing, integrations, final persistence, and events
        /// use one independent token with its own timeout.
        /// Domain events are dispatched after a successful commit.)
        /// </remarks>
        /// <returns>
        /// Дані створеної сесії або очікувані помилки, зокрема необхідність окремого відновлення.
        ///
        /// (The created session data or expected errors, including the need for separate recovery.)
        /// </returns>
        public async Task<Result<ConfirmRegistrationResponse<Guid>>> Handle(
            ConfirmRegistrationCommand command,
            CancellationToken cancellationToken = default)
        {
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

            var processingResult = await StartProcessingAsync(
                pendingRegistrationId,
                registrationToken,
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

            var integrationResult = await _orchestrator.RunIntegrationsAsync(
                context,
                processingToken
            );

            if (integrationResult.IsFailure)
            {
                var errors = integrationResult.ExecutionErrors
                    .Concat(integrationResult.CompensationErrors)
                    .ToList();

                if (integrationResult.Outcome == OrchestrationOutcome.FailedAndCompensated)
                {
                    var recoveryResult = await ReturnRegistrationToActiveAsync(
                        pendingRegistrationId,
                        registrationToken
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

                    LogRecoveryRequired(
                        pendingRegistrationId,
                        newUser,
                        "ExternalCompensation"
                    );
                }

                return Result<ConfirmRegistrationResponse<Guid>>.Failure(errors);
            }

            var persistenceResult = await PersistUserAsync(
                pendingRegistrationId,
                registrationToken,
                newUser,
                processingToken
            );

            if (persistenceResult.IsFailure)
            {
                LogRecoveryRequired(
                    pendingRegistrationId,
                    newUser,
                    "FinalFlowValidation"
                );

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

            newUser.ClearAggregateChanges();

            await _domainEventDispatcher.DispatchAsync(
                newUser.DomainEvents,
                processingToken
            );

            newUser.ClearDomainEvents();

            var response = ConfirmRegistrationResponse.Success(
                newUser.Id,
                newUser.Role,
                preparationResult.Value.TokenResponse.AccessToken,
                preparationResult.Value.TokenResponse.UserRefreshToken.RefreshToken.Value
            );

            return Result<ConfirmRegistrationResponse<Guid>>.Success(response);
        }

        /// <summary>
        /// У короткій транзакції завантажує потік під блокуванням і зберігає доменний перехід у Processing.
        ///
        /// (Loads the flow under a lock in a short transaction and persists the domain transition to Processing.)
        /// </summary>
        /// <remarks>
        /// Пошук виконується за початковим flow token; час для доменної перевірки отримується після читання під
        /// блокуванням.
        ///
        /// (The original flow token is used for lookup; the domain-operation time is read after the locked read.)
        /// </remarks>
        private async Task<Result> StartProcessingAsync(
            UserPendingRegistrationId pendingRegistrationId,
            RegistrationFlowToken registrationToken,
            CancellationToken cancellationToken = default)
        {
            return await _unitOfWork.ExecuteAsync(async ct =>
            {
                var pending = await _userPendingRegistrationWriteRepository.GetByTokenForUpdateAsync(
                    registrationToken,
                    ct
                );

                if (pending is null)
                {
                    return Result.Failure(ConfirmRegistrationErrors.NotFoundToken<ConfirmRegistrationCommandHandler>());
                }

                var startResult = pending.StartProcessing(
                    registrationToken,
                    _clock.UtcNow
                );

                if (startResult.IsFailure)
                {
                    return startResult;
                }

                await _userPendingRegistrationWriteRepository.UpdateAsync(
                    pending,
                    ct
                );

                return Result.Success();
            }, cancellationToken);
        }

        /// <summary>
        /// Повторно завантажує потік під блокуванням і зберігає його повернення в Active після успішних
        /// компенсацій.
        ///
        /// (Reloads the flow under a lock and persists its return to Active after successful compensations.)
        /// </summary>
        /// <remarks>
        /// Відновлення має окремий токен скасування та не подовжує строк дії реєстрації.
        ///
        /// (Recovery has its own cancellation token and does not extend the registration lifetime.)
        /// </remarks>
        private async Task<Result> ReturnRegistrationToActiveAsync(
            UserPendingRegistrationId pendingRegistrationId,
            RegistrationFlowToken registrationToken)
        {
            using var recoveryCancellation = new CancellationTokenSource(RecoveryTimeout);

            return await _unitOfWork.ExecuteAsync(async ct =>
            {
                var pending = await _userPendingRegistrationWriteRepository.GetByTokenForUpdateAsync(
                    registrationToken,
                    ct
                );

                if (pending is null)
                {
                    return Result.Failure(
                        ConfirmRegistrationErrors.NotFoundToken<ConfirmRegistrationCommandHandler>()
                    );
                }

                var returnResult = pending.ReturnToActive(
                    registrationToken,
                    _clock.UtcNow
                );

                if (returnResult.IsFailure)
                {
                    return returnResult;
                }

                await _userPendingRegistrationWriteRepository.UpdateAsync(
                    pending,
                    ct
                );

                return Result.Success();
            }, recoveryCancellation.Token);
        }

        /// <summary>
        /// Атомарно зберігає користувача та зміни його агрегату й видаляє незавершену реєстрацію.
        ///
        /// (Atomically persists the user and aggregate changes and deletes the pending registration.)
        /// </summary>
        /// <remarks>
        /// Перед записами виконується свіже читання під блокуванням і доменний Complete для початкового токена.
        /// Обробники AggregateChanges використовують цю саму транзакцію.
        ///
        /// (Before writing, a fresh locked read and domain Complete validate the original token. AggregateChanges
        /// handlers use this same transaction.)
        /// </remarks>
        private Task<Result> PersistUserAsync(
            UserPendingRegistrationId pendingRegistrationId,
            RegistrationFlowToken registrationToken,
            User newUser,
            CancellationToken cancellationToken = default)
        {
            return _unitOfWork.ExecuteAsync(async ct =>
            {
                var pending = await _userPendingRegistrationWriteRepository.GetByTokenForUpdateAsync(
                    registrationToken,
                    ct
                );

                if (pending is null)
                {
                    return Result.Failure(
                        ConfirmRegistrationErrors.NotFoundToken<ConfirmRegistrationCommandHandler>()
                    );
                }

                var completePending = pending.Complete(
                    registrationToken,
                    _clock.UtcNow
                );

                if (completePending.IsFailure)
                {
                    return Result.Failure(completePending.Errors);
                }

                await _userWriteRepository.CreateUserAsync(
                    newUser,
                    ct
                );

                await _aggregateChangesDispatcher.DispatchAsync(
                    newUser.AggregateChanges,
                    ct
                );

                await _userPendingRegistrationWriteRepository.DeleteAsync(
                    pending.Id,
                    ct
                );

                return Result.Success();
            }, cancellationToken);
        }

        /// <summary>
        /// Записує критичну діагностику етапу, на якому реєстрація потребує окремого відновлення.
        ///
        /// (Logs critical diagnostics for the stage at which registration requires separate recovery.)
        /// </summary>
        /// <remarks>
        /// Журнал містить ідентифікатори реєстрації та користувача, але не секретні токени.
        ///
        /// (The log includes registration and user IDs, but no secret tokens.)
        /// </remarks>
        private void LogRecoveryRequired(
            UserPendingRegistrationId pendingRegistrationId,
            User newUser,
            string stage)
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
