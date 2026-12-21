using Authorization.Application.Common.Validation;
using Authorization.Domain.Common.Errors;
using FluentValidation;

namespace Authorization.Application.Features.Authentication.SignIn.WithEmail
{
    /// <summary>
    /// Перевіряє обов’язкові поля входу через електронну адресу.
    ///
    /// (Validates required sign-in fields for the email address.)
    /// </summary>
    public class SignInWithEmailCommandValidator : AbstractValidator<SignInWithEmailCommand>
    {
        /// <summary>
        /// Налаштовує правила з типізованими кодами помилок.
        ///
        /// (Configures rules with typed error codes.)
        /// </summary>
        public SignInWithEmailCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.Email.EmptyEmail);

            RuleFor(x => x.Password)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.PlainPassword.EmptyPlainPassword);
        }
    }
}
