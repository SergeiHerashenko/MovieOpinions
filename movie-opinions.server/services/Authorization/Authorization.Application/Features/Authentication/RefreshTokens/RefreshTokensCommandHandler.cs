using Authorization.Application.Abstractions.AggregateChanges;
using Authorization.Application.Abstractions.Clock;
using Authorization.Application.Abstractions.Persistence;
using Authorization.Application.Abstractions.Persistence.ReadRepositories;
using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Abstractions.Services;
using Authorization.Application.Abstractions.UserContext;
using Authorization.Application.Common.Errors;
using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Application.Common.RateLimiting;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.IpAddresses;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.RefreshTokens;
using Authorization.Domain.Users.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Text;

namespace Authorization.Application.Features.Authentication.RefreshTokens
{
    /// <summary>
    /// Виконує сценарій оновлення токенів сесії через споживання
    /// поточного refresh-токена та створення нової пари токенів.
    ///
    /// (Renews session tokens by consuming the current refresh token
    /// and creating a new token pair.)
    /// </summary>
    /// <remarks>
    /// Власник визначається за refresh-токеном, без залежності
    /// від чинного access-токена. Остаточна перевірка та ротація
    /// виконуються в одній транзакції з блокуванням користувача,
    /// а потім токена.
    ///
    /// (The owner is resolved from the refresh token, without requiring
    /// a valid access token. Final validation and token rotation occur
    /// within one transaction, locking the user before the token.)
    /// </remarks>
    public class RefreshTokensCommandHandler
        : IRequestHandler<RefreshTokensCommand, Result<RefreshTokensResponse<Guid>>>
    {
        private readonly ILogger<RefreshTokensCommandHandler> _logger;
        private readonly IRequestRateLimitService _requestRateLimitService;
        private readonly IUserRefreshTokenReadRepository _userRefreshTokenReadRepository;
        private readonly IUserRefreshTokenWriteRepository _userRefreshTokenWriteRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IClock _clock;
        private readonly IUserWriteRepository _userWriteRepository;
        private readonly ITokenService _tokenService;
        private readonly IUserContext _userContext;
        private readonly IAggregateChangesDispatcher _aggregateChangesDispatcher;

        /// <summary>
        /// Приймає залежності для перевірки запиту, визначення
        /// власника токена та транзакційного оновлення сесії.
        ///
        /// (Accepts the dependencies for request validation, token owner
        /// resolution, and transactional session renewal.)
        /// </summary>
        /// <param name="logger">
        /// Журнал діагностики результатів оновлення токенів.
        ///
        /// (The logger for token renewal outcome diagnostics.)
        /// </param>
        /// <param name="requestRateLimitService">
        /// Сервіс обмеження частоти запитів.
        ///
        /// (The request rate-limiting service.)
        /// </param>
        /// <param name="userRefreshTokenReadRepository">
        /// Репозиторій попереднього пошуку токена та його власника.
        ///
        /// (The repository for preliminary token and owner lookup.)
        /// </param>
        /// <param name="userRefreshTokenWriteRepository">
        /// Репозиторій повторного читання токена під блокуванням.
        ///
        /// (The repository for subsequent locked token reading.)
        /// </param>
        /// <param name="unitOfWork">
        /// Межа локальної транзакції сценарію.
        ///
        /// (The local workflow transaction boundary.)
        /// </param>
        /// <param name="clock">
        /// Джерело часу UTC для доменних операцій.
        ///
        /// (The UTC clock for domain operations.)
        /// </param>
        /// <param name="userWriteRepository">
        /// Репозиторій завантаження агрегату користувача
        /// під блокуванням для запису.
        ///
        /// (The repository for loading the user aggregate
        /// with a write lock.)
        /// </param>
        /// <param name="tokenService">
        /// Сервіс створення нової пари токенів сесії.
        ///
        /// (The service for creating a new session token pair.)
        /// </param>
        /// <param name="userContext">
        /// Контекст клієнтського запиту для отримання IP-адреси
        /// та інформації про пристрій.
        ///
        /// (The client request context providing the IP address
        /// and device information.)
        /// </param>
        /// <param name="aggregateChangesDispatcher">
        /// Диспетчер змін агрегату для їх транзакційного збереження.
        ///
        /// (The aggregate change dispatcher for transactional persistence.)
        /// </param>
        public RefreshTokensCommandHandler(
            ILogger<RefreshTokensCommandHandler> logger,
            IRequestRateLimitService requestRateLimitService,
            IUserRefreshTokenReadRepository userRefreshTokenReadRepository,
            IUserRefreshTokenWriteRepository userRefreshTokenWriteRepository,
            IUnitOfWork unitOfWork,
            IClock clock,
            IUserWriteRepository userWriteRepository,
            ITokenService tokenService,
            IUserContext userContext,
            IAggregateChangesDispatcher aggregateChangesDispatcher)
        {
            _logger = logger;
            _requestRateLimitService = requestRateLimitService;
            _userRefreshTokenReadRepository = userRefreshTokenReadRepository;
            _userRefreshTokenWriteRepository = userRefreshTokenWriteRepository;
            _unitOfWork = unitOfWork;
            _clock = clock;
            _userWriteRepository = userWriteRepository;
            _tokenService = tokenService;
            _userContext = userContext;
            _aggregateChangesDispatcher = aggregateChangesDispatcher;
        }

        /// <summary>
        /// Перевіряє вхідний refresh-токен і частоту запитів,
        /// визначає власника сесії та виконує її оновлення.
        ///
        /// (Validates the incoming refresh token and request rate,
        /// resolves the session owner, and performs session renewal.)
        /// </summary>
        /// <param name="command">
        /// Команда зі значенням refresh-токена.
        ///
        /// (The command carrying the refresh-token value.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування прикладного сценарію.
        ///
        /// (The application workflow cancellation token.)
        /// </param>
        /// <returns>
        /// Успіх із новою парою токенів та даними користувача
        /// або Failure з очікуваними помилками сценарію.
        ///
        /// (Success containing a new token pair and user data,
        /// or Failure with expected workflow errors.)
        /// </returns>
        /// <remarks>
        /// Споживання старого токена та створення нового
        /// зберігаються разом. Якщо споживання простроченого токена
        /// завершилося помилкою, фактичні зміни його стану
        /// також зберігаються перед поверненням Failure.
        ///
        /// (Consumption of the old token and creation of the new token
        /// are persisted together. If consumption of an expired token
        /// fails, its actual state changes are still persisted
        /// before returning Failure.)
        /// </remarks>
        public async Task<Result<RefreshTokensResponse<Guid>>> Handle(
            RefreshTokensCommand command,
            CancellationToken cancellationToken = default)
        {
            var refreshTokenResult = RefreshToken.Parse(command.RefreshToken);

            if (refreshTokenResult.IsFailure)
            {
                _logger.LogInformation(
                    "Token refresh rejected during token validation. ErrorCodes: {ErrorCodes}.",
                    string.Join(", ", refreshTokenResult.Errors
                        .Select(error => error.Code)
                        .Distinct()
                    )
                );

                return Result<RefreshTokensResponse<Guid>>.Failure(refreshTokenResult.Errors);
            }

            var refreshToken = refreshTokenResult.Value;

            // Для RateLimiter використовуємо детермінований хеш,
            // а не секретне значення refresh-токена.
            // (Use a deterministic digest for the rate limiter,
            // rather than the secret refresh-token value.)
            var rateLimitIdentifier = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken.Value)));

            var rateLimitResult = await _requestRateLimitService.EnsureAllowedAsync(
                RateLimitAction.UpdatedRefrehToken,
                rateLimitIdentifier,
                cancellationToken
            );

            if (rateLimitResult.IsFailure)
            {
                return Result<RefreshTokensResponse<Guid>>.Failure(rateLimitResult.Errors);
            }

            var ipAddressResult = IpAddress.Create(_userContext.GetIpAddress());

            if (ipAddressResult.IsFailure)
            {
                return Result<RefreshTokensResponse<Guid>>.Failure(ipAddressResult.Errors);
            }

            var deviceInfo = _userContext.InfoDevice();
            var ipAddress = ipAddressResult.Value;

            // Попереднє читання потрібне для визначення власника токена.
            // (The preliminary read is needed to identify the token owner.)
            var readRefreshToken = await _userRefreshTokenReadRepository.GetByTokenAsync(
                refreshToken,
                cancellationToken
            );

            if (readRefreshToken is null)
            {
                _logger.LogInformation(
                    "Token refresh rejected: refresh token was not found."
                );

                return Result<RefreshTokensResponse<Guid>>.Failure(
                    ApplicationUserErrors.RefreshTokenNotFound<RefreshTokensCommandHandler>()
                );
            }

            var userId = readRefreshToken.UserId;

            var result = await _unitOfWork.ExecuteAsync(async ct =>
            {
                // Дотримуємося спільного порядку блокувань: User перед Token.
                // (Keep the common lock order: User before Token.)
                var currentUser = await _userWriteRepository.GetByIdForUpdateAsync(userId, ct);

                if (currentUser is null)
                {
                    return Result<RefreshTokensResponse<Guid>>.Failure(
                        ApplicationUserErrors.UserNotFound<RefreshTokensCommandHandler>()
                    );
                }

                var token = await _userRefreshTokenWriteRepository.GetByTokenForUpdateAsync(refreshToken, ct);

                if (token is null)
                {
                    return Result<RefreshTokensResponse<Guid>>.Failure(
                        ApplicationUserErrors.RefreshTokenNotFound<RefreshTokensCommandHandler>()
                    );
                }

                // Використовуємо один час після отримання обох блокувань.
                // (Use one timestamp after acquiring both locks.)
                var now = _clock.UtcNow;

                if (!token.UserId.Equals(currentUser.Id))
                {
                    throw ApplicationDataInconsistencyException
                        .IdentityMismatch<RefreshTokensCommandHandler, UserId, Guid>(
                            nameof(token.UserId),
                            currentUser.Id,
                            token.UserId,
                            OperationType.Read,
                            context: new Dictionary<string, object>
                            {
                                ["RefreshTokenId"] = token.Id.Value
                            }
                        );
                }

                var consumeToken = currentUser.ConsumeRefreshToken(token.Id, now);

                if (consumeToken.IsFailure)
                {
                    // Відмова у споживанні простроченого токена може
                    // супроводжуватися його переходом у Expired.
                    // (A rejected consumption of an expired token may
                    // be accompanied by its transition to Expired.)
                    if (currentUser.AggregateChanges.Count > 0)
                    {
                        await _aggregateChangesDispatcher.DispatchAsync(currentUser.AggregateChanges, ct);

                        currentUser.ClearAggregateChanges();
                    }

                    return Result<RefreshTokensResponse<Guid>>.Failure(consumeToken.Errors);
                }

                var newTokens = _tokenService.CreateUserSession(currentUser, now, ct, ipAddress, deviceInfo);

                // Після успішного споживання не допускаємо збереження
                // незавершеної ротації токенів.
                // (After successful consumption, do not persist
                // an incomplete token rotation.)
                if (newTokens.IsFailure)
                {
                    throw ApplicationInvalidOperationException.UnexpectedResult<RefreshTokensCommandHandler>(
                        nameof(newTokens),
                        OperationType.Create,
                        "Session creation failed after successful refresh token consumption.",
                        context: new Dictionary<string, object>
                        {
                            ["UserId"] = currentUser.Id.Value,
                            ["RefreshTokenId"] = token.Id.Value,
                            ["ErrorCodes"] = newTokens.Errors
                                .Select(error => error.Code)
                                .ToArray()
                        }
                    );
                }

                await _aggregateChangesDispatcher.DispatchAsync(currentUser.AggregateChanges, ct);

                currentUser.ClearAggregateChanges();

                var response = new RefreshTokensResponse<Guid>(
                    currentUser.Id.Value,
                    currentUser.Role,
                    newTokens.Value.AccessToken,
                    newTokens.Value.UserRefreshToken.RefreshToken.Value
                );

                return Result<RefreshTokensResponse<Guid>>.Success(response);
            }, cancellationToken);

            if (result.IsFailure)
            {
                _logger.LogInformation(
                    "Token refresh rejected. " +
                    "UserId: {UserId}, RefreshTokenId: {RefreshTokenId}, ErrorCodes: {ErrorCodes}.",
                    userId.Value,
                    readRefreshToken.Id.Value,
                    string.Join(", ", result.Errors
                        .Select(error => error.Code)
                        .Distinct()
                    )
                );
            }
            else
            {
                _logger.LogDebug(
                    "Token refresh completed. " +
                    "UserId: {UserId}, PreviousRefreshTokenId: {PreviousRefreshTokenId}.",
                    userId.Value,
                    readRefreshToken.Id.Value
                );
            }

            return result;
        }
    }
}
