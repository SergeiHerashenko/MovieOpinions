using Authorization.Application.Common.RateLimiting;
using Authorization.Domain.Common.Results;

namespace Authorization.Application.Abstractions.Services
{
    public interface IRequestRateLimitService
    {
        Task<Result> EnsureAllowedAsync(
            RateLimitAction action,
            string identifier,
            CancellationToken cancellationToken = default);
    }
}
