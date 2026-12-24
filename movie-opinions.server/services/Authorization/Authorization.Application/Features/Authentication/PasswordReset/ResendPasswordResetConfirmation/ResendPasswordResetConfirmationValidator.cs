using Authorization.Application.Common.Validation;
using Authorization.Domain.Common.Errors;
using FluentValidation;

namespace Authorization.Application.Features.Authentication.PasswordReset.ResendPasswordResetConfirmation
{
    public class ResendPasswordResetConfirmationValidator : AbstractValidator<ResendPasswordResetConfirmationCommand>
    {
        public ResendPasswordResetConfirmationValidator()
        {
            RuleFor(x => x.PasswordResetFlowToken)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.PasswordResetFlowToken.Empty);
        }
    }
}
