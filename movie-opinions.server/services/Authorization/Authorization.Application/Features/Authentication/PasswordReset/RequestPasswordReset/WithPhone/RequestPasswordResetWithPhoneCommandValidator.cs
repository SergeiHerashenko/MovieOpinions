using Authorization.Application.Common.Validation;
using Authorization.Domain.Common.Errors;
using FluentValidation;

namespace Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset.WithPhone
{
    public class RequestPasswordResetWithPhoneCommandValidator
        : AbstractValidator<RequestPasswordResetWithPhoneCommand>
    {
        public RequestPasswordResetWithPhoneCommandValidator()
        {
            RuleFor(x => x.CountryCode)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.CountryCode.EmptyCountryCode);

            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.NationalNumber.EmptyNationalNumber);
        }
    }
}
