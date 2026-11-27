using Authorization.Application.Common.Validation;
using Authorization.Domain.Common.Errors;
using FluentValidation;

namespace Authorization.Application.Features.Authentication.SignIn.WithPhone
{
    /// <summary>
    /// Перевіряє наявність обов’язкових полів команди входу з типізованими доменними кодами помилок.
    ///
    /// (Checks required sign-in command fields using typed domain error codes.)
    /// </summary>
    /// <remarks>
    /// Формат логіна перевіряють доменні value objects під час обробки команди.
    ///
    /// (Domain value objects validate the login format when the command is handled.)
    /// </remarks>
    public class SignInWithPhoneCommandValidator : AbstractValidator<SignInWithPhoneCommand>
    {
        /// <summary>
        /// Налаштовує перевірки обов’язкових полів і їхні типізовані коди помилок.
        ///
        /// (Configures required-field rules and their typed error codes.)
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
