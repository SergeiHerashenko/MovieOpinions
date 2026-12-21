using Authorization.Application.Common.Validation;
using Authorization.Domain.Common.Errors;
using FluentValidation;

namespace Authorization.Application.Features.Authentication.LogOut
{
    public class LogOutCommandValidator : AbstractValidator<LogOutCommand>
    {
        public LogOutCommandValidator()
        {
            RuleFor(x => x.RefreshToken)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.RefreshToken.Empty);
        }
    }
}
