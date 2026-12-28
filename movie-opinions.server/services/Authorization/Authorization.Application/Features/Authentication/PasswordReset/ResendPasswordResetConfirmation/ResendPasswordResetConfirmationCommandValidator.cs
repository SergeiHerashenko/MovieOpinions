using Authorization.Application.Common.Validation;
using Authorization.Domain.Common.Errors;
using FluentValidation;

namespace Authorization.Application.Features.Authentication.PasswordReset.ResendPasswordResetConfirmation
{
    /// <summary>
    /// Перевіряє обов’язкові вхідні дані команди повторного надсилання сповіщення.
    ///
    /// (Validates required input for the notification resend command.)
    /// </summary>
    public class ResendPasswordResetConfirmationCommandValidator
        : AbstractValidator<ResendPasswordResetConfirmationCommand>
    {
        /// <summary>
        /// Вимагає непорожній ідентифікатор запиту на відновлення пароля.
        ///
        /// (Requires a non-empty password reset request identifier.)
        /// </summary>
        public ResendPasswordResetConfirmationCommandValidator()
        {
            RuleFor(x => x.ResetPasswordId)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.UserPasswordResetId.Empty);
        }
    }
}
