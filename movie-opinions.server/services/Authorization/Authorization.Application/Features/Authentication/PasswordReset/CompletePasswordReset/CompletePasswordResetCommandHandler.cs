using Authorization.Application.Abstractions.AggregateChanges;
using Authorization.Application.Abstractions.Clock;
using Authorization.Application.Abstractions.Events;
using Authorization.Application.Abstractions.Persistence;
using Authorization.Application.Abstractions.Persistence.ReadRepositories;
using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Abstractions.Security;
using Authorization.Application.Abstractions.Services;
using Authorization.Application.Abstractions.Services.PasswordServices;
using Authorization.Application.Common.Errors;
using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Application.Common.RateLimiting;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects.PasswordUser;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.Users.Entities.UsersPasswordReset.Errors;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.PasswordResetFlowTokens;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.PasswordResetFlowTokens.Errors;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.UserPasswordResetIds;
using Authorization.Domain.Users.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Text;

namespace Authorization.Application.Features.Authentication.PasswordReset.CompletePasswordReset
{
    /// <summary>
    /// Координує завершення відновлення пароля за ідентифікатором підтвердженого запиту та секретним токеном.
    ///
    /// (Coordinates password reset completion using the verified request identifier and secret token.)
    /// </summary>
    /// <remarks>
    /// Виконує попередню перевірку запиту, обмеження частоти та хешування нового пароля до відкриття
    /// транзакції. У транзакції спочатку блокує користувача, потім запис відновлення, перевіряє
    /// належність запису та делегує зміну пароля домену. Зберігає зміни агрегату в межах транзакції
    /// й публікує доменні події після її успішного завершення.
    ///
    /// (Performs preliminary request validation, rate limiting, and new-password hashing before
    /// opening the transaction. Within the transaction, locks the user first and then the reset
    /// record, checks record ownership, and delegates the password change to the domain.
    /// Persists aggregate changes within the transaction and publishes domain events after commit.)
    /// </remarks>
    internal class CompletePasswordResetCommandHandler : IRequestHandler<CompletePasswordResetCommand, Result>
    {
        private readonly IRequestRateLimitService _requestRateLimitService;
        private readonly IClock _clock;
        private readonly IUserPasswordResetReadRepository _userPasswordResetReadRepository;
        private readonly IPasswordCreationService _passwordCreationService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserWriteRepository _userWriteRepository;
        private readonly IUserPasswordResetWriteRepository _userPasswordResetWriteRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IAggregateChangesDispatcher _aggregateChangesDispatcher;
        private readonly IDomainEventDispatcher _domainEventDispatcher;
        private readonly ILogger<CompletePasswordResetCommandHandler> _logger;

        /// <summary>
        /// Ініціалізує обробник завершення відновлення пароля необхідними прикладними залежностями.
        ///
        /// (Initializes the password reset completion handler with the required application dependencies.)
        /// </summary>
        /// <param name="requestRateLimitService">
        /// Сервіс перевірки обмеження частоти запитів.
        ///
        /// (The request rate-limit checking service.)
        /// </param>
        /// <param name="clock">
        /// Джерело поточного часу.
        ///
        /// (The current time provider.)
        /// </param>
        /// <param name="userPasswordResetReadRepository">
        /// Репозиторій попереднього читання запитів на відновлення пароля.
        ///
        /// (The repository for preliminary password reset request reads.)
        /// </param>
        /// <param name="passwordCreationService">
        /// Сервіс валідації та підготовки нового доменного пароля.
        ///
        /// (The service for validating and preparing a new domain password.)
        /// </param>
        /// <param name="unitOfWork">
        /// Межа транзакційного збереження змін.
        ///
        /// (The transactional persistence boundary.)
        /// </param>
        /// <param name="userWriteRepository">
        /// Репозиторій завантаження агрегату користувача з блокуванням.
        ///
        /// (The repository for loading the user aggregate with a write lock.)
        /// </param>
        /// <param name="userPasswordResetWriteRepository">
        /// Репозиторій завантаження запиту на відновлення пароля з блокуванням.
        ///
        /// (The repository for loading the password reset request with a write lock.)
        /// </param>
        /// <param name="passwordHasher">
        /// Провайдер перевірки відповідності пароля переданому хешу.
        ///
        /// (The provider for verifying a password against the supplied hash.)
        /// </param>
        /// <param name="aggregateChangesDispatcher">
        /// Диспетчер змін агрегату для їх транзакційного збереження.
        ///
        /// (The aggregate change dispatcher for transactional persistence.)
        /// </param>
        /// <param name="domainEventDispatcher">
        /// Диспетчер доменних подій після успішного завершення транзакції.
        ///
        /// (The domain event dispatcher used after a successful commit.)
        /// </param>
        /// <param name="logger">
        /// Журнал діагностичної інформації сценарію.
        ///
        /// (The workflow diagnostics logger.)
        /// </param>
        public CompletePasswordResetCommandHandler(
            IRequestRateLimitService requestRateLimitService,
            IClock clock,
            IUserPasswordResetReadRepository userPasswordResetReadRepository,
            IPasswordCreationService passwordCreationService,
            IUnitOfWork unitOfWork,
            IUserWriteRepository userWriteRepository,
            IUserPasswordResetWriteRepository userPasswordResetWriteRepository,
            IPasswordHasher passwordHasher,
            IAggregateChangesDispatcher aggregateChangesDispatcher,
            IDomainEventDispatcher domainEventDispatcher,
            ILogger<CompletePasswordResetCommandHandler> logger)
        {
            _requestRateLimitService = requestRateLimitService;
            _clock = clock;
            _userPasswordResetReadRepository = userPasswordResetReadRepository;
            _passwordCreationService = passwordCreationService;
            _unitOfWork = unitOfWork;
            _userWriteRepository = userWriteRepository;
            _userPasswordResetWriteRepository = userPasswordResetWriteRepository;
            _passwordHasher = passwordHasher;
            _aggregateChangesDispatcher = aggregateChangesDispatcher;
            _domainEventDispatcher = domainEventDispatcher;
            _logger = logger;
        }

        /// <summary>
        /// Завершує відновлення пароля, перевіряючи токен та актуальність запиту, готуючи новий пароль
        /// і застосовуючи доменну операцію ConfirmResetPassword.
        ///
        /// (Completes password reset by validating the token and request activity, preparing the new password,
        /// and applying the ConfirmResetPassword domain operation.)
        /// </summary>
        /// <remarks>
        /// Для обмеження частоти використовується хеш секретного токена замість його відкритого значення.
        /// Домен повторно перевіряє доступ, поточний запит і токен під блокуванням, забороняє повторне
        /// використання поточного пароля та завершує всі refresh-токени у разі успіху.
        /// Токен, пароль і хеш пароля не записуються до журналу.
        ///
        /// (Rate limiting uses a digest of the secret token instead of its plaintext value.
        /// Under the lock, the domain rechecks access, the current request, and the token, rejects reuse
        /// of the current password, and terminates all refresh tokens on success.
        /// The token, password, and password hash are not logged.)
        /// </remarks>
        /// <param name="command">
        /// Команда з ідентифікатором запиту, токеном і новим паролем.
        ///
        /// (The command carrying the request identifier, token, and new password.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Успіх завершення відновлення пароля або очікувані помилки сценарію.
        ///
        /// (Successful password reset completion or expected workflow errors.)
        /// </returns>
        public async Task<Result> Handle(
            CompletePasswordResetCommand command,
            CancellationToken cancellationToken = default)
        {
            var passwordResetFlowTokenResult = PasswordResetFlowToken.Parse(command.PasswordResetFlowToken);

            if (passwordResetFlowTokenResult.IsFailure)
            {
                _logger.LogInformation(
                    "Password reset completion rejected during token validation. ErrorCodes: {ErrorCodes}.",
                    string.Join(", ", passwordResetFlowTokenResult.Errors.Select(error => error.Code).Distinct())
                );

                return Result.Failure(passwordResetFlowTokenResult.Errors);
            }

            var passwordResetFlowToken = passwordResetFlowTokenResult.Value;

            var rateLimitIdentifier = Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(passwordResetFlowToken.Value))
            );

            var rateLimitResult = await _requestRateLimitService.EnsureAllowedAsync(
                RateLimitAction.CompletePasswordReset,
                rateLimitIdentifier,
                cancellationToken
            );

            if (rateLimitResult.IsFailure)
            {
                return Result.Failure(rateLimitResult.Errors);
            }

            var userPasswordResetIdResult = UserPasswordResetId.Parse(command.ResetPasswordId);

            if (userPasswordResetIdResult.IsFailure)
            {
                _logger.LogInformation(
                    "Password reset completion rejected during identifier validation. ErrorCodes: {ErrorCodes}.",
                    string.Join(", ", userPasswordResetIdResult.Errors.Select(error => error.Code).Distinct())
                );

                return Result.Failure(userPasswordResetIdResult.Errors);
            }

            var resetPasswordId = userPasswordResetIdResult.Value;

            var resetPassword = await _userPasswordResetReadRepository.GetActiveByIdAsync(
                resetPasswordId,
                cancellationToken
            );

            if (resetPassword is null)
            {
                _logger.LogInformation(
                    "Password reset completion rejected. " +
                    "Reason: ResetPasswordNotFound, " +
                    "ResetPasswordId: {ResetPasswordId}.",
                    resetPasswordId.Value
                );

                return Result.Failure(PasswordResetErrors.NotFoundReset<CompletePasswordResetCommandHandler>());
            }

            if (!resetPassword.IsActive(_clock.UtcNow))
            {
                _logger.LogInformation(
                    "Password reset completion rejected. " +
                    "Reason: ResetPasswordExpired, " +
                    "ResetPasswordId: {ResetPasswordId}.",
                    resetPasswordId.Value
                );

                return Result.Failure(PasswordResetErrors.ExpiredReset<CompletePasswordResetCommandHandler>());
            }

            if (!resetPassword.PasswordResetFlowToken.Equals(passwordResetFlowToken))
            {
                _logger.LogInformation(
                    "Password reset completion rejected. Reason: TokenMismatch, ResetPasswordId: {ResetPasswordId}.",
                    resetPasswordId.Value
                );

                return Result.Failure(
                    PasswordResetFlowTokenErrors.ResetTokenMismatch<CompletePasswordResetCommandHandler>()
                );
            }

            var plainPasswordResult = PlainPassword.Create(command.NewPassword);

            if (plainPasswordResult.IsFailure)
            {
                _logger.LogInformation(
                    "Password reset completion rejected during password validation. " +
                    "ResetPasswordId: {ResetPasswordId}, ErrorCodes: {ErrorCodes}.",
                    resetPasswordId.Value,
                    string.Join(", ", plainPasswordResult.Errors.Select(error => error.Code).Distinct())
                );

                return Result.Failure(plainPasswordResult.Errors);
            }

            var plainPassword = plainPasswordResult.Value;

            var passwordResult = _passwordCreationService.Create(command.NewPassword);

            if (passwordResult.IsFailure)
            {
                return Result.Failure(passwordResult.Errors);
            }

            var password = passwordResult.Value;

            var completePassword = await _unitOfWork.ExecuteAsync(async ct =>
            {
                var user = await _userWriteRepository.GetByIdForUpdateAsync(resetPassword.UserId, ct);

                if (user is null)
                {
                    return Result<User>.Failure(
                        ApplicationUserErrors.UserNotFound<CompletePasswordResetCommandHandler>()
                    );
                }

                var currentReset = await _userPasswordResetWriteRepository.GetActiveByIdForUpdateAsync(
                    resetPasswordId,
                    ct
                );

                if (currentReset is null)
                {
                    return Result<User>.Failure(
                        PasswordResetErrors.NotFoundReset<CompletePasswordResetCommandHandler>()
                    );
                }

                if (!currentReset.UserId.Equals(user.Id))
                {
                    throw ApplicationDataInconsistencyException
                        .IdentityMismatch<CompletePasswordResetCommandHandler, UserId, Guid>(
                            nameof(currentReset.UserId),
                            user.Id,
                            currentReset.UserId,
                            OperationType.Read,
                            context: new Dictionary<string, object>
                            {
                                ["ResetPasswordId"] = currentReset.Id.Value
                            }
                        );
                }

                var now = _clock.UtcNow;

                var completeReset = user.ConfirmResetPassword(
                    passwordResetFlowToken,
                    currentReset.Id,
                    plainPassword,
                    password,
                    _passwordHasher.VerifyPassword,
                    now
                );

                if (completeReset.IsFailure)
                {
                    return Result<User>.Failure(completeReset.Errors);
                }

                await _aggregateChangesDispatcher.DispatchAsync(user.AggregateChanges, ct);

                user.ClearAggregateChanges();

                return Result<User>.Success(user);
            }, cancellationToken);

            if (completePassword.IsFailure)
            {
                _logger.LogInformation(
                    "Password reset completion failed. " +
                    "UserId: {UserId}, ResetPasswordId: {ResetPasswordId}, ErrorCodes: {ErrorCodes}.",
                    resetPassword.UserId.Value,
                    resetPasswordId.Value,
                    string.Join(", ", completePassword.Errors.Select(error => error.Code).Distinct())
                );

                return Result.Failure(completePassword.Errors);
            }

            var updatedUser = completePassword.Value;

            _logger.LogInformation(
                "Password reset completed successfully. UserId: {UserId}, ResetPasswordId: {ResetPasswordId}.",
                updatedUser.Id.Value,
                resetPasswordId.Value
            );

            await _domainEventDispatcher.DispatchAsync(updatedUser.DomainEvents, cancellationToken);

            updatedUser.ClearDomainEvents();

            return Result.Success();
        }
    }
}
