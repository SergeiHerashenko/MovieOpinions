using Authorization.Application.Common.Validation;
using Authorization.Domain.Common.Errors;
using FluentValidation;

namespace Authorization.Application.Features.Authentication.PasswordReset.ResendPasswordResetConfirmation
{
    /// <summary>
    /// Перевіряє обов'язковість токена сценарію відновлення пароля.
    ///
    /// (Checks that the password reset flow token is provided.)
    /// </summary>
    /// <remarks>
    /// Формат токена та чинність запиту перевіряються в обробнику команди.
    ///
    /// (The token format and request activity are validated in the command handler.)
    /// </remarks>
    public class ResendPasswordResetConfirmationCommandValidator
        : AbstractValidator<ResendPasswordResetConfirmationCommand>
    {
        /// <summary>
        /// Налаштовує правило перевірки обов'язкового токена з відповідним доменним кодом помилки.
        ///
        /// (Configures the required-token validation rule with its corresponding domain error code.)
        /// </summary>
        public ResendPasswordResetConfirmationCommandValidator()
        {
            RuleFor(x => x.PasswordResetFlowToken)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.PasswordResetFlowToken.Empty);
        }
    }
}
