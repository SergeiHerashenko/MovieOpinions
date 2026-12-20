using Authorization.Application.Common.Validation;
using Authorization.Domain.Common.Errors;
using FluentValidation;

namespace Authorization.Application.Features.Registration.ResendRegistrationConfirmation
{
    /// <summary>
    /// Перевіряє обов’язкові вхідні дані команди повторного надсилання підтвердження.
    ///
    /// (Validates required input for the resending confirmation command.)
    /// </summary>
    public class ResendRegistrationConfirmationCommandValidator
        : AbstractValidator<ResendRegistrationConfirmationCommand>
    {
        /// <summary>
        /// Налаштовує перевірку наявності токена сценарію з типізованими кодами помилок.
        ///
        /// (Configures required-value validation for the flow token with typed error codes.)
        /// </summary>
        public ResendRegistrationConfirmationCommandValidator()
        {
            RuleFor(x => x.RegistrationFlowToken)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.RegistrationFlowToken.Empty);
        }
    }
}
