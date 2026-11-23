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
    /// <remarks>
    /// Формат flow token і допустимість доменних переходів перевіряються під час виконання сценарію.
    ///
    /// (The flow-token format and permitted domain transitions are checked during use case execution.)
    /// </remarks>
    public class ConfirmRegistrationCommandValidator : AbstractValidator<ConfirmRegistrationCommand>
    {
        /// <summary>
        /// Задає перевірку токена на null і перевірку непорожнього значення підтвердження.
        ///
        /// (Configures a non-null token check and a non-empty confirmation-value check.)
        /// </summary>
        public ConfirmRegistrationCommandValidator()
        {
            RuleFor(x => x.RegistrationToken)
                .NotNull()
                    .WithDomainErrorCode(DomainErrorCodes.RegistrationFlowToken.Empty);

            RuleFor(x => x.VerificationValue)
                .NotEmpty()
                    .WithApplicationErrorCode(ApplicationErrorCodes.ConfirmRegistration.EmptyVerificationCode);
        }
    }
}
