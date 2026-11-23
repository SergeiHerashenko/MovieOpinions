using Authorization.Application.Common.Validation;
using Authorization.Domain.Common.Errors;
using FluentValidation;

namespace Authorization.Application.Features.Registration.StartRegistration.WithEmail
{
    /// <summary>
    /// Перевіряє вхідні дані початку реєстрації через email.
    ///
    /// (Validates input for starting registration with an email address.)
    /// </summary>
    /// <remarks>
    /// Призначений для виконання пайплайном валідації перед хендлером.
    ///
    /// (Intended to run in the validation pipeline before the handler.)
    /// </remarks>
    public class StartRegistrationWithEmailCommandValidator : AbstractValidator<StartRegistrationWithEmailCommand>
    {
        /// <summary>
        /// Задає перевірки наявності email, правил пароля, його підтвердження та прийняття умов.
        ///
        /// (Configures email presence, password rules, password confirmation, and terms acceptance checks.)
        /// </summary>
        public StartRegistrationWithEmailCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.Email.EmptyEmail);

            RuleFor(x => x.Password).PasswordRules();

            RuleFor(x => x.ConfirmPassword).ConfirmPasswordRules(x => x.Password);

            RuleFor(x => x.AcceptTerms).AcceptTermsRules();
        }
    }
}
