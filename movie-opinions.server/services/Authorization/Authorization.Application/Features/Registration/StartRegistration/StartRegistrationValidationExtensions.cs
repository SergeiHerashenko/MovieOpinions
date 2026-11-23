using Authorization.Application.Common.Errors;
using Authorization.Application.Common.Validation;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.ValueObjects.PasswordUser.Validation.ValidatedPlainPassword;
using FluentValidation;
using System.Linq.Expressions;

namespace Authorization.Application.Features.Registration.StartRegistration
{
    /// <summary>
    /// Об’єднує правила валідації вхідних даних початку реєстрації.
    ///
    /// (Groups validation rules for registration-start input.)
    /// </summary>
    public static class StartRegistrationValidationExtensions
    {
        /// <summary>
        /// Додає перевірки пароля на основі спільних доменних обмежень.
        ///
        /// (Adds password checks based on shared domain constraints.)
        /// </summary>
        /// <remarks>
        /// Незалежні порушення збираються разом, коли режим каскаду дозволяє продовження перевірок.
        ///
        /// (Independent failures are collected together when cascade settings allow validation to continue.)
        /// </remarks>
        public static IRuleBuilderOptions<T, string> PasswordRules<T>(this IRuleBuilder<T, string> ruleBuilder)
        {
            return ruleBuilder
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.PlainPassword.EmptyPlainPassword)

                .MinimumLength(PlainPasswordConstraints.MIN_LENGTH_PLAIN_PASSWORD)
                    .WithDomainErrorCode(DomainErrorCodes.PlainPassword.TooShortPlainPassword)

                .MaximumLength(PlainPasswordConstraints.MAX_LENGTH_PLAIN_PASSWORD)
                    .WithDomainErrorCode(DomainErrorCodes.PlainPassword.TooLongPlainPassword)

                .Must(PlainPasswordConstraints.HasUppercase)
                    .WithDomainErrorCode(DomainErrorCodes.PlainPassword.MissingUppercaseLetterPlainPassword)

                .Must(PlainPasswordConstraints.HasLowercase)
                    .WithDomainErrorCode(DomainErrorCodes.PlainPassword.MissingLowercaseLetterPlainPassword)

                .Must(PlainPasswordConstraints.HasDigit)
                    .WithDomainErrorCode(DomainErrorCodes.PlainPassword.MissingNumberPlainPassword);
        }

        /// <summary>
        /// Перевіряє, що підтвердження заповнене та збігається з паролем запиту.
        ///
        /// (Checks that password confirmation is provided and matches the request password.)
        /// </summary>
        /// <param name="ruleBuilder">
        /// Правило для поля підтвердження пароля.
        ///
        /// (The rule for the password-confirmation property.)
        /// </param>
        /// <param name="passwordPropertySelector">
        /// Вираз, який вибирає поле пароля з того самого запиту.
        ///
        /// (An expression selecting the password property from the same request.)
        /// </param>
        public static IRuleBuilderOptions<T, string> ConfirmPasswordRules<T>(
            this IRuleBuilder<T, string> ruleBuilder,
            Expression<Func<T, string>> passwordPropertySelector)
        {
            return ruleBuilder
                .NotEmpty()
                    .WithApplicationErrorCode(ApplicationErrorCodes.StartRegistration.ConfirmPasswordRequired)

                .Equal(passwordPropertySelector)
                    .WithApplicationErrorCode(ApplicationErrorCodes.StartRegistration.PasswordsDoNotMatch);
        }

        /// <summary>
        /// Перевіряє прийняття умов реєстрації.
        ///
        /// (Checks acceptance of the registration terms.)
        /// </summary>
        public static IRuleBuilderOptions<T, bool> AcceptTermsRules<T>(this IRuleBuilder<T, bool> ruleBuilder)
        {
            return ruleBuilder
                .Equal(true)
                    .WithApplicationErrorCode(ApplicationErrorCodes.StartRegistration.TermsMustBeAccepted);
        }
    }
}
