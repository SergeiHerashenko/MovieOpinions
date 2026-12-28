using Authorization.Application.Common.Errors;
using Authorization.Application.Common.Validation;
using Authorization.Domain.Common.Errors;
using FluentValidation;

namespace Authorization.Application.Features.Authentication.PasswordReset.ConfirmPasswordResetRequest
{
    public class ConfirmPasswordResetRequestCommandValidator : AbstractValidator<ConfirmPasswordResetRequestCommand>
    {
        public ConfirmPasswordResetRequestCommandValidator()
        {
            RuleFor(x => x.ResetPasswordId)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.UserPasswordResetId.Empty);

            RuleFor(x => x.VerificationValue)
                .NotEmpty()
                    .WithApplicationErrorCode(ApplicationErrorCodes.ConfirmResetPassword.EmptyVerificationCode);
        }
    }
}
