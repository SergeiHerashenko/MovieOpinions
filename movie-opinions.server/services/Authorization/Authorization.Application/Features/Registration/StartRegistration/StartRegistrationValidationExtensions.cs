using Authorization.Application.Common.Errors;
using Authorization.Application.Common.Validation;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.ValueObjects.PasswordUser.Validation.ValidatedPlainPassword;
using FluentValidation;
using System.Linq.Expressions;

namespace Authorization.Application.Features.Registration.StartRegistration
{
    /// <summary>
    /// Надає спільні правила прикладної валідації нових облікових даних і згоди під час реєстрації.
    ///
    /// (Provides shared application validation rules for new credentials and consent during registration.)
    /// </summary>
    public static class StartRegistrationValidationExtensions
    {
        /// <summary>
        /// Налаштовує вимоги до нового пароля за спільними доменними обмеженнями.
        ///
        /// (Configures new-password requirements using shared domain constraints.)
        /// </summary>
        /// <typeparam name="T">
        /// Тип моделі запиту, що валідується.
        ///
        /// (The validated request model type.)
        /// </typeparam>
        /// <param name="ruleBuilder">
        /// Побудовник правил властивості.
        ///
        /// (The property rule builder.)
        /// </param>
        /// <returns>
        /// Правило валідації пароля з типізованими доменними кодами.
        ///
        /// (The password validation rule with typed domain codes.)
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

        /// <summary>
        /// Налаштовує перевірку обов’язкового підтвердження та відповідності новому паролю.
        ///
        /// (Configures validation of required confirmation and equality with the new password.)
        /// </summary>
        /// <typeparam name="T">
        /// Тип моделі запиту, що валідується.
        ///
        /// (The validated request model type.)
        /// </typeparam>
        /// <param name="ruleBuilder">
        /// Побудовник правил властивості.
        ///
        /// (The property rule builder.)
        /// </param>
        /// <param name="passwordPropertySelector">
        /// Вираз вибору властивості нового пароля.
        ///
        /// (The expression selecting the new-password property.)
        /// </param>
        /// <returns>
        /// Правило підтвердження пароля з типізованими прикладними кодами.
        ///
        /// (The password confirmation rule with typed application codes.)
        /// </returns>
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
        /// Налаштовує обов’язкову згоду з умовами реєстрації.
        ///
        /// (Configures required acceptance of registration terms.)
        /// </summary>
        /// <typeparam name="T">
        /// Тип моделі запиту, що валідується.
        ///
        /// (The validated request model type.)
        /// </typeparam>
        /// <param name="ruleBuilder">
        /// Побудовник правил властивості.
        ///
        /// (The property rule builder.)
        /// </param>
        /// <returns>
        /// Правило перевірки згоди.
        ///
        /// (The consent validation rule.)
        /// </returns>
        public static IRuleBuilderOptions<T, bool> AcceptTermsRules<T>(this IRuleBuilder<T, bool> ruleBuilder)
        {
            return ruleBuilder
                .Equal(true)
                    .WithApplicationErrorCode(ApplicationErrorCodes.StartRegistration.TermsMustBeAccepted);
        }
    }
}
