using Authorization.Application.Abstractions.AggregateChanges;
using Authorization.Application.Abstractions.Clock;
using Authorization.Application.Abstractions.Events;
using Authorization.Application.Abstractions.Persistence;
using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Abstractions.Services;
using Authorization.Application.Abstractions.Services.AccessService;
using Authorization.Application.Abstractions.Services.PasswordServices;
using Authorization.Application.Abstractions.UserContext;
using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Application.Common.Models;
using Authorization.Application.Common.RateLimiting;
using Authorization.Application.Features.Authentication.SignIn.Interfaces;
using Authorization.Application.Features.Authentication.SignIn.Marker;
using Authorization.Application.Features.Authentication.SignIn.Models;
using Authorization.Application.Features.Authentication.SignIn.Response;
using Authorization.Application.Services.AccessServices.Models;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.DevicesInfo;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.IpAddresses;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Authentication.SignIn
{
    /// <summary>
    /// Координує спільний сценарій входу користувача.
    ///
    /// (Coordinates the common user sign-in workflow.)
    /// </summary>
    /// <remarks>
    /// Перевіряє запит, керує транзакційними змінами й публікує доменні події
    /// після commit.
    ///
    /// (Checks the request, manages transactional changes, and publishes domain
    /// events after commit.)
    /// </remarks>
    internal sealed class SignInFlowCoordinator : ISignInFlowCoordinator
    {
        private readonly IRequestRateLimitService _requestRateLimitService;
        private readonly IUserContext _userContext;
        private readonly IUserPasswordAttemptService _userPasswordAttemptService;
        private readonly IAccessService<ISignInMarker> _accessService;
        private readonly ITokenService _tokenService;
        private readonly IClock _clock;
        private readonly IAggregateChangesDispatcher _aggregateChangesDispatcher;
        private readonly IDomainEventDispatcher _domainEventDispatcher;

        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserWriteRepository _userWriteRepository;

        private readonly ILogger<SignInFlowCoordinator> _logger;

        /// <summary>
        /// Приймає прикладні сервіси, сховище та диспетчери сценарію входу.
        ///
        /// (Accepts application services, storage, and sign-in workflow
        /// dispatchers.)
        /// </summary>
        /// <param name="requestRateLimitService">
        /// Сервіс обмеження частоти запитів.
        ///
        /// (The request rate-limit service.)
        /// </param>
        /// <param name="userContext">
        /// Джерело контексту клієнтського запиту.
        ///
        /// (The client request context source.)
        /// </param>
        /// <param name="userPasswordAttemptService">
        /// Сервіс перевірки парольної спроби.
        ///
        /// (The password attempt verification service.)
        /// </param>
        /// <param name="accessService">
        /// Сервіс перевірок доступу для входу.
        ///
        /// (The sign-in access-check service.)
        /// </param>
        /// <param name="tokenService">
        /// Сервіс підготовки токенів сесії.
        ///
        /// (The session token preparation service.)
        /// </param>
        /// <param name="clock">
        /// Джерело поточного часу UTC.
        ///
        /// (The UTC time source.)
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
        /// <param name="unitOfWork">
        /// Межа транзакційної роботи.
        ///
        /// (The transactional work boundary.)
        /// </param>
        /// <param name="userWriteRepository">
        /// Репозиторій користувачів для запису.
        ///
        /// (The user write repository.)
        /// </param>
        /// <param name="logger">
        /// Журнал діагностичної інформації входу.
        ///
        /// (The sign-in diagnostics logger.)
        /// </param>
        public SignInFlowCoordinator(
            IRequestRateLimitService requestRateLimitService,
            IUserContext userContext,
            IUserPasswordAttemptService userPasswordAttemptService,
            IAccessService<ISignInMarker> accessService,
            ITokenService tokenService,
            IClock clock,
            IAggregateChangesDispatcher aggregateChangesDispatcher,
            IDomainEventDispatcher domainEventDispatcher,
            IUnitOfWork unitOfWork,
            IUserWriteRepository userWriteRepository,
            ILogger<SignInFlowCoordinator> logger)
        {
            _requestRateLimitService = requestRateLimitService;
            _userContext = userContext;
            _userPasswordAttemptService = userPasswordAttemptService;
            _accessService = accessService;
            _tokenService = tokenService;
            _clock = clock;
            _aggregateChangesDispatcher = aggregateChangesDispatcher;
            _domainEventDispatcher = domainEventDispatcher;
            _unitOfWork = unitOfWork;
            _userWriteRepository = userWriteRepository;
            _logger = logger;
        }

        /// <summary>
        /// Виконує вхід із перевірками, транзакцією та публікацією подій.
        ///
        /// (Performs sign-in with checks, a transaction, and event
        /// publication.)
        /// </summary>
        /// <param name="login">
        /// Доменний логін користувача.
        ///
        /// (The domain user login.)
        /// </param>
        /// <param name="rawPassword">
        /// Пароль у відкритому вигляді.
        ///
        /// (The plaintext password.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Результат входу: помилка, успіх із сесією або відмова з деталями.
        ///
        /// (The sign-in result: failure, success with a session, or denial with
        /// details.)
        /// </returns>
        /// <remarks>
        /// Час операції отримується після завантаження з блокуванням.
        /// Очікуваний Failure не скасовує збереження змін; доменні події
        /// передаються після commit.
        ///
        /// (The operation time is obtained after loading with a lock. An
        /// expected Failure does not prevent change persistence; domain events
        /// are dispatched after commit.)
        /// </remarks>
        public async Task<Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>>> ProcessAsync(
            Login login,
            string rawPassword,
            CancellationToken cancellationToken = default)
        {
            var rateLimitResult = await _requestRateLimitService.EnsureAllowedAsync(
                RateLimitAction.SignIn,
                login.Value,
                cancellationToken
            );

            if (rateLimitResult.IsFailure)
            {
                return Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>>.Failure(rateLimitResult.Errors);
            }

            var deviceInfo = _userContext.InfoDevice();
            var ipAddressResult = IpAddress.Create(_userContext.GetIpAddress());

            if (ipAddressResult.IsFailure)
            {
                return Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>>.Failure(ipAddressResult.Errors);
            }

            var ipAddress = ipAddressResult.Value;

            cancellationToken.ThrowIfCancellationRequested();

            var signInTransaction = await _unitOfWork.ExecuteAsync(async ct =>
            {
                var currentUser = await _userWriteRepository.GetByLoginForUpdateAsync(login, ct);

                // Час фіксується після блокування, щоб врахувати попередні
                // зміни.
                // (Capture time after locking to account for earlier changes.)
                var now = _clock.UtcNow;

                var result = ProcessSignIn(currentUser, rawPassword, deviceInfo, ipAddress, now, ct);

                // Бізнес-відмова теж може містити зміни агрегату.
                // (A business rejection may also carry aggregate changes.)
                if (currentUser is not null)
                {
                    await _aggregateChangesDispatcher.DispatchAsync(currentUser.AggregateChanges, ct);

                    currentUser.ClearAggregateChanges();
                }

                return result;
            }, cancellationToken);

            LogSignInResult(login, signInTransaction);

            if (signInTransaction.User is not null)
            {
                await _domainEventDispatcher.DispatchAsync(signInTransaction.User.DomainEvents, cancellationToken);

                signInTransaction.User.ClearDomainEvents();
            }

            return signInTransaction.Response;
        }

        /// <summary>
        /// Перевіряє пароль, доступ і готує нову сесію користувача.
        ///
        /// (Verifies the password and access, then prepares a new user
        /// session.)
        /// </summary>
        /// <param name="user">
        /// Завантажений агрегат або null за відсутності користувача.
        ///
        /// (The loaded aggregate or null if no user exists.)
        /// </param>
        /// <param name="rawPassword">
        /// Пароль у відкритому вигляді.
        ///
        /// (The plaintext password.)
        /// </param>
        /// <param name="deviceInfo">
        /// Доменні дані пристрою поточного запиту.
        ///
        /// (The current request's domain device details.)
        /// </param>
        /// <param name="ipAddress">
        /// Перевірена доменна IP-адреса.
        ///
        /// (The validated domain IP address.)
        /// </param>
        /// <param name="now">
        /// Час поточної операції.
        ///
        /// (The current operation time.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Результат операцій над агрегатом із моделлю відповіді або помилками.
        ///
        /// (The aggregate operation result with a response model or errors.)
        /// </returns>
        /// <remarks>
        /// Не виконує запис до репозиторію. LoginSuccess передує створенню
        /// refresh-токена, щоб перевірити новий пристрій за попередніми
        /// токенами.
        ///
        /// (Does not write to a repository. LoginSuccess precedes refresh-token
        /// creation to detect a new device against earlier tokens.)
        /// </remarks>
        /// <exception cref="ApplicationDataInconsistencyException">
        /// Перевірка пароля успішна за відсутності користувача.
        ///
        /// (Password verification succeeds for a missing user.)
        /// </exception>
        /// <exception cref="ApplicationInvalidOperationException">
        /// Підготовка сесії несподівано повернула Failure після успішного
        /// LoginSuccess.
        ///
        /// (Session preparation unexpectedly returned Failure after successful
        /// LoginSuccess.)
        /// </exception>
        private SignInTransactionResult ProcessSignIn(
            User? user,
            string rawPassword,
            DeviceInfo deviceInfo,
            IpAddress ipAddress,
            DateTimeOffset now,
            CancellationToken cancellationToken = default)
        {
            var passwordResult = _userPasswordAttemptService.Process(user, rawPassword, now);

            if (passwordResult.IsFailure)
            {
                return SignInTransactionResult.Failure(user, passwordResult.Errors);
            }

            if (user is null)
            {
                throw ApplicationDataInconsistencyException.Empty<SignInFlowCoordinator>(
                    nameof(user),
                    OperationType.Read,
                    "Password verification succeeded for a missing user."
                );
            }

            var accessResult = _accessService.CheckUserAccess(user, now);

            if (accessResult.OperationResult.IsFailure)
            {
                // Без додаткових даних достатньо зовнішнього Failure.
                // (Without additional data, outer Failure is sufficient.)
                if (accessResult.Details is NoAccessDetails<Guid>)
                {
                    return SignInTransactionResult.Failure(user, accessResult.OperationResult.Errors);
                }

                var response = AccessAwareResponse<Guid, SuccessfulLogin<Guid>>.Denied(
                    accessResult.OperationResult.Errors,
                    accessResult.Details
                );

                return SignInTransactionResult.WithResponse(user, response);
            }

            var loginSuccess = user.LoginSuccess(deviceInfo, ipAddress, now);

            if (loginSuccess.IsFailure)
            {
                return SignInTransactionResult.Failure(user, loginSuccess.Errors);
            }

            var userTokens = _tokenService.CreateUserSession(user, now, cancellationToken, ipAddress, deviceInfo);

            // LoginSuccess уже записав зміни; не продовжуємо commit.
            // (LoginSuccess has recorded changes; do not continue to commit.)
            if (userTokens.IsFailure)
            {
                throw ApplicationInvalidOperationException.UnexpectedResult<SignInFlowCoordinator>(
                    nameof(userTokens),
                    OperationType.Create,
                    "Session creation failed after successful login validation.",
                    new Dictionary<string, object>
                    {
                        ["UserId"] = user.Id.Value,
                        ["ErrorCodes"] = userTokens.Errors
                            .Select(error => error.Code)
                            .ToArray()
                    }
                );
            }

            var loginDetails = SuccessfulLogin.Create(
                user.Id,
                user.Role,
                userTokens.Value.AccessToken,
                userTokens.Value.UserRefreshToken.RefreshToken.Value
            );

            var successfulResponse = AccessAwareResponse<Guid, SuccessfulLogin<Guid>>.Success(loginDetails);

            return SignInTransactionResult.WithResponse(user, successfulResponse);
        }

        /// <summary>
        /// Записує діагностичний результат завершеної транзакції входу.
        ///
        /// (Logs the diagnostic result of the completed sign-in transaction.)
        /// </summary>
        /// <param name="login">
        /// Доменний логін користувача.
        ///
        /// (The domain user login.)
        /// </param>
        /// <param name="transaction">
        /// Результат транзакції входу.
        ///
        /// (The sign-in transaction result.)
        /// </param>
        /// <remarks>
        /// Розрізняє Failure, DeniedResponse та SuccessResponse. Не логує
        /// пароль, токени чи значення логіна.
        ///
        /// (Distinguishes Failure, DeniedResponse, and SuccessResponse. Does
        /// not log the password, tokens, or login value.)
        /// </remarks>
        /// <exception cref="ApplicationInvalidOperationException">
        /// Отримано непідтримуваний тип відповіді.
        ///
        /// (An unsupported response type was received.)
        /// </exception>
        private void LogSignInResult(Login login, SignInTransactionResult transaction)
        {
            var response = transaction.Response;
            var userId = transaction.User?.Id.Value;

            if (response.IsFailure)
            {
                _logger.LogInformation(
                    "Sign-in did not create a session. LoginType: {LoginType}, " +
                    "UserId: {UserId}, ErrorCodes: {ErrorCodes}.",
                    login.Type,
                    userId,
                    string.Join(", ", response.Errors.Select(error => error.Code).Distinct())
                );

                return;
            }

            switch (response.Value)
            {
                case AccessAwareResponse<Guid, SuccessfulLogin<Guid>>.SuccessResponse:
                    _logger.LogInformation(
                        "Sign-in session created. LoginType: {LoginType}, UserId: {UserId}.",
                        login.Type,
                        userId
                    );
                    break;

                case AccessAwareResponse<Guid, SuccessfulLogin<Guid>>.DeniedResponse denied:
                    _logger.LogInformation(
                        "Sign-in access denied. LoginType: {LoginType}, UserId: {UserId}, " +
                        "DetailsType: {DetailsType}, ErrorCodes: {ErrorCodes}.",
                        login.Type,
                        userId,
                        denied.Details.GetType().Name,
                        string.Join(", ", denied.Errors.Select(error => error.Code).Distinct())
                    );
                    break;

                default:
                    throw ApplicationInvalidOperationException.UnsupportedValue<SignInFlowCoordinator>(
                        nameof(response),
                        OperationType.Read,
                        "Unexpected sign-in response type."
                    );
            }
        }
    }
}
