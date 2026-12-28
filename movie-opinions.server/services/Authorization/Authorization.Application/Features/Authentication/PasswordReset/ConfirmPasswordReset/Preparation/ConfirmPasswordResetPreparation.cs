using Authorization.Application.Abstractions.Communication;
using Authorization.Application.Abstractions.Persistence.ReadRepositories;
using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Application.Contracts.Verification;
using Authorization.Application.Features.Authentication.PasswordReset.ConfirmPasswordReset.Errors;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.Users.Entities.UsersPasswordReset.Errors;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.PasswordResetFlowTokens;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Authentication.PasswordReset.ConfirmPasswordReset.Preparation
{
    internal sealed class ConfirmPasswordResetPreparation
    {
        private readonly IUserPasswordResetReadRepository _userPasswordResetReadRepository;
        private readonly IUserReadRepository _userReadRepository;
        private readonly IVerificationSender _verificationSender;
        private readonly ILogger<ConfirmPasswordResetPreparation> _logger;

        public ConfirmPasswordResetPreparation(
            IUserPasswordResetReadRepository userPasswordResetReadRepository,
            IUserReadRepository userReadRepository,
            IVerificationSender verificationSender,
            ILogger<ConfirmPasswordResetPreparation> logger)
        {
            _userPasswordResetReadRepository = userPasswordResetReadRepository;
            _userReadRepository = userReadRepository;
            _verificationSender = verificationSender;
            _logger = logger;
        }

        public async Task<Result<User>> PrepareAsync(
            PasswordResetFlowToken passwordResetFlowToken,
            string verificationCode,
            DateTimeOffset now,
            CancellationToken cancellationToken = default)
        {
            var resetPassword = await _userPasswordResetReadRepository.GetActiveByFlowTokenAsync(
                passwordResetFlowToken,
                cancellationToken
            );

            if (resetPassword is null)
            {
                return Result<User>.Failure(ConfirmPasswordResetErrors.NotFoundToken<ConfirmPasswordResetPreparation>());
            }

            if (resetPassword.IsActive(now))
            {
                return Result<User>.Failure(PasswordResetErrors.ExpiredReset<ConfirmPasswordResetPreparation>());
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

                return Result<User>.Failure(verificationResult.Errors);
            }

            var currentUser = await _userReadRepository.GetUserByIdAsync(resetPassword.UserId, cancellationToken);

            if (currentUser is null)
            {
                throw ApplicationInvalidOperationException.UnexpectedResult<ConfirmPasswordResetPreparation>(
                    nameof(currentUser),
                    OperationType.Read,
                    "Session creation failed after successful refresh token consumption.",
                    context: new Dictionary<string, object>
                    {
                        ["ResetPasswordId"] = resetPassword.Id.Value,
                    }
                );
            }

            return Result<User>.Success(currentUser);
        }
    }
}
