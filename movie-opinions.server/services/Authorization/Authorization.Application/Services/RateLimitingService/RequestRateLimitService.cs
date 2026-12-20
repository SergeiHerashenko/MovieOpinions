using Authorization.Application.Abstractions.RateLimiting;
using Authorization.Application.Abstractions.Services;
using Authorization.Application.Abstractions.UserContext;
using Authorization.Application.Common.RateLimiting;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.IpAddresses;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Services.RateLimitingService
{
    /// <summary>
    /// Реалізує прикладну перевірку обмежень частоти на основі контексту запиту і провайдера Rate Limiting.
    ///
    /// (Implements application-level rate-limit checks using request context and a rate-limiting provider.)
    /// </summary>
    internal class RequestRateLimitService : IRequestRateLimitService
    {
        private readonly IUserContext _userContext;
        private readonly IRateLimiter _rateLimiter;
        private readonly ILogger<RequestRateLimitService> _logger;

        /// <summary>
        /// Приймає контекст запиту, провайдер обмеження частоти та журнал діагностики.
        ///
        /// (Accepts the request context, rate-limiting provider, and diagnostics logger.)
        /// </summary>
        /// <param name="userContext">
        /// Джерело IP-адреси поточного запиту.
        ///
        /// (The current request IP address source.)
        /// </param>
        /// <param name="rateLimiter">
        /// Провайдер перевірки обмежень частоти.
        ///
        /// (The rate-limit check provider.)
        /// </param>
        /// <param name="logger">
        /// Журнал діагностичної інформації операції.
        ///
        /// (The operation diagnostics logger.)
        /// </param>
        public RequestRateLimitService(
            IUserContext userContext,
            IRateLimiter rateLimiter,
            ILogger<RequestRateLimitService> logger)
        {
            _userContext = userContext;
            _rateLimiter = rateLimiter;
            _logger = logger;
        }

        /// <summary>
        /// Створює доменну IP-адресу з контексту запиту та передає дію
        /// й ідентифікатор провайдеру обмежень.
        ///
        /// (Creates a domain IP address from request context and passes the action
        /// and identifier to the rate-limiting provider.)
        /// </summary>
        /// <param name="action">
        /// Тип операції, для якої застосовується обмеження.
        ///
        /// (The operation type to rate-limit.)
        /// </param>
        /// <param name="identifier">
        /// Ідентифікатор запиту або суб’єкта дії.
        ///
        /// (The request or action-subject identifier.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The cancellation token.)
        /// </param>
        /// <returns>
        /// Успіх дозволеної дії або помилки підготовки IP-адреси чи Rate Limiting.
        ///
        /// (Success for an allowed action or IP address preparation or rate-limit errors.)
        /// </returns>
        public async Task<Result> EnsureAllowedAsync(
            RateLimitAction action,
            string identifier,
            CancellationToken cancellationToken = default)
        {
            var ipAddressResult = IpAddress.Create(_userContext.GetIpAddress());

            if (ipAddressResult.IsFailure)
            {
                return Result.Failure(ipAddressResult.Errors);
            }

            var rateLimitResult = await _rateLimiter.EnsureAllowedAsync(
                action,
                ipAddressResult.Value,
                identifier,
                cancellationToken
            );

            if (rateLimitResult.IsFailure)
            {
                _logger.LogWarning(
                    "Request stopped by rate-limit check. Action: {RateLimitAction}, ErrorCodes: {ErrorCodes}.",
                    action,
                    string.Join(", ", rateLimitResult.Errors.Select(error => error.Code).Distinct())
                );

                return Result.Failure(rateLimitResult.Errors);
            }

            return Result.Success();
        }

        /// <summary>
        /// Повертає налаштовану тривалість вікна обмеження для заданої дії.
        ///
        /// (Gets the configured rate-limit window duration for the action.)
        /// </summary>
        /// <param name="action">
        /// Тип дії, для якої визначено обмеження частоти.
        ///
        /// (The action type associated with a rate limit.)
        /// </param>
        /// <returns>
        /// Налаштована тривалість вікна обмеження частоти, а не фактичний залишок часу.
        ///
        /// (The configured rate-limit window duration, not the actual remaining time.)
        /// </returns>
        public TimeSpan GetWindow(RateLimitAction action)
        {
            return _rateLimiter.GetWindow(action);
        }
    }
}
