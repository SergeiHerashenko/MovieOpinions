using Authorization.Application.Common.Validation;
using Authorization.Domain.Common.Errors;
using FluentValidation;

namespace Authorization.Application.Features.Registration.StartRegistration.WithPhone
{
    /// <summary>
    /// Перевіряє вхідні дані початку реєстрації через телефон.
    ///
    /// (Validates input for starting registration with a phone number.)
    /// </summary>
    /// <remarks>
    /// Формат і сумісність складових номера перевіряють доменні VO в хендлері.
    ///
    /// (The domain value objects in the handler validate the format
    /// and compatibility of the number components.)
    /// </remarks>
    public class StartRegistrationWithPhoneCommandValidator : AbstractValidator<StartRegistrationWithPhoneCommand>
    {
        /// <summary>
        /// Задає перевірки наявності складових номера, правил пароля, його підтвердження та прийняття умов.
        ///
        /// (Configures phone-component presence, password rules, password confirmation, and terms acceptance
        /// checks.)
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
