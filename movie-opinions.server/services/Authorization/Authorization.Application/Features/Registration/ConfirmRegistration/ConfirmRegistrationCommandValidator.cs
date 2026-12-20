using Authorization.Application.Common.Errors;
using Authorization.Application.Common.Validation;
using Authorization.Domain.Common.Errors;
using FluentValidation;

namespace Authorization.Application.Features.Registration.ConfirmRegistration
{
    /// <summary>
    /// Перевіряє обов’язкові вхідні дані команди підтвердження реєстрації.
    ///
    /// (Validates required input for the registration confirmation command.)
    /// </summary>
    public class ConfirmRegistrationCommandValidator : AbstractValidator<ConfirmRegistrationCommand>
    {
        /// <summary>
        /// Налаштовує перевірку наявності токена сценарію та коду підтвердження з типізованими кодами помилок.
        ///
        /// (Configures required-value validation for the flow token and confirmation code with typed error codes.)
        /// </summary>
        public ConfirmRegistrationCommandValidator()
        {
            RuleFor(x => x.RegistrationToken)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.RegistrationFlowToken.Empty);

            RuleFor(x => x.VerificationValue)
                .NotEmpty()
                    .WithApplicationErrorCode(ApplicationErrorCodes.ConfirmRegistration.EmptyVerificationCode);
        }
    }
}
