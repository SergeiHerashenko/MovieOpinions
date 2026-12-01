using Authorization.Application.Abstractions.AggregateChanges;
using Authorization.Application.Abstractions.Clock;
using Authorization.Application.Abstractions.Events;
using Authorization.Application.Abstractions.Persistence;
using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Abstractions.RateLimiting;
using Authorization.Application.Abstractions.Services;
using Authorization.Application.Abstractions.Services.AccessService;
using Authorization.Application.Abstractions.UserContext;
using Authorization.Application.Common.Errors.Users;
using Authorization.Application.Common.RateLimiting;
using Authorization.Application.Features.Authentication.SignIn.Marker;
using Authorization.Application.Features.Authentication.SignIn.Models;
using Authorization.Application.Features.Authentication.SignIn.Response;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Results;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.IpAddresses;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Authentication.SignIn
{
    /// <summary>
    /// Координує перевірку облікових даних, доступу та збереження сесії входу.
    ///
    /// (Coordinates credential verification, access checks, and persistence of a sign-in session.)
    /// </summary>
    /// <remarks>
    /// Зміни користувача й AggregateChanges зберігаються в одній транзакції; доменні події передаються після її
    /// успішного завершення.
    ///
    /// (User updates and AggregateChanges are persisted in one transaction; domain events are dispatched after it
    /// completes successfully.)
    /// </remarks>
    public class SignInFlowCoordinator
    {
        private readonly IRateLimiter _rateLimiter;
        private readonly IUserContext _userContext;
        private readonly IUserPasswordAttemptService _userPasswordAttemptService;
        private readonly IClock _clock;
        private readonly ILogger<SignInFlowCoordinator> _logger;

        private readonly IAggregateChangesDispatcher _aggregateChangesDispatcher;
        private readonly IDomainEventDispatcher _domainEventDispatcher;

        private readonly IAccessService<ISignInMarker> _accessService;
        private readonly ITokenService _tokenService;

        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserWriteRepository _userWriteRepository;

        /// <summary>
        /// Приймає залежності перевірки входу, транзакційного збереження та обробки подій.
        ///
        /// (Accepts the dependencies for sign-in checks, transactional persistence, and event dispatching.)
        /// </summary>
        /// <param name="rateLimiter">
        /// Сервіс обмеження частоти запитів.
        ///
        /// (The request-rate limiting service.)
        /// </param>
        /// <param name="userContext">
        /// Дані поточного клієнтського запиту.
        ///
        /// (The current client-request context.)
        /// </param>
        /// <param name="userPasswordAttemptService">
        /// Сервіс перевірки пароля та фіксації невдалої спроби.
        ///
        /// (The password verification and failed-attempt service.)
        /// </param>
        /// <param name="clock">
        /// Джерело часу прикладних операцій.
        ///
        /// (The clock used by application operations.)
        /// </param>
        /// <param name="aggregateChangesDispatcher">
        /// Диспетчер збереження змін агрегату в транзакції.
        ///
        /// (The dispatcher that persists aggregate changes within the transaction.)
        /// </param>
        /// <param name="domainEventDispatcher">
        /// Диспетчер доменних подій після успішної транзакції.
        ///
        /// (The dispatcher for domain events after a successful transaction.)
        /// </param>
        /// <param name="accessService">
        /// Перевірки доступу, зареєстровані для входу.
        ///
        /// (The access checks registered for sign-in.)
        /// </param>
        /// <param name="tokenService">
        /// Сервіс підготовки access- і refresh-токенів.
        ///
        /// (The service that prepares access and refresh tokens.)
        /// </param>
        /// <param name="unitOfWork">
        /// Межа транзакції сценарію.
        ///
        /// (The workflow transaction boundary.)
        /// </param>
        /// <param name="userWriteRepository">
        /// Репозиторій транзакційного завантаження та збереження користувача.
        ///
        /// (The repository used to load and persist the user within the transaction.)
        /// </param>
        /// <param name="logger">
        /// Журнал результатів входу та спрацювань перевірки частоти запитів.
        ///
        /// (The logger for sign-in outcomes and request-rate check failures.)
        /// </param>
        public SignInFlowCoordinator(
            IRateLimiter rateLimiter,
            IUserContext userContext,
            IUserPasswordAttemptService userPasswordAttemptService,
            IClock clock,
            ILogger<SignInFlowCoordinator> logger,
            IAggregateChangesDispatcher aggregateChangesDispatcher,
            IDomainEventDispatcher domainEventDispatcher,
            IAccessService<ISignInMarker> accessService,
            ITokenService tokenService,
            IUnitOfWork unitOfWork,
            IUserWriteRepository userWriteRepository)
        {
            _rateLimiter = rateLimiter;
            _userContext = userContext;
            _userPasswordAttemptService = userPasswordAttemptService;
            _clock = clock;
            _logger = logger;
            _aggregateChangesDispatcher = aggregateChangesDispatcher;
            _domainEventDispatcher = domainEventDispatcher;
            _accessService = accessService;
            _tokenService = tokenService;
            _unitOfWork = unitOfWork;
            _userWriteRepository = userWriteRepository;
        }

        /// <summary>
        /// Виконує спільний флоу входу з перевіркою пароля на транзакційно заблокованому агрегаті.
        ///
        /// (Runs the shared sign-in workflow with password verification against a transactionally locked aggregate.)
        /// </summary>
        /// <remarks>
        /// Очікувана відмова може потребувати commit змін лічильника, бану чи видалення. Для цього успішний результат
        /// транзакції містить окрему відповідь сценарію. Доменні події передаються після завершення транзакції та до
        /// повернення цієї відповіді.
        ///
        /// (An expected denial may require committing counter, ban, or deletion updates. The successful transaction
        /// result therefore contains a separate workflow response. Domain events are dispatched after the transaction
        /// completes and before that response is returned.)
        /// </remarks>
        /// <param name="login">
        /// Доменний логін користувача.
        ///
        /// (The user domain login.)
        /// </param>
        /// <param name="rawPassword">
        /// Введений пароль без попереднього застосування правил складності нового пароля.
        ///
        /// (The supplied password, without prior application of new-password complexity rules.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Відповідь із токенами, деталями стану облікового запису або очікуваними помилками. Успішний Result із
        /// деталями відмови має IsAuthenticated == false.
        ///
        /// (A response with tokens, account-state details, or expected errors. A successful Result containing denial
        /// details has IsAuthenticated == false.)
        /// </returns>
        public async Task<Result<SignInResponse<Guid>>> ProcessAsync(
            Login login,
            string rawPassword,
            CancellationToken cancellationToken = default)
        {
            var ipAddressResult = IpAddress.Create(_userContext.GetIpAddress());

            if (ipAddressResult.IsFailure)
            {
                return Result<SignInResponse<Guid>>.Failure(ipAddressResult.Errors);
            }

            var ipAddress = ipAddressResult.Value;

            var deviceInfo = _userContext.InfoDevice();

            var rateLimitResult = await _rateLimiter.EnsureAllowedAsync(
                RateLimitAction.SignIn,
                ipAddress,
                login.Value,
                cancellationToken
            );

            if (rateLimitResult.IsFailure)
            {
                _logger.LogWarning(
                    "Request stopped by rate-limit check. Action: {RateLimitAction}, ErrorCodes: {ErrorCodes}.",
                    RateLimitAction.SignIn,
                    string.Join(", ", rateLimitResult.Errors.Select(error => error.Code).Distinct())
                );

                return Result<SignInResponse<Guid>>.Failure(rateLimitResult.Errors);
            }

            cancellationToken.ThrowIfCancellationRequested();

            var signInTransaction = await _unitOfWork.ExecuteAsync(async ct =>
            {
                var currentUser = await _userWriteRepository.GetByLoginForUpdateAsync(
                    login,
                    ct
                );

                var passwordResult = _userPasswordAttemptService.Process(
                    currentUser,
                    rawPassword
                );

                if (currentUser is null)
                {
                    return Result<SignInTransactionResult>.Failure(
                        UserApplicationErrors.UserNotFound<SignInFlowCoordinator>()
                    );
                }

                if (passwordResult.OperationResult.IsFailure)
                {
                    if (passwordResult.UserChanged)
                    {
                        await _userWriteRepository.UpdateUserAsync(
                            currentUser,
                            ct
                        );

                        await _aggregateChangesDispatcher.DispatchAsync(
                            currentUser.AggregateChanges,
                            ct
                        );

                        currentUser.ClearAggregateChanges();
                    }

                    var passwordResponse = Result<SignInResponse<Guid>>.Failure(
                        passwordResult.OperationResult.Errors
                    );

                    return Result<SignInTransactionResult>.Success(
                        new SignInTransactionResult(
                            currentUser,
                            passwordResponse
                        )
                    );
                }

                var accessResult = await _accessService.CheckUserAccessAsync(
                    currentUser,
                    ct
                );

                if (accessResult.Operation.OperationResult.IsFailure)
                {
                    if (accessResult.Operation.UserChanged)
                    {
                        await _userWriteRepository.UpdateUserAsync(
                            currentUser,
                            ct
                        );

                        await _aggregateChangesDispatcher.DispatchAsync(
                            currentUser.AggregateChanges,
                            ct
                        );

                        currentUser.ClearAggregateChanges();
                    }

                    var accessResponse = accessResult.Details is ISignInResult<Guid> details
                        ? Result<SignInResponse<Guid>>.Success(SignInResponse.Create(details))
                        : Result<SignInResponse<Guid>>.Failure(accessResult.Operation.OperationResult.Errors);

                    return Result<SignInTransactionResult>.Success(
                        new SignInTransactionResult(
                            currentUser,
                            accessResponse
                        )
                    );
                }

                var now = _clock.UtcNow;

                var loginSuccess = currentUser.LoginSuccess(
                    deviceInfo,
                    ipAddress,
                    now
                );

                if (loginSuccess.IsFailure)
                {
                    return Result<SignInTransactionResult>.Failure(loginSuccess.Errors);
                }

                var userToken = _tokenService.CreateUserSession(
                    currentUser,
                    ct
                );

                if (userToken.IsFailure)
                {
                    return Result<SignInTransactionResult>.Failure(userToken.Errors);
                }

                await _userWriteRepository.UpdateUserAsync(
                    currentUser,
                    ct
                );

                await _aggregateChangesDispatcher.DispatchAsync(
                    currentUser.AggregateChanges,
                    ct
                );

                currentUser.ClearAggregateChanges();

                var loginDetails = SuccessfulLogin.Create(
                    currentUser.Id,
                    currentUser.Role,
                    userToken.Value.AccessToken,
                    userToken.Value.UserRefreshToken.RefreshToken.Value
                );

                var response = Result<SignInResponse<Guid>>.Success(
                    SignInResponse.Create(loginDetails)
                );

                var transactionResult = new SignInTransactionResult(
                    currentUser,
                    response
                );

                return Result<SignInTransactionResult>.Success(transactionResult);
            }, cancellationToken);

            if (signInTransaction.IsFailure)
            {
                _logger.LogInformation(
                    "Sign-in did not create a session. LoginType: {LoginType}, ErrorCodes: {ErrorCodes}.",
                    login.Type,
                    string.Join(", ", signInTransaction.Errors.Select(error => error.Code).Distinct())
                );

                return Result<SignInResponse<Guid>>.Failure(signInTransaction.Errors);
            }

            var committedTransaction = signInTransaction.Value;
            var finalResponse = committedTransaction.Response;

            if (finalResponse.IsFailure)
            {
                _logger.LogInformation(
                    "Sign-in rejected. UserId: {UserId}, ErrorCodes: {ErrorCodes}.",
                    committedTransaction.User.Id.Value,
                    string.Join(", ", finalResponse.Errors
                        .Select(error => error.Code)
                        .Distinct())
                );
            }
            else if (finalResponse.Value.IsAuthenticated)
            {
                _logger.LogInformation(
                    "Sign-in session committed. UserId: {UserId}.",
                    committedTransaction.User.Id.Value
                );
            }
            else
            {
                _logger.LogWarning(
                    "Sign-in denied by account state. UserId: {UserId}, ResultType: {SignInResultType}.",
                    committedTransaction.User.Id.Value,
                    finalResponse.Value.SignInResult.GetType().Name
                );
            }

            await _domainEventDispatcher.DispatchAsync(
                committedTransaction.User.DomainEvents,
                cancellationToken
            );

            committedTransaction.User.ClearDomainEvents();

            return finalResponse;
        }
    }
}
