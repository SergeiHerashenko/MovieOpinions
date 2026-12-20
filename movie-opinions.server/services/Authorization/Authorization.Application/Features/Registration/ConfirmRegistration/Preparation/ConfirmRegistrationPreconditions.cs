using Authorization.Application.Abstractions.Services;
using Authorization.Application.Common.RateLimiting;
using Authorization.Domain.Common.Results;
using Authorization.Domain.UsersPendingRegistration.ValueObjects;

namespace Authorization.Application.Features.Registration.ConfirmRegistration.Preparation
{
    internal sealed class ConfirmRegistrationPreconditions
    {
        private readonly IRequestRateLimitService _requestRateLimitService;

        public ConfirmRegistrationPreconditions(IRequestRateLimitService requestRateLimitService)
        {
            _requestRateLimitService = requestRateLimitService;
        }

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

            var rateLimitResult = await _requestRateLimitService.EnsureAllowedAsync(
                RateLimitAction.ConfirmRegistration,
                registrationToken.Value,
                cancellationToken
            );

            if (rateLimitResult.IsFailure)
            {
                return Result<RegistrationFlowToken>.Failure(rateLimitResult.Errors);
            }

            return Result<RegistrationFlowToken>.Success(registrationToken);
        }
    }
}
