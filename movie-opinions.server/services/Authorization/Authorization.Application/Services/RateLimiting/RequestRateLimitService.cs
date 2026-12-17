using Authorization.Application.Abstractions.RateLimiting;
using Authorization.Application.Abstractions.Services;
using Authorization.Application.Abstractions.UserContext;
using Authorization.Application.Common.RateLimiting;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.IpAddresses;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Services.RateLimiting
{
    internal class RequestRateLimitService : IRequestRateLimitService
    {
        private readonly IUserContext _userContext;
        private readonly IRateLimiter _rateLimiter;
        private readonly ILogger<RequestRateLimitService> _logger;

        public RequestRateLimitService(
            IUserContext userContext,
            IRateLimiter rateLimiter,
            ILogger<RequestRateLimitService> logger)
        {
            _userContext = userContext;
            _rateLimiter = rateLimiter;
            _logger = logger;
        }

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
                    RateLimitAction.StartRegistration,
                    string.Join(", ", rateLimitResult.Errors.Select(error => error.Code).Distinct())
                );

                return Result.Failure(rateLimitResult.Errors);
            }

            return Result.Success();
        }
    }
}
