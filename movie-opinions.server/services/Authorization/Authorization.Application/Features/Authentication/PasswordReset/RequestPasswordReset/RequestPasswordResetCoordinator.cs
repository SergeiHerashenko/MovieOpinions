using Authorization.Application.Abstractions.AggregateChanges;
using Authorization.Application.Abstractions.Clock;
using Authorization.Application.Abstractions.Events;
using Authorization.Application.Abstractions.Persistence;
using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Abstractions.Services;
using Authorization.Application.Common.Errors;
using Authorization.Application.Common.RateLimiting;
using Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset.Interfaces;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.Users.Entities.UsersPasswordReset;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset
{
    /// <summary>
    /// Координує початок відновлення пароля для електронної пошти та номера телефону.
    ///
    /// (Coordinates password reset initiation for email addresses and phone numbers.)
    /// </summary>
    /// <remarks>
    /// Застосовує обмеження частоти запитів, делегує бізнес-правила агрегату User і зберігає зміни в одному
    /// Unit of Work. Доменні події публікуються після успішного завершення транзакції.
    ///
    /// (Applies rate limiting, delegates business rules to the User aggregate, and persists changes in one
    /// Unit of Work. Domain events are published after the transaction completes successfully.)
    /// </remarks>
    internal sealed class RequestPasswordResetCoordinator : IRequestPasswordResetCoordinator
    {
        private readonly IRequestRateLimitService _requestRateLimitService;
        private readonly IUserWriteRepository _userWriteRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IClock _clock;
        private readonly IAggregateChangesDispatcher _aggregateChangesDispatcher;
        private readonly IDomainEventDispatcher _domainEventDispatcher;
        private readonly ILogger<RequestPasswordResetCoordinator> _logger;

        /// <summary>
        /// Ініціалізує залежності спільного сценарію відновлення пароля.
        ///
        /// (Initializes the shared password reset workflow dependencies.)
        /// </summary>
        /// <param name="requestRateLimitService">
        /// Сервіс обмеження частоти прикладних запитів.
        ///
        /// (The application request rate-limiting service.)
        /// </param>
        /// <param name="userWriteRepository">
        /// Репозиторій завантаження користувача з блокуванням для запису.
        ///
        /// (The repository that loads a user with a write lock.)
        /// </param>
        /// <param name="clock">
        /// Джерело поточного часу UTC.
        ///
        /// (The current UTC time source.)
        /// </param>
        /// <param name="unitOfWork">
        /// Межа транзакції запису змін агрегату.
        ///
        /// (The transaction boundary for persisting aggregate changes.)
        /// </param>
        /// <param name="aggregateChangesDispatcher">
        /// Диспетчер збереження змін агрегату.
        ///
        /// (The dispatcher for persisting aggregate changes.)
        /// </param>
        /// <param name="domainEventDispatcher">
        /// Диспетчер доменних подій.
        ///
        /// (The domain event dispatcher.)
        /// </param>
        /// <param name="logger">
        /// Логер діагностики сценарію.
        ///
        /// (The workflow diagnostics logger.)
        /// </param>
        public RequestPasswordResetCoordinator(
            IRequestRateLimitService requestRateLimitService,
            IUserWriteRepository userWriteRepository,
            IClock clock,
            IUnitOfWork unitOfWork,
            IAggregateChangesDispatcher aggregateChangesDispatcher,
            IDomainEventDispatcher domainEventDispatcher,
            ILogger<RequestPasswordResetCoordinator> logger)
        {
            _requestRateLimitService = requestRateLimitService;
            _userWriteRepository = userWriteRepository;
            _clock = clock;
            _unitOfWork = unitOfWork;
            _aggregateChangesDispatcher = aggregateChangesDispatcher;
            _domainEventDispatcher = domainEventDispatcher;
            _logger = logger;
        }

        /// <summary>
        /// Створює запит на відновлення пароля в межах транзакційного сценарію.
        ///
        /// (Creates a password reset request within the transactional workflow.)
        /// </summary>
        /// <param name="login">
        /// Перевірений доменний логін користувача.
        ///
        /// (The validated domain user login.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Створена сутність UserPasswordReset або очікувані помилки сценарію.
        ///
        /// (The created UserPasswordReset entity or expected workflow errors.)
        /// </returns>
        /// <remarks>
        /// Час операції отримується після блокування користувача. Домен вирішує, чи дозволено створити запит
        /// або замінити прострочений. У разі успіху зміни агрегату зберігаються до публікації доменних подій.
        /// Успіх не підтверджує доставку сповіщення.
        ///
        /// (The operation time is obtained after locking the user. The domain determines whether a request can
        /// be created or an expired request replaced. On success, aggregate changes are persisted before domain
        /// events are published. Success does not confirm notification delivery.)
        /// </remarks>
        public async Task<Result<UserPasswordReset>> ProcessAsync(
            Login login,
            CancellationToken cancellationToken = default)
        {
            var rateLimitResult = await _requestRateLimitService.EnsureAllowedAsync(
                RateLimitAction.RequestResetPassword,
                login.Value,
                cancellationToken
            );

            if (rateLimitResult.IsFailure)
            {
                return Result<UserPasswordReset>.Failure(rateLimitResult.Errors);
            }

            cancellationToken.ThrowIfCancellationRequested();

            var resetPasswordResult = await _unitOfWork.ExecuteAsync(async ct =>
            {
                var user = await _userWriteRepository.GetByLoginForUpdateAsync(login, ct);

                if (user is null)
                {
                    return Result<(User user, UserPasswordReset reset)>.Failure(
                        ApplicationUserErrors.UserNotFound<RequestPasswordResetCoordinator>()
                    );
                }

                var now = _clock.UtcNow;

                var resetResult = user.RequestPasswordReset(now);

                if (resetResult.IsFailure)
                {
                    return Result<(User user, UserPasswordReset reset)>.Failure(resetResult.Errors);
                }

                await _aggregateChangesDispatcher.DispatchAsync(user.AggregateChanges, ct);

                user.ClearAggregateChanges();

                return Result<(User user, UserPasswordReset reset)>.Success((user, resetResult.Value));
            }, cancellationToken);

            if (resetPasswordResult.IsFailure)
            {
                _logger.LogInformation(
                    "Password reset request rejected. LoginType: {LoginType}, ErrorCodes: {ErrorCodes}.",
                    login.Type,
                    string.Join(", ", resetPasswordResult.Errors
                        .Select(error => error.Code)
                        .Distinct()
                    )
                );

                return Result<UserPasswordReset>.Failure(resetPasswordResult.Errors);
            }

            var (updatedUser, resetPassword) = resetPasswordResult.Value;

            _logger.LogInformation(
                "Reset password saved. ResetPasswordId: {ResetPasswordId}, " +
                "LoginType: {LoginType}.",
                resetPassword.Id.Value,
                login.Type
            );

            await _domainEventDispatcher.DispatchAsync(updatedUser.DomainEvents, cancellationToken);

            updatedUser.ClearDomainEvents();

            return Result<UserPasswordReset>.Success(resetPassword);
        }
    }
}
