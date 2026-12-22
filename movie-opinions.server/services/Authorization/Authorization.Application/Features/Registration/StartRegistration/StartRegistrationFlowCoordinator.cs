using Authorization.Application.Abstractions.AggregateChanges;
using Authorization.Application.Abstractions.Clock;
using Authorization.Application.Abstractions.Events;
using Authorization.Application.Abstractions.Persistence;
using Authorization.Application.Abstractions.Persistence.ReadRepositories;
using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Abstractions.Services;
using Authorization.Application.Abstractions.Services.PasswordServices;
using Authorization.Application.Common.RateLimiting;
using Authorization.Application.Features.Registration.StartRegistration.Errors;
using Authorization.Application.Features.Registration.StartRegistration.Interfaces;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.UsersPendingRegistration;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Registration.StartRegistration
{
    /// <summary>
    /// Координує спільний сценарій початку реєстрації:
    /// перевірки запиту, підготовку пароля, збереження змін агрегату та
    /// передавання доменних подій.
    ///
    /// (Coordinates the shared registration-start workflow:
    /// request checks, password preparation, aggregate change
    /// persistence, and domain event dispatch.)
    /// </summary>
    /// <remarks>
    /// Домен визначає створення, поновлення або заміну незавершеної реєстрації.
    /// Прикладний шар виконує зміни в одній
    /// транзакції та передає події після її успішного завершення.
    ///
    /// (The domain determines pending-registration creation, renewal, or replacement.
    /// The application persists changes
    /// in one transaction and dispatches events after its successful completion.)
    /// </remarks>
    internal class StartRegistrationFlowCoordinator : IStartRegistrationFlowCoordinator
    {
        private readonly IRequestRateLimitService _requestRateLimitService;
        private readonly IUserReadRepository _userReadRepository;
        private readonly IPasswordCreationService _passwordCreationService;
        private readonly IClock _clock;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserPendingRegistrationWriteRepository _userPendingRegistrationWriteRepository;
        private readonly IAggregateChangesDispatcher _aggregateChangesDispatcher;
        private readonly IDomainEventDispatcher _domainEventDispatcher;
        private readonly ILogger<StartRegistrationFlowCoordinator> _logger;

        /// <summary>
        /// Приймає залежності перевірки запиту, підготовки пароля, часу, транзакційного збереження та подій.
        ///
        /// (Accepts dependencies for request checks, password preparation, time, transactional persistence, and
        /// events.)
        /// </summary>
        /// <param name="requestRateLimitService">
        /// Сервіс перевірки обмежень частоти запитів.
        ///
        /// (The request rate-limit check service.)
        /// </param>
        /// <param name="userReadRepository">
        /// Репозиторій читання для попередньої перевірки існування користувача.
        ///
        /// (The read repository for the preliminary user existence check.)
        /// </param>
        /// <param name="passwordCreationService">
        /// Сервіс створення доменного пароля.
        ///
        /// (The domain password creation service.)
        /// </param>
        /// <param name="clock">
        /// Джерело часу прикладної операції.
        ///
        /// (The application operation time source.)
        /// </param>
        /// <param name="unitOfWork">
        /// Межа транзакційного виконання сценарію.
        ///
        /// (The workflow transaction boundary.)
        /// </param>
        /// <param name="userPendingRegistrationWriteRepository">
        /// Репозиторій транзакційного запису незавершеної реєстрації.
        ///
        /// (The pending-registration transactional write repository.)
        /// </param>
        /// <param name="aggregateChangesDispatcher">
        /// Диспетчер змін агрегату для збереження.
        ///
        /// (The aggregate change persistence dispatcher.)
        /// </param>
        /// <param name="domainEventDispatcher">
        /// Диспетчер доменних подій після транзакції.
        ///
        /// (The post-transaction domain event dispatcher.)
        /// </param>
        /// <param name="logger">
        /// Журнал діагностичної інформації операції.
        ///
        /// (The operation diagnostics logger.)
        /// </param>
        public StartRegistrationFlowCoordinator(
            IRequestRateLimitService requestRateLimitService,
            IUserReadRepository userReadRepository,
            IPasswordCreationService passwordCreationService,
            IClock clock,
            IUnitOfWork unitOfWork,
            IUserPendingRegistrationWriteRepository userPendingRegistrationWriteRepository,
            IAggregateChangesDispatcher aggregateChangesDispatcher,
            IDomainEventDispatcher domainEventDispatcher,
            ILogger<StartRegistrationFlowCoordinator> logger)
        {
            _requestRateLimitService = requestRateLimitService;
            _userReadRepository = userReadRepository;
            _passwordCreationService = passwordCreationService;
            _clock = clock;
            _unitOfWork = unitOfWork;
            _userPendingRegistrationWriteRepository = userPendingRegistrationWriteRepository;
            _aggregateChangesDispatcher = aggregateChangesDispatcher;
            _domainEventDispatcher = domainEventDispatcher;
            _logger = logger;
        }

        /// <summary>
        /// Виконує початок реєстрації для переданого доменного логіна і нового пароля.
        ///
        /// (Starts registration for the supplied domain login and new password.)
        /// </summary>
        /// <param name="login">
        /// Доменний логін користувача.
        ///
        /// (The domain user login.)
        /// </param>
        /// <param name="rawPassword">
        /// Новий пароль у відкритому вигляді.
        ///
        /// (The new plaintext password.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The cancellation token.)
        /// </param>
        /// <returns>
        /// Успішний результат з актуальним агрегатом або очікувані помилки сценарію.
        ///
        /// (A successful result with the current aggregate or the expected workflow errors.)
        /// </returns>
        /// <remarks>
        /// При Refresh використовується саме успішно повернений агрегат:
        /// він може бути новим після прострочення
        /// попередньої реєстрації. Очікувана відмова повертається до збереження змін.
        ///
        /// (For Refresh, the successfully returned aggregate is used:
        /// it may be a new instance after expiration of the
        /// previous registration. Expected denials return before changes are persisted.)
        /// </remarks>
        public async Task<Result<UserPendingRegistration>> ProcessAsync(
            Login login,
            string rawPassword,
            CancellationToken cancellationToken = default)
        {
            var rateLimitResult = await _requestRateLimitService.EnsureAllowedAsync(
                RateLimitAction.StartRegistration,
                login.Value,
                cancellationToken
            );

            if (rateLimitResult.IsFailure)
            {
                return Result<UserPendingRegistration>.Failure(rateLimitResult.Errors);
            }

            cancellationToken.ThrowIfCancellationRequested();

            // Попередня перевірка існування; остаточну унікальність користувача слід забезпечити під час збереження.
            // Preliminary existence check; final user uniqueness must be enforced at persistence time.
            var userExists = await _userReadRepository.ExistsByLoginAsync(login, cancellationToken);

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

            // Підготовка пароля до відкриття транзакції не утримує блокування під час хешування.
            // Preparing the password before the transaction avoids holding locks during hashing.
            var passwordResult = _passwordCreationService.Create(rawPassword);

            if (passwordResult.IsFailure)
            {
                return Result<UserPendingRegistration>.Failure(passwordResult.Errors);
            }

            cancellationToken.ThrowIfCancellationRequested();

            var registrationResult = await _unitOfWork.ExecuteAsync(async ct =>
            {
                var existingRegistration = await _userPendingRegistrationWriteRepository.GetByLoginForUpdateAsync(
                    login,
                    ct
                );

                // Отримуємо час після читання з блокуванням, щоб використовувати актуальну часову межу.
                // Read the clock after the locked lookup to use the current time boundary.
                var now = _clock.UtcNow;

                Result<UserPendingRegistration> result;

                if (existingRegistration is null)
                {
                    var createdRegistration = UserPendingRegistration.Create(login, passwordResult.Value, now);

                    result = Result<UserPendingRegistration>.Success(createdRegistration);
                }
                else
                {
                    // Домен сам вирішує, чи поновити чинний запис, чи створити новий замість простроченого.
                    // The domain decides whether to renew the current record or create a replacement for an expired
                    // one.
                    result = existingRegistration.Refresh(
                        existingRegistration.RegistrationFlowToken,
                        passwordResult.Value,
                        now
                    );
                }

                if (result.IsFailure)
                {
                    return result;
                }

                var registration = result.Value;

                await _aggregateChangesDispatcher.DispatchAsync(registration.AggregateChanges, ct);

                registration.ClearAggregateChanges();

                return result;
            }, cancellationToken);

            if (registrationResult.IsFailure)
            {
                return registrationResult;
            }

            var pendingRegistration = registrationResult.Value;

            _logger.LogInformation(
                "Pending registration saved. PendingRegistrationId: {PendingRegistrationId}, " +
                "LoginType: {LoginType}, ExpiresAt: {ExpiresAt}.",
                pendingRegistration.Id.Value,
                pendingRegistration.Login.Type,
                pendingRegistration.ExpiresAt
            );

            await _domainEventDispatcher.DispatchAsync(pendingRegistration.DomainEvents, cancellationToken);

            pendingRegistration.ClearDomainEvents();

            return Result<UserPendingRegistration>.Success(pendingRegistration);
        }
    }
}
