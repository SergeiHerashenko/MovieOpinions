using Authorization.Application.Abstractions.RateLimiting;
using Authorization.Application.Abstractions.UserContext;
using Authorization.Application.Common.RateLimiting;
using Authorization.Domain.Results;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.IpAddresses;
using Authorization.Domain.UsersPendingRegistration.ValueObjects;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Registration.ConfirmRegistration.Handler
{
    /// <summary>
    /// Перевіряє початкові передумови підтвердження до звернення по дані реєстрації.
    ///
    /// (Checks initial confirmation preconditions before registration data is loaded.)
    /// </summary>
    public sealed class ConfirmRegistrationPreconditions
    {
        private readonly IUserContext _userContext;
        private readonly IRateLimiter _rateLimiter;
        private readonly ILogger<ConfirmRegistrationPreconditions> _logger;

        /// <summary>
        /// Приймає контекст запиту та лімітер спроб підтвердження.
        ///
        /// (Accepts the request context and the confirmation attempt limiter.)
        /// </summary>
        public ConfirmRegistrationPreconditions(
            IUserContext userContext,
            IRateLimiter rateLimiter,
            ILogger<ConfirmRegistrationPreconditions> logger)
        {
            _userContext = userContext;
            _rateLimiter = rateLimiter;
            _logger = logger;
        }

        /// <summary>
        /// Розбирає flow token, перевіряє IP-адресу та застосовує ліміт спроб підтвердження.
        ///
        /// (Parses the flow token, validates the IP address, and applies the confirmation attempt limit.)
        /// </summary>
        /// <returns>
        /// Перевірений доменний flow token або очікувані помилки передумов.
        ///
        /// (The validated domain flow token or expected precondition errors.)
        /// </returns>
        public async Task<Result<RegistrationFlowToken>> EnsureCanProceedAsync(
            string registrationFlowToken,
            CancellationToken cancellationToken = default)
        {
            var registrationFlowTokenResult = RegistrationFlowToken.Parse(registrationFlowToken);

            if (registrationFlowTokenResult.IsFailure)
            {
                return Result<RegistrationFlowToken>.Failure(registrationFlowTokenResult.Errors);
            }

            var registrationToken = registrationFlowTokenResult.Value;
            var ipAddressResult = IpAddress.Create(_userContext.GetIpAddress());

            if (ipAddressResult.IsFailure)
            {
                return Result<RegistrationFlowToken>.Failure(ipAddressResult.Errors);
            }

            var ipAddress = ipAddressResult.Value;

            var rateLimitResult = await _rateLimiter.EnsureAllowedAsync(
                RateLimitAction.ConfirmRegistration,
                ipAddress,
                registrationToken.Value,
                cancellationToken
            );

            if (rateLimitResult.IsFailure)
            {
                _logger.LogWarning(
                    "Request stopped by rate-limit check. Action: {RateLimitAction}, ErrorCodes: {ErrorCodes}.",
                    RateLimitAction.ConfirmRegistration,
                    string.Join(", ", rateLimitResult.Errors.Select(error => error.Code).Distinct())
                );

                return Result<RegistrationFlowToken>.Failure(rateLimitResult.Errors);
            }

            return Result<RegistrationFlowToken>.Success(registrationToken);
        }
    }
}
