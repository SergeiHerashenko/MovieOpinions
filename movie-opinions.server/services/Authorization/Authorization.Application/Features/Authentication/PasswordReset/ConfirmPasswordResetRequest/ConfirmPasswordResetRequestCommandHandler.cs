using Authorization.Application.Abstractions.AggregateChanges;
using Authorization.Application.Abstractions.Clock;
using Authorization.Application.Abstractions.Events;
using Authorization.Application.Abstractions.Persistence;
using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Abstractions.Services.AccessService;
using Authorization.Application.Common.Errors;
using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Application.Common.Models;
using Authorization.Application.Features.Authentication.PasswordReset.ConfirmPasswordResetRequest.Marker;
using Authorization.Application.Features.Authentication.PasswordReset.ConfirmPasswordResetRequest.Models;
using Authorization.Application.Features.Authentication.PasswordReset.ConfirmPasswordResetRequest.Preparation;
using Authorization.Application.Services.AccessServices.Models;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Entities.UsersPasswordReset.Errors;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.PasswordResetFlowTokens;
using Authorization.Domain.Users.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Authentication.PasswordReset.ConfirmPasswordResetRequest
{
    /// <summary>
    /// Координує підтвердження запиту на відновлення пароля та отримання токена для наступного етапу.
    ///
    /// (Coordinates password reset request confirmation and retrieval of the token for the subsequent step.)
    /// </summary>
    /// <remarks>
    /// Виконує зовнішню верифікацію до транзакції. Під блокуванням повторно перевіряє запит та доступ
    /// користувача. Зберігає зміни від перевірки доступу незалежно від її результату і публікує доменні
    /// події після commit. Не змінює пароль.
    ///
    /// (Performs external verification before the transaction. Rechecks the request and user access under a
    /// lock. Persists access-check changes regardless of the outcome and dispatches domain events after
    /// commit. Does not change the password.)
    /// </remarks>
    internal class ConfirmPasswordResetRequestCommandHandler
        : IRequestHandler<
            ConfirmPasswordResetRequestCommand,
            Result<AccessAwareResponse<Guid, ConfirmPasswordResetRequestResponse>>>
    {
        private readonly ConfirmPasswordResetRequestPreconditions _confirmPasswordResetRequestPreconditions;
        private readonly ConfirmPasswordResetRequestPreparation _confirmPasswordResetRequestPreparation;
        private readonly IClock _clock;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserWriteRepository _userWriteRepository;
        private readonly IUserPasswordResetWriteRepository _userPasswordResetWriteRepository;
        private readonly IAccessService<IConfirmPasswordResetRequestMarker> _accessService;
        private readonly IAggregateChangesDispatcher _aggregateChangesDispatcher;
        private readonly IDomainEventDispatcher _domainEventDispatcher;
        private readonly ILogger<ConfirmPasswordResetRequestCommandHandler> _logger;

        /// <summary>
        /// Приймає компоненти перевірки, транзакції, доступу, збереження змін та обробки доменних подій.
        ///
        /// (Accepts components for validation, transaction management, access checks, change persistence, and
        /// domain event processing.)
        /// </summary>
        /// <param name="confirmPasswordResetRequestPreconditions">
        /// Компонент попередньої перевірки ідентифікатора та обмеження частоти.
        ///
        /// (The preliminary identifier validation and rate limiting component.)
        /// </param>
        /// <param name="confirmPasswordResetRequestPreparation">
        /// Компонент підготовки запиту та зовнішньої верифікації.
        ///
        /// (The request preparation and external verification component.)
        /// </param>
        /// <param name="clock">
        /// Джерело поточного часу UTC.
        ///
        /// (The current UTC time source.)
        /// </param>
        /// <param name="unitOfWork">
        /// Межа транзакційної роботи.
        ///
        /// (The transactional work boundary.)
        /// </param>
        /// <param name="userWriteRepository">
        /// Репозиторій завантаження користувача з блокуванням.
        ///
        /// (The repository for loading a user with a write lock.)
        /// </param>
        /// <param name="userPasswordResetWriteRepository">
        /// Репозиторій завантаження запиту з блокуванням.
        ///
        /// (The repository for loading a password reset request with a write lock.)
        /// </param>
        /// <param name="accessService">
        /// Сервіс перевірки доступу для сценарію підтвердження запиту.
        ///
        /// (The access service for the request confirmation workflow.)
        /// </param>
        /// <param name="aggregateChangesDispatcher">
        /// Диспетчер транзакційних змін агрегату.
        ///
        /// (The transactional aggregate change dispatcher.)
        /// </param>
        /// <param name="domainEventDispatcher">
        /// Диспетчер доменних подій після транзакції.
        ///
        /// (The post-transaction domain event dispatcher.)
        /// </param>
        /// <param name="logger">
        /// Журнал діагностики сценарію.
        ///
        /// (The workflow diagnostic logger.)
        /// </param>
        public ConfirmPasswordResetRequestCommandHandler(
            ConfirmPasswordResetRequestPreconditions confirmPasswordResetRequestPreconditions,
            ConfirmPasswordResetRequestPreparation confirmPasswordResetRequestPreparation,
            IClock clock,
            IUnitOfWork unitOfWork,
            IUserWriteRepository userWriteRepository,
            IUserPasswordResetWriteRepository userPasswordResetWriteRepository,
            IAccessService<IConfirmPasswordResetRequestMarker> accessService,
            IAggregateChangesDispatcher aggregateChangesDispatcher,
            IDomainEventDispatcher domainEventDispatcher,
            ILogger<ConfirmPasswordResetRequestCommandHandler> logger)
        {
            _confirmPasswordResetRequestPreconditions = confirmPasswordResetRequestPreconditions;
            _confirmPasswordResetRequestPreparation = confirmPasswordResetRequestPreparation;
            _clock = clock;
            _unitOfWork = unitOfWork;
            _userWriteRepository = userWriteRepository;
            _userPasswordResetWriteRepository = userPasswordResetWriteRepository;
            _accessService = accessService;
            _aggregateChangesDispatcher = aggregateChangesDispatcher;
            _domainEventDispatcher = domainEventDispatcher;
            _logger = logger;
        }

        /// <summary>
        /// Підтверджує право користувача отримати токен сценарію відновлення пароля.
        ///
        /// (Confirms the user eligibility to obtain the password reset flow token.)
        /// </summary>
        /// <remarks>
        /// Час підготовки та час транзакційної перевірки фіксуються окремо. Очікувана відмова в доступі не
        /// скасовує збереження змін, створених перевіркою доступу; при недоступному користувачі токен не
        /// повертається.
        ///
        /// (Preparation and transaction check times are captured separately. An expected access denial does not
        /// prevent persistence of access-check changes; no token is returned to a user who is denied access.)
        /// </remarks>
        /// <param name="command">
        /// Команда підтвердження запиту на відновлення пароля.
        ///
        /// (The password reset request confirmation command.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Токен сценарію при успішному підтвердженні, відмова з деталями доступу або очікувані помилки.
        ///
        /// (The flow token upon successful confirmation, a detailed access denial, or expected errors.)
        /// </returns>
        public async Task<Result<AccessAwareResponse<Guid, ConfirmPasswordResetRequestResponse>>> Handle(
            ConfirmPasswordResetRequestCommand command,
            CancellationToken cancellationToken = default)
        {
            var preconditionsResult = await _confirmPasswordResetRequestPreconditions.EnsureCanProceedAsync(
                command.ResetPasswordId,
                cancellationToken
            );

            if (preconditionsResult.IsFailure)
            {
                return Result<AccessAwareResponse<Guid, ConfirmPasswordResetRequestResponse>>.Failure(
                    preconditionsResult.Errors
                );
            }

            var resetPasswordId = preconditionsResult.Value;

            cancellationToken.ThrowIfCancellationRequested();

            var preparationTime = _clock.UtcNow;

            var preparationResult = await _confirmPasswordResetRequestPreparation.PrepareAsync(
                resetPasswordId,
                command.VerificationValue,
                preparationTime,
                cancellationToken
            );

            if (preparationResult.IsFailure)
            {
                return Result<AccessAwareResponse<Guid, ConfirmPasswordResetRequestResponse>>.Failure(
                    preparationResult.Errors
                );
            }

            cancellationToken.ThrowIfCancellationRequested();

            var confirmPasswordResetRequestResult = await _unitOfWork.ExecuteAsync(async ct =>
            {
                var user = await _userWriteRepository.GetByIdForUpdateAsync(preparationResult.Value, ct);

                if (user is null)
                {
                    return ConfirmPasswordResetTransactionResult.Failure(
                        user,
                        ApplicationUserErrors.UserNotFound<ConfirmPasswordResetRequestCommandHandler>()
                    );
                }

                var userPasswordReset = await _userPasswordResetWriteRepository.GetActiveByIdForUpdateAsync(
                    resetPasswordId,
                    ct
                );

                if (userPasswordReset is null)
                {
                    return ConfirmPasswordResetTransactionResult.Failure(
                        user,
                        PasswordResetErrors.NotFoundReset<ConfirmPasswordResetRequestCommandHandler>()
                    );
                }

                var now = _clock.UtcNow;

                if (!userPasswordReset.UserId.Equals(user.Id))
                {
                    throw ApplicationDataInconsistencyException
                        .IdentityMismatch<ConfirmPasswordResetRequestCommandHandler, UserId, Guid>(
                            nameof(userPasswordReset.UserId),
                            user.Id,
                            userPasswordReset.UserId,
                            OperationType.Read,
                            context: new Dictionary<string, object>
                            {
                                ["ResetPasswordId"] = userPasswordReset.Id.Value
                            }
                        );
                }

                if (!userPasswordReset.IsActive(now))
                {
                    return ConfirmPasswordResetTransactionResult.Failure(
                        user,
                        PasswordResetErrors.ExpiredReset<ConfirmPasswordResetRequestCommandHandler>()
                    );
                }

                var accessResult = _accessService.CheckUserAccess(user, now);

                if (user.AggregateChanges.Count > 0)
                {
                    await _aggregateChangesDispatcher.DispatchAsync(user.AggregateChanges, ct);

                    user.ClearAggregateChanges();
                }

                if (accessResult.OperationResult.IsFailure)
                {
                    if (accessResult.Details is NoAccessDetails<Guid>)
                    {
                        return ConfirmPasswordResetTransactionResult.Failure(user, accessResult.OperationResult.Errors);
                    }

                    var response = AccessAwareResponse<Guid, PasswordResetFlowToken>.Denied(
                        accessResult.OperationResult.Errors,
                        accessResult.Details
                    );

                    return ConfirmPasswordResetTransactionResult.WithResponse(user, response);
                }

                var token = AccessAwareResponse<Guid, PasswordResetFlowToken>.Success(
                    userPasswordReset.PasswordResetFlowToken
                );

                return ConfirmPasswordResetTransactionResult.WithResponse(user, token);
            }, cancellationToken);

            var updatedUser = confirmPasswordResetRequestResult.User;

            if (updatedUser is not null && updatedUser.DomainEvents.Count > 0)
            {
                await _domainEventDispatcher.DispatchAsync(updatedUser.DomainEvents, cancellationToken);

                updatedUser.ClearDomainEvents();
            }

            var transactionResponse = confirmPasswordResetRequestResult.Response;
            var userId = confirmPasswordResetRequestResult.User?.Id.Value;

            if (transactionResponse.IsFailure)
            {
                _logger.LogInformation(
                    "Password reset request confirmation failed. " +
                    "UserId: {UserId}, ResetPasswordId: {ResetPasswordId}, ErrorCodes: {ErrorCodes}.",
                    userId,
                    resetPasswordId.Value,
                    string.Join(", ", transactionResponse.Errors.Select(error => error.Code).Distinct())
                );

                return Result<AccessAwareResponse<Guid, ConfirmPasswordResetRequestResponse>>.Failure(
                    transactionResponse.Errors
                );
            }

            switch (transactionResponse.Value)
            {
                case AccessAwareResponse<Guid, PasswordResetFlowToken>.SuccessResponse success:
                    {
                        _logger.LogInformation(
                            "Password reset request confirmation succeeded. " +
                            "UserId: {UserId}, ResetPasswordId: {ResetPasswordId}.",
                            userId,
                            resetPasswordId.Value
                        );

                        var response = AccessAwareResponse<Guid, ConfirmPasswordResetRequestResponse>.Success(
                            new ConfirmPasswordResetRequestResponse(success.Details.Value)
                        );

                        return Result<AccessAwareResponse<Guid, ConfirmPasswordResetRequestResponse>>.Success(
                            response
                        );
                    }

                case AccessAwareResponse<Guid, PasswordResetFlowToken>.DeniedResponse denied:
                    {
                        _logger.LogInformation(
                            "Password reset request confirmation denied. " +
                            "UserId: {UserId}, ResetPasswordId: {ResetPasswordId}, " +
                            "DetailsType: {DetailsType}, ErrorCodes: {ErrorCodes}.",
                            userId,
                            resetPasswordId.Value,
                            denied.Details.GetType().Name,
                            string.Join(", ", denied.Errors.Select(error => error.Code).Distinct())
                        );

                        var response = AccessAwareResponse<Guid, ConfirmPasswordResetRequestResponse>.Denied(
                            denied.Errors,
                            denied.Details
                        );

                        return Result<AccessAwareResponse<Guid, ConfirmPasswordResetRequestResponse>>.Success(
                            response
                        );
                    }

                default:
                    throw ApplicationInvalidOperationException
                        .UnsupportedValue<ConfirmPasswordResetRequestCommandHandler>(
                            nameof(transactionResponse),
                            OperationType.Read
                        );
            }
        }
    }
}
