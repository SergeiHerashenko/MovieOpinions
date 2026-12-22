using Authorization.Application.Common.Validation;
using Authorization.Domain.Common.Errors;
using FluentValidation;

namespace Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset.WithEmail
{
    public class RequestPasswordResetWithEmailCommandValidator
        : AbstractValidator<RequestPasswordResetWithEmailCommand>
    {
        public RequestPasswordResetWithEmailCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.Email.EmptyEmail);
        }
    }
}
