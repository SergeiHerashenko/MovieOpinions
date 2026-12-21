using Authorization.Application.Common.Validation;
using Authorization.Domain.Common.Errors;
using FluentValidation;

namespace Authorization.Application.Features.Authentication.SignIn.WithPhone
{
    /// <summary>
    /// Перевіряє обов’язкові поля входу через номер телефону.
    ///
    /// (Validates required sign-in fields for the phone number.)
    /// </summary>
    public class SignInWithPhoneCommandValidator : AbstractValidator<SignInWithPhoneCommand>
    {
        /// <summary>
        /// Налаштовує правила з типізованими кодами помилок.
        ///
        /// (Configures rules with typed error codes.)
        /// </summary>
        public SignInWithPhoneCommandValidator()
        {
            RuleFor(x => x.CountryCode)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.CountryCode.EmptyCountryCode);

            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.NationalNumber.EmptyNationalNumber);


            RuleFor(x => x.Password)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.PlainPassword.EmptyPlainPassword);
        }
    }
}
