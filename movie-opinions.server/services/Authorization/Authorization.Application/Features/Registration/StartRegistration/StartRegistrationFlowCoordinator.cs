using Authorization.Application.Abstractions.Clock;
using Authorization.Application.Abstractions.Events;
using Authorization.Application.Abstractions.Persistence;
using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Abstractions.RateLimiting;
using Authorization.Application.Abstractions.Security;
using Authorization.Application.Abstractions.UserContext;
using Authorization.Application.Common.RateLimiting;
using Authorization.Application.Features.Registration.StartRegistration.Errors;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Common.ValueObjects.PasswordUser;
using Authorization.Domain.Results;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.IpAddresses;
using Authorization.Domain.UsersPendingRegistration;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Registration.StartRegistration
{
    /// <summary>
    /// Координує створення або поновлення незавершеної реєстрації для переданого логіна.
    ///
    /// (Coordinates creation or renewal of a pending registration for the supplied login.)
    /// </summary>
    public class StartRegistrationFlowCoordinator
    {
        private readonly IRateLimiter _rateLimiter;
        private readonly IUserContext _userContext;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IClock _clock;
        private readonly ILogger<StartRegistrationFlowCoordinator> _logger;

        private readonly IDomainEventDispatcher _domainEventDispatcher;

        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserWriteRepository _userWriteRepository;
        private readonly IUserPendingRegistrationWriteRepository _userPendingRegistrationWriteRepository;

        /// <summary>
        /// Приймає залежності перевірки запиту, хешування пароля, збереження та передавання подій.
        ///
        /// (Accepts request checking, password hashing, persistence, and event dispatch dependencies.)
        /// </summary>
        public StartRegistrationFlowCoordinator(
            IRateLimiter rateLimiter,
            IUserContext userContext,
            IPasswordHasher passwordHasher,
            IClock clock,
            ILogger<StartRegistrationFlowCoordinator> logger,
            IDomainEventDispatcher domainEventDispatcher,
            IUnitOfWork unitOfWork,
            IUserWriteRepository userWriteRepository,
            IUserPendingRegistrationWriteRepository userPendingRegistrationWriteRepository)
        {
            _rateLimiter = rateLimiter;
            _userContext = userContext;
            _passwordHasher = passwordHasher;
            _clock = clock;
            _logger = logger;
            _domainEventDispatcher = domainEventDispatcher;
            _unitOfWork = unitOfWork;
            _userWriteRepository = userWriteRepository;
            _userPendingRegistrationWriteRepository = userPendingRegistrationWriteRepository;
        }

        /// <summary>
        /// Перевіряє можливість початку реєстрації та зберігає її незавершений стан.
        ///
        /// (Checks whether registration can start and persists its pending state.)
        /// </summary>
        /// <param name="login">
        /// Перевірений доменний логін.
        ///
        /// (The validated domain login.)
        /// </param>
        /// <param name="rawPassword">
        /// Пароль у відкритому вигляді для перевірки та хешування.
        ///
        /// (The plaintext password to validate and hash.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Незавершена реєстрація або очікувані помилки сценарію.
        ///
        /// (The pending registration or expected failures of the operation.)
        /// </returns>
        public async Task<Result<UserPendingRegistration>> ProcessAsync(
            Login login,
            string rawPassword,
            CancellationToken cancellationToken = default)
        {
            var ipAddressResult = IpAddress.Create(_userContext.GetIpAddress());

            if (ipAddressResult.IsFailure)
            {
                return Result<UserPendingRegistration>.Failure(ipAddressResult.Errors);
            }

            var rateLimitResult = await _rateLimiter.EnsureAllowedAsync(
                RateLimitAction.StartRegistration,
                ipAddressResult.Value,
                login.Value,
                cancellationToken
            );

            if (rateLimitResult.IsFailure)
            {
                _logger.LogWarning(
                    "Request stopped by rate-limit check. Action: {RateLimitAction}, ErrorCodes: {ErrorCodes}.",
                    RateLimitAction.StartRegistration,
                    string.Join(", ", rateLimitResult.Errors.Select(error => error.Code).Distinct())
                );

                return Result<UserPendingRegistration>.Failure(rateLimitResult.Errors);
            }

            cancellationToken.ThrowIfCancellationRequested();

            // Попередня перевірка; остаточну унікальність логіна забезпечує обмеження БД.
            // This is a preliminary check; a database constraint enforces final login uniqueness.
            var userExists = await _userWriteRepository.ExistsByLoginAsync(
                login,
                cancellationToken
            );

            if (userExists)
            {
                _logger.LogInformation(
                    "Registration request rejected. Reason: AccountAlreadyExists, LoginType: {LoginType}.",
                    login.Type
                );

                return Result<UserPendingRegistration>.Failure(
                    StartRegistrationErrors.UserAlreadyExists<StartRegistrationFlowCoordinator>()
                );
            }

            var plainPasswordResult = PlainPassword.Create(rawPassword);

            if (plainPasswordResult.IsFailure)
            {
                _logger.LogInformation(
                    "Registration request rejected during password validation. ErrorCodes: {ErrorCodes}.",
                    string.Join(", ", plainPasswordResult.Errors.Select(error => error.Code).Distinct())
                );

                return Result<UserPendingRegistration>.Failure(plainPasswordResult.Errors);
            }

            // Хешуємо до транзакції, щоб не утримувати блокування під час обчислень.
            // Hash before opening the transaction to avoid holding locks during computation.
            PasswordHash passwordHash = _passwordHasher.HashPassword(plainPasswordResult.Value);

            var password = Password.Create(passwordHash);

            cancellationToken.ThrowIfCancellationRequested();

            var pendingRegistration = await _unitOfWork.ExecuteAsync(async ct =>
            {
                var existingRegistration = await _userPendingRegistrationWriteRepository.GetByLoginForUpdateAsync(
                    login,
                    ct
                );

                var now = _clock.UtcNow;

                if (existingRegistration is not null
                    && !existingRegistration.IsExpired(now))
                {
                    existingRegistration.Refresh(
                        password,
                        now
                    );

                    await _userPendingRegistrationWriteRepository.UpdateAsync(
                        existingRegistration,
                        ct
                    );

                    return existingRegistration;
                }

                if (existingRegistration is not null)
                {
                    await _userPendingRegistrationWriteRepository.DeleteAsync(
                        existingRegistration.Id,
                        ct
                    );
                }

                var createdRegistration = UserPendingRegistration.Create(
                        login,
                        password,
                        now
                    );

                await _userPendingRegistrationWriteRepository.CreateAsync(
                    createdRegistration,
                    ct
                );

                return createdRegistration;
            }, cancellationToken);

            _logger.LogInformation(
                "Pending registration saved. PendingRegistrationId: {PendingRegistrationId}, " +
                "LoginType: {LoginType}, ExpiresAt: {ExpiresAt}.",
                pendingRegistration.Id.Value,
                pendingRegistration.Login.Type,
                pendingRegistration.ExpiresAt
            );

            // Передаємо події після успішного завершення транзакції збереження.
            // Dispatch events after the persistence transaction completes successfully.
            await _domainEventDispatcher.DispatchAsync(
                pendingRegistration.DomainEvents,
                cancellationToken
            );

            pendingRegistration.ClearDomainEvents();

            return Result<UserPendingRegistration>.Success(pendingRegistration);
        }
    }
}
