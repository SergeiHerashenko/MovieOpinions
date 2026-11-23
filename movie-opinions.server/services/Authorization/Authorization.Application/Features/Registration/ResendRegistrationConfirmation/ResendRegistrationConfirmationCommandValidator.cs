using Authorization.Application.Common.Validation;
using Authorization.Domain.Common.Errors;
using FluentValidation;

namespace Authorization.Application.Features.Registration.ResendRegistrationConfirmation
{
    /// <summary>
    /// Перевіряє наявність flow token у запиті повторного надсилання.
    ///
    /// (Checks that a resend request provides a flow token.)
    /// </summary>
    public class ResendRegistrationConfirmationCommandValidator
        : AbstractValidator<ResendRegistrationConfirmationCommand>
    {
        /// <summary>
        /// Задає вимогу непорожнього токена реєстраційного потоку.
        ///
        /// (Requires a non-empty registration flow token.)
        /// </summary>
        public ResendRegistrationConfirmationCommandValidator()
        {
            RuleFor(x => x.RegistrationFlowToken)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.RegistrationFlowToken.Empty);
        }
    }
}
