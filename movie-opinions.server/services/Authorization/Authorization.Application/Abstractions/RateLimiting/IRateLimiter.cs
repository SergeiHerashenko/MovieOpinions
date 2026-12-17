using Authorization.Application.Common.RateLimiting;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.IpAddresses;

namespace Authorization.Application.Abstractions.RateLimiting
{
    public interface IRateLimiter
    {
        Task<Result> EnsureAllowedAsync(
            RateLimitAction rateLimitAction,
            IpAddress ipAddress,
            string identifier,
            CancellationToken cancellationToken = default);

        TimeSpan GetWindow(RateLimitAction rateLimitAction);
    }
}
