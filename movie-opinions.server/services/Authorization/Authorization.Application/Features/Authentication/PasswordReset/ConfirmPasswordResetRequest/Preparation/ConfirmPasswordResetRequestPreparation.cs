using Authorization.Application.Abstractions.Communication;
using Authorization.Application.Abstractions.Persistence.ReadRepositories;
using Authorization.Application.Contracts.Verification;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Entities.UsersPasswordReset.Errors;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.UserPasswordResetIds;
using Authorization.Domain.Users.ValueObjects;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Authentication.PasswordReset.ConfirmPasswordResetRequest.Preparation
{
    internal sealed class ConfirmPasswordResetRequestPreparation
    {
        private readonly IUserPasswordResetReadRepository _userPasswordResetReadRepository;
        private readonly IVerificationSender _verificationSender;
        private readonly ILogger<ConfirmPasswordResetRequestPreparation> _logger;

        public ConfirmPasswordResetRequestPreparation(
            IUserPasswordResetReadRepository userPasswordResetReadRepository,
            IVerificationSender verificationSender,
            ILogger<ConfirmPasswordResetRequestPreparation> logger)
        {
            _userPasswordResetReadRepository = userPasswordResetReadRepository;
            _verificationSender = verificationSender;
            _logger = logger;
        }

        public async Task<Result<UserId>> PrepareAsync(
            UserPasswordResetId resetPasswordId,
            string verificationCode,
            DateTimeOffset now,
            CancellationToken cancellationToken = default)
        {
            var resetPassword = await _userPasswordResetReadRepository.GetActiveByIdAsync(
                resetPasswordId,
                cancellationToken
            );

            if (resetPassword is null)
            {
                return Result<UserId>.Failure(
                    PasswordResetErrors.NotFoundReset<ConfirmPasswordResetRequestPreparation>()
                );
            }

            if (!resetPassword.IsActive(now))
            {
                return Result<UserId>.Failure(
                    PasswordResetErrors.ExpiredReset<ConfirmPasswordResetRequestPreparation>()
                );
            }

            var verificationCommand = VerificationRequest.Create(
                resetPassword.Id,
                VerificationType.ConfirmResetPassword,
                verificationCode
            );

            var verificationResult = await _verificationSender.VerifyCodeAsync(verificationCommand, cancellationToken);

            if (verificationResult.IsFailure)
            {
                _logger.LogInformation(
                    "Reset password did not succeed. ResetPasswordId: {ResetPasswordId}, " +
                    "ErrorCodes: {ErrorCodes}.",
                    resetPassword.Id.Value,
                    string.Join(", ", verificationResult.Errors.Select(error => error.Code).Distinct())
                );

                return Result<UserId>.Failure(verificationResult.Errors);
            }

            return Result<UserId>.Success(resetPassword.UserId);
        }
    }
}
