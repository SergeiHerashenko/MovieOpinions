using Authorization.Application.Common.Errors;
using Authorization.Application.Common.Validation;
using Authorization.Domain.Common.Errors;
using FluentValidation;

namespace Authorization.Application.Features.Authentication.PasswordReset.ConfirmPasswordReset
{
    public class ConfirmPasswordResetCommandValidator : AbstractValidator<ConfirmPasswordResetCommand>
    {
        public ConfirmPasswordResetCommandValidator()
        {
            RuleFor(x => x.PasswordResetFlowToken)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.ConfirmationFlowToken.Empty);

            RuleFor(x => x.VerificationValue)
                .NotEmpty()
                    .WithApplicationErrorCode(ApplicationErrorCodes.ConfirmResetPassword.EmptyVerificationCode);
        }
    }
}
