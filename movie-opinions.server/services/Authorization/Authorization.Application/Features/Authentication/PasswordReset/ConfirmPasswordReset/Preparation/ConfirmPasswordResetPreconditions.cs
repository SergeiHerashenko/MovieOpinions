using Authorization.Application.Abstractions.Services;
using Authorization.Application.Common.RateLimiting;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.PasswordResetFlowTokens;
using System.Security.Cryptography;
using System.Text;

namespace Authorization.Application.Features.Authentication.PasswordReset.ConfirmPasswordReset.Preparation
{
    internal sealed class ConfirmPasswordResetPreconditions
    {
        private readonly IRequestRateLimitService _requestRateLimitService;

        public ConfirmPasswordResetPreconditions(IRequestRateLimitService requestRateLimitService)
        {
            _requestRateLimitService = requestRateLimitService;
        }

        public async Task<Result<PasswordResetFlowToken>> EnsureCanProceedAsync(
            string passwordResetDlowToken,
            CancellationToken cancellationToken = default)
        {
            var resetPasswordTokenResult = PasswordResetFlowToken.Parse(passwordResetDlowToken);

            if (resetPasswordTokenResult.IsFailure)
            {
                return Result<PasswordResetFlowToken>.Failure(resetPasswordTokenResult.Errors);
            }

            var resetPasswordToken = resetPasswordTokenResult.Value;

            var rateLimitIdentifier = Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(resetPasswordToken.Value))
            );

            var rateLimitResult = await _requestRateLimitService.EnsureAllowedAsync(
                RateLimitAction.ConfirmResetPassword,
                rateLimitIdentifier,
                cancellationToken
            );

            if (rateLimitResult.IsFailure)
            {
                return Result<PasswordResetFlowToken>.Failure(rateLimitResult.Errors);
            }

            return Result<PasswordResetFlowToken>.Success(resetPasswordToken);
        }
    }
}
