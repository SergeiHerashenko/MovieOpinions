using Authorization.Application.Common.Validation;
using Authorization.Domain.Common.Errors;
using FluentValidation;

namespace Authorization.Application.Features.Authentication.PasswordReset.ResendPasswordResetConfirmation
{
    public class ResendPasswordResetConfirmationCommandValidator
        : AbstractValidator<ResendPasswordResetConfirmationCommand>
    {
        public ResendPasswordResetConfirmationCommandValidator()
        {
            RuleFor(x => x.PasswordResetFlowToken)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.PasswordResetFlowToken.Empty);
        }
    }
}
