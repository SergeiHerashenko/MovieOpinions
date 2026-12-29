using Authorization.Application.Common.Validation;
using Authorization.Domain.Common.Errors;
using FluentValidation;

namespace Authorization.Application.Features.Authentication.PasswordReset.CompletePasswordReset
{
    /// <summary>
    /// Перевіряє наявність обов'язкових вхідних даних команди завершення відновлення пароля.
    ///
    /// (Validates the required input for the password reset completion command.)
    /// </summary>
    /// <remarks>
    /// Перевірки формату токена та правил створення нового пароля виконуються доменними об'єктами.
    ///
    /// (Token format and new-password creation rules are validated by domain objects.)
    /// </remarks>
    public class CompletePasswordResetCommandValidator : AbstractValidator<CompletePasswordResetCommand>
    {
        /// <summary>
        /// Налаштовує перевірки непорожнього ідентифікатора запиту, токена та нового пароля
        /// з відповідними доменними кодами помилок.
        ///
        /// (Configures non-empty request identifier, token, and new-password checks
        /// with the corresponding domain error codes.)
        /// </summary>
        public CompletePasswordResetCommandValidator()
        {
            RuleFor(x => x.ResetPasswordId)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.UserPasswordResetId.Empty);

            RuleFor(x => x.PasswordResetFlowToken)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.PasswordResetFlowToken.Empty);

            RuleFor(x => x.NewPassword)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.PlainPassword.EmptyPlainPassword);
        }
    }
}
