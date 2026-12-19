using Authorization.Application.Common.Validation;
using Authorization.Domain.Common.Errors;
using FluentValidation;

namespace Authorization.Application.Features.Registration.StartRegistration.WithEmail
{
    /// <summary>
    /// Визначає вхідну валідацію команди початку реєстрації через електронну пошту.
    ///
    /// (Defines input validation for the registration-start command using email.)
    /// </summary>
    /// <remarks>
    /// Повна предметна перевірка логіна залишається за доменними Value Objects.
    ///
    /// (Full domain-specific login validation remains in the domain Value Objects.)
    /// </remarks>
    public class StartRegistrationWithEmailCommandValidator : AbstractValidator<StartRegistrationWithEmailCommand>
    {
        /// <summary>
        /// Налаштовує обов’язкові поля логіна, правила нового пароля, підтвердження пароля та згоду з умовами.
        ///
        /// (Configures required login fields, new-password rules, password confirmation, and terms acceptance.)
        /// </summary>
        public StartRegistrationWithEmailCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.Email.EmptyEmail);

            RuleFor(x => x.Password).PasswordRules();

            RuleFor(x => x.ConfirmPassword).ConfirmPasswordRules(x => x.Password);

            RuleFor(x => x.AcceptTerms).AcceptTermsRules();
        }
    }
}
