using Authorization.Application.Common.Validation;
using Authorization.Domain.Common.Errors;
using FluentValidation;

namespace Authorization.Application.Features.Registration.StartRegistration.WithPhone
{
    /// <summary>
    /// Визначає вхідну валідацію команди початку реєстрації через номер телефону.
    ///
    /// (Defines input validation for the registration-start command using phone number.)
    /// </summary>
    /// <remarks>
    /// Повна предметна перевірка логіна залишається за доменними Value Objects.
    ///
    /// (Full domain-specific login validation remains in the domain Value Objects.)
    /// </remarks>
    public class StartRegistrationWithPhoneCommandValidator : AbstractValidator<StartRegistrationWithPhoneCommand>
    {
        /// <summary>
        /// Налаштовує обов’язкові поля логіна, правила нового пароля, підтвердження пароля та згоду з умовами.
        ///
        /// (Configures required login fields, new-password rules, password confirmation, and terms acceptance.)
        /// </summary>
        public StartRegistrationWithPhoneCommandValidator()
        {
            RuleFor(x => x.CountryCode)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.CountryCode.EmptyCountryCode);

            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.NationalNumber.EmptyNationalNumber);

            RuleFor(x => x.Password).PasswordRules();

            RuleFor(x => x.ConfirmPassword).ConfirmPasswordRules(x => x.Password);

            RuleFor(x => x.AcceptTerms).AcceptTermsRules();
        }
    }
}
