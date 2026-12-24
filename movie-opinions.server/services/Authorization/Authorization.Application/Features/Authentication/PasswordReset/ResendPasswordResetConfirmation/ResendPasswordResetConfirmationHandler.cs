using Authorization.Application.Abstractions.Clock;
using Authorization.Application.Abstractions.Persistence.ReadRepositories;
using Authorization.Application.Abstractions.Services;
using Authorization.Application.Common.RateLimiting;
using Authorization.Application.Features.Authentication.PasswordReset.ResendPasswordResetConfirmation.Errors;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.PasswordResetFlowTokens;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Authentication.PasswordReset.ResendPasswordResetConfirmation
{
    internal class ResendPasswordResetConfirmationHandler
        : IRequestHandler<ResendPasswordResetConfirmationCommand, Result<ResendPasswordResetConfirmationResponse>>
    {
        private readonly IRequestRateLimitService _requestRateLimitService;
        private readonly IUserPasswordResetReadRepository _userPasswordResetReadRepository;
        private readonly ILogger<ResendPasswordResetConfirmationHandler> _logger;
        private readonly IClock _clock;

        public ResendPasswordResetConfirmationHandler(
            IRequestRateLimitService requestRateLimitService,
            IUserPasswordResetReadRepository userPasswordResetReadRepository,
            ILogger<ResendPasswordResetConfirmationHandler> logger,
            IClock clock)
        {
            _requestRateLimitService = requestRateLimitService;
            _userPasswordResetReadRepository = userPasswordResetReadRepository;
            _logger = logger;
            _clock = clock;
        }

        public async Task<Result<ResendPasswordResetConfirmationResponse>> Handle(
            ResendPasswordResetConfirmationCommand command,
            CancellationToken cancellationToken = default)
        {
            var passwordResetFlowTokenResult = PasswordResetFlowToken.Parse(command.PasswordResetFlowToken);

            if (passwordResetFlowTokenResult.IsFailure)
            {
                return Result<ResendPasswordResetConfirmationResponse>.Failure(passwordResetFlowTokenResult.Errors);
            }

            var passwordResetFlowToken = passwordResetFlowTokenResult.Value;

            var rateLimitResult = await _requestRateLimitService.EnsureAllowedAsync(
                RateLimitAction.ResendResetPasswordConfirmation,
                passwordResetFlowToken.Value,
                cancellationToken
            );

            if (rateLimitResult.IsFailure)
            {
                return Result<ResendPasswordResetConfirmationResponse>.Failure(rateLimitResult.Errors);
            }

            var resetPassword = await _userPasswordResetReadRepository.GetActiveByFlowTokenAsync(
                passwordResetFlowToken,
                cancellationToken
            );

            if (resetPassword is null)
            {
                _logger.LogInformation(
                    "Reset password confirmation resend rejected. Reason: ResetPasswordNotFound."
                );

                return Result<ResendPasswordResetConfirmationResponse>.Failure(
                    ResendPasswordResetConfirmationErrors
                        .RegistrationNotFound<ResendPasswordResetConfirmationHandler>()
                );
            }

            if (!resetPassword.IsActive(_clock.UtcNow))
            {
                _logger.LogInformation(
                    "Reset password confirmation resend rejected. Reason: ResetPasswordExpired, " +
                    "UserPasswordResetId: {UserPasswordResetId}.",
                    resetPassword.Id
                );

                return Result<ResendPasswordResetConfirmationResponse>.Failure(
                    ResendPasswordResetConfirmationErrors
                        .RegistrationIsExpired<ResendPasswordResetConfirmationHandler>()
                );
            }
        }
    }
}
