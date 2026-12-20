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
    /// <summary>
    /// Координує сценарій підтвердження та завершення реєстрації користувача.
    ///
    /// (Coordinates user registration confirmation and completion.)
    /// </summary>
    /// <remarks>
    /// Початкові перевірки, підготовка, перехід у Processing,
    /// зовнішні інтеграції та фінальне збереження є окремими етапами.
    /// Повернення в Active дозволене лише після підтвердженої компенсації зовнішніх кроків.
    ///
    /// (Preconditions, preparation, transition to Processing, external integrations,
    /// and final persistence are separate stages.
    /// Return to Active is allowed only after confirmed compensation of external steps.)
    /// </remarks>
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

        /// <summary>
        /// Приймає виконавців етапів підтвердження, джерело часу, диспетчер подій та журнал діагностики.
        ///
        /// (Accepts confirmation stage executors, a time source, event dispatcher, and diagnostics logger.)
        /// </summary>
        /// <param name="confirmRegistrationPreconditions">
        /// Перевірки токена та обмежень частоти підтвердження.
        ///
        /// (The confirmation token and rate-limit preconditions.)
        /// </param>
        /// <param name="confirmRegistrationPreparation">
        /// Підготовка незавершеної реєстрації, користувача та сесії.
        ///
        /// (The pending-registration, user, and session preparation.)
        /// </param>
        /// <param name="confirmRegistrationTransactions">
        /// Транзакційні переходи стану й фінальне збереження.
        ///
        /// (The transactional state transitions and final persistence.)
        /// </param>
        /// <param name="clock">
        /// Джерело поточного часу.
        ///
        /// (The current-time source.)
        /// </param>
        /// <param name="orchestrator">
        /// Оркестратор зовнішніх інтеграцій підтвердження.
        ///
        /// (The confirmation external-integration orchestrator.)
        /// </param>
        /// <param name="domainEventDispatcher">
        /// Диспетчер доменних подій після завершення транзакції.
        ///
        /// (The post-transaction domain event dispatcher.)
        /// </param>
        /// <param name="logger">
        /// Журнал діагностичної інформації операції.
        ///
        /// (The operation diagnostics logger.)
        /// </param>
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

        /// <summary>
        /// Підтверджує код реєстрації, координує створення зовнішніх
        /// даних і зберігає користувача та його сесію.
        ///
        /// (Confirms the registration code, coordinates external resource
        /// creation, and persists the user and session.)
        /// </summary>
        /// <param name="command">
        /// Команда прикладного сценарію.
        ///
        /// (The application workflow command.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Успішна відповідь із даними користувача та токенами або
        /// очікувані помилки, зокрема необхідність відновлення.
        ///
        /// (A successful response with user data and tokens or
        /// expected errors, including a recovery requirement.)
        /// </returns>
        /// <remarks>
        /// Після останньої перевірки скасування пряме виконання отримує власний 30-секундний бюджет.
        /// Технічні винятки фінального збереження або повернення в Active логуються та передаються вище;
        /// невідомий commit не компенсується навмання.
        /// Доменні події передаються після успішного збереження користувача.
        ///
        /// (After the final cancellation check, forward execution receives its own 30-second budget.
        /// Technical exceptions during final persistence or return to Active are logged and rethrown;
        /// an unknown commit is not blindly compensated.
        /// Domain events are dispatched after successful user persistence.)
        /// </remarks>
        public async Task<Result<ConfirmRegistrationResponse<Guid>>> Handle(
            ConfirmRegistrationCommand command,
            CancellationToken cancellationToken = default)
        {
            // Фіксуємо один час для доменних операцій поточного сценарію.
            // Capture one timestamp for the domain operations in this workflow.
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

                // Повернення в Active дозволено лише після підтвердженої компенсації.
                // Return to Active is allowed only after confirmed compensation.
                if (integrationResult.Outcome == OrchestrationOutcome.FailedAndCompensated)
                {
                    Result recoveryResult;

                    try
                    {
                        recoveryResult = await _confirmRegistrationTransactions.ReturnRegistrationToActiveAsync(
                            pendingRegistrationId,
                            registrationToken,
                            now
                        );
                    }
                    catch (Exception exception)
                    {
                        LogRecoveryRequired(pendingRegistrationId, newUser, "ReturnToActive", exception);

                        throw;
                    }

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

                        errors.Add(ConfirmRegistrationErrors.RecoveryRequired<ConfirmRegistrationCommandHandler>());

                        LogRecoveryRequired(pendingRegistrationId, newUser, "ReturnToActive");
                    }

                    errors.AddRange(recoveryResult.Errors);
                }
                else
                {
                    errors.Add(ConfirmRegistrationErrors.RecoveryRequired<ConfirmRegistrationCommandHandler>());

                    LogRecoveryRequired(pendingRegistrationId, newUser, "ExternalIntegration");
                }

                return Result<ConfirmRegistrationResponse<Guid>>.Failure(errors);
            }

            Result persistenceResult;

            try
            {
                persistenceResult = await _confirmRegistrationTransactions.CompleteAsync(
                    pendingRegistrationId,
                    registrationToken,
                    newUser,
                    now,
                    processingToken
                );
            }
            catch (Exception exception)
            {
                // Не знаємо фактичного результату локальної транзакції; лише фіксуємо контекст винятку.
                // The actual local transaction outcome is not established; record the exception context only.
                LogRecoveryRequired(pendingRegistrationId, newUser, "FinalPersistence", exception);

                throw;
            }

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

        /// <summary>
        /// Записує критичну діагностику сценарію, стан якого потребує перевірки або відновлення.
        ///
        /// (Logs critical diagnostics for a workflow requiring state inspection or recovery.)
        /// </summary>
        /// <param name="pendingRegistrationId">
        /// Очікуваний ідентифікатор незавершеної реєстрації.
        ///
        /// (The expected pending-registration identifier.)
        /// </param>
        /// <param name="newUser">
        /// Підготовлений агрегат нового користувача.
        ///
        /// (The prepared new user aggregate.)
        /// </param>
        /// <param name="stage">
        /// Назва етапу, на якому потрібна перевірка стану сценарію.
        ///
        /// (The stage requiring workflow state inspection.)
        /// </param>
        /// <param name="exception">
        /// Перехоплений виняток або null, якщо повернуто очікувану помилку.
        ///
        /// (The caught exception, or null for a returned expected error.)
        /// </param>
        /// <remarks>
        /// Лог містить ідентифікатори та етап, але сам по собі
        /// не відновлює стан і не підтверджує відсутність commit.
        ///
        /// (The log records identifiers and the stage but does
        /// not itself recover state or establish absence of commit.)
        /// </remarks>
        private void LogRecoveryRequired(
            UserPendingRegistrationId pendingRegistrationId,
            User newUser,
            string stage,
            Exception? exception = null)
        {
            _logger.LogCritical(
                exception,
                "Registration recovery required at {Stage}. " +
                "PendingRegistrationId: {PendingRegistrationId}, UserId: {UserId}.",
                stage,
                pendingRegistrationId.Value,
                newUser.Id.Value
            );
        }
    }
}
