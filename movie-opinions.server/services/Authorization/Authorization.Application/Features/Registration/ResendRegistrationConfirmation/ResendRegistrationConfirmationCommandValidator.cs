using Authorization.Application.Common.Validation;
using Authorization.Domain.Common.Errors;
using FluentValidation;

namespace Authorization.Application.Features.Registration.ResendRegistrationConfirmation
{
    public class ResendRegistrationConfirmationCommandValidator
        : AbstractValidator<ResendRegistrationConfirmationCommand>
    {
        public ResendRegistrationConfirmationCommandValidator()
        {
            RuleFor(x => x.RegistrationFlowToken)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.RegistrationFlowToken.Empty);
        }
    }
}
