using Authorization.Application.Common.Validation;
using Authorization.Domain.Common.Errors;
using FluentValidation;

namespace Authorization.Application.Features.Authentication.PasswordReset.CompletePasswordReset
{
    /// <summary>
    /// Перевіряє вхідні дані команди завершення відновлення пароля,
    /// включно з новим паролем та його підтвердженням.
    ///
    /// (Validates password reset completion input,
    /// including the new password and its confirmation.)
    /// </summary>
    /// <remarks>
    /// Використовує спільні правила валідації пароля та специфічні правила його підтвердження.
    /// Перевірка формату токена та остаточна валідація пароля виконуються доменними об'єктами.
    ///
    /// (Uses shared password validation rules and workflow-specific confirmation rules.
    /// Token format and final password validation are handled by domain objects.)
    /// </remarks>
    public class CompletePasswordResetCommandValidator : AbstractValidator<CompletePasswordResetCommand>
    {
        /// <summary>
        /// Налаштовує правила перевірки ідентифікатора запиту, токена, нового пароля
        /// та його підтвердження з відповідними доменними й прикладними кодами помилок.
        ///
        /// (Configures validation rules for the request identifier, token, new password,
        /// and its confirmation with the corresponding domain and application error codes.)
        /// </summary>
        public CompletePasswordResetCommandValidator()
        {
            RuleFor(x => x.ResetPasswordId)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.UserPasswordResetId.Empty);

            RuleFor(x => x.PasswordResetFlowToken)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.PasswordResetFlowToken.Empty);

            RuleFor(x => x.NewPassword).PasswordRules();

            RuleFor(x => x.ConfirmNewPassword).ConfirmResetPasswordRules(x => x.NewPassword);
        }
    }
}
