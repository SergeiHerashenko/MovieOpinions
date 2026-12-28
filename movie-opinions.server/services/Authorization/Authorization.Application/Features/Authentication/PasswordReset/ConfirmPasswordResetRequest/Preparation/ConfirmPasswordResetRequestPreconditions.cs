using Authorization.Application.Abstractions.Services;
using Authorization.Application.Common.RateLimiting;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.UserPasswordResetIds;

namespace Authorization.Application.Features.Authentication.PasswordReset.ConfirmPasswordResetRequest.Preparation
{
    internal sealed class ConfirmPasswordResetRequestPreconditions
    {
        private readonly IRequestRateLimitService _requestRateLimitService;

        public ConfirmPasswordResetRequestPreconditions(IRequestRateLimitService requestRateLimitService)
        {
            _requestRateLimitService = requestRateLimitService;
        }

        public async Task<Result<UserPasswordResetId>> EnsureCanProceedAsync(
            Guid resetPasswordId,
            CancellationToken cancellationToken = default)
        {
            var passwordResetIdResult = UserPasswordResetId.Parse(resetPasswordId);

            if (passwordResetIdResult.IsFailure)
            {
                return Result<UserPasswordResetId>.Failure(passwordResetIdResult.Errors);
            }

            var passwordResetId = passwordResetIdResult.Value;

            var rateLimitResult = await _requestRateLimitService.EnsureAllowedAsync(
                RateLimitAction.ConfirmResetPassword,
                passwordResetId.Value.ToString(),
                cancellationToken
            );

            if (rateLimitResult.IsFailure)
            {
                return Result<UserPasswordResetId>.Failure(rateLimitResult.Errors);
            }

            return Result<UserPasswordResetId>.Success(passwordResetId);
        }
    }
}
