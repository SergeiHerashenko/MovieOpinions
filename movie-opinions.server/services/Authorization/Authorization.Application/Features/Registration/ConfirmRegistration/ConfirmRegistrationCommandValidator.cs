using Authorization.Application.Common.Errors;
using Authorization.Application.Common.Validation;
using Authorization.Domain.Common.Errors;
using FluentValidation;

namespace Authorization.Application.Features.Registration.ConfirmRegistration
{
    public class ConfirmRegistrationCommandValidator : AbstractValidator<ConfirmRegistrationCommand>
    {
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
