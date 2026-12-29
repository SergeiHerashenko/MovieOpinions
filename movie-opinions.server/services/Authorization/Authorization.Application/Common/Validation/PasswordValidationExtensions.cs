using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.ValueObjects.PasswordUser.Validation.ValidatedPlainPassword;
using FluentValidation;

namespace Authorization.Application.Common.Validation
{
    /// <summary>
    /// Містить спільні правила прикладної валідації пароля відповідно до доменних обмежень.
    ///
    /// (Contains shared application password validation rules based on domain constraints.)
    /// </summary>
    public static class PasswordValidationExtensions
    {
        /// <summary>
        /// Налаштовує перевірку наявності, довжини та складності пароля
        /// з відповідними доменними кодами помилок.
        ///
        /// (Configures password presence, length, and complexity validation
        /// with the corresponding domain error codes.)
        /// </summary>
        /// <typeparam name="T">
        /// Тип моделі запиту, що валідується.
        ///
        /// (The validated request model type.)
        /// </typeparam>
        /// <param name="ruleBuilder">
        /// Побудовник правил властивості пароля.
        ///
        /// (The password property rule builder.)
        /// </param>
        /// <returns>
        /// Налаштовані правила валідації пароля.
        ///
        /// (The configured password validation rules.)
        /// </returns>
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
    }
}
