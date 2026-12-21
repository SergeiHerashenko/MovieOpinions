using Authorization.Application.Common.Validation;
using Authorization.Domain.Common.Errors;
using FluentValidation;

namespace Authorization.Application.Features.Authentication.SignIn.WithPhone
{
    public class SignInWithPhoneCommandValidator : AbstractValidator<SignInWithPhoneCommand>
    {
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
