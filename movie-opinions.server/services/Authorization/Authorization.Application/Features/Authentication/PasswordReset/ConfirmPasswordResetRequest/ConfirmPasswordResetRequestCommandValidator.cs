using Authorization.Application.Common.Errors;
using Authorization.Application.Common.Validation;
using Authorization.Domain.Common.Errors;
using FluentValidation;

namespace Authorization.Application.Features.Authentication.PasswordReset.ConfirmPasswordResetRequest
{
    /// <summary>
    /// Перевіряє обов’язкові вхідні дані команди підтвердження запиту на відновлення пароля.
    ///
    /// (Validates required input for the password reset request confirmation command.)
    /// </summary>
    public class ConfirmPasswordResetRequestCommandValidator : AbstractValidator<ConfirmPasswordResetRequestCommand>
    {
        /// <summary>
        /// Вимагає непорожній ідентифікатор запиту та значення верифікації.
        ///
        /// (Requires a non-empty request identifier and verification value.)
        /// </summary>
        public ConfirmPasswordResetRequestCommandValidator()
        {
            RuleFor(x => x.ResetPasswordId)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.UserPasswordResetId.Empty);

            RuleFor(x => x.VerificationValue)
                .NotEmpty()
                    .WithApplicationErrorCode(ApplicationErrorCodes.ConfirmResetPassword.EmptyVerificationCode);
        }
    }
}
