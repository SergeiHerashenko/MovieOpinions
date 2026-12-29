using Authorization.Application.Common.Errors;
using Authorization.Application.Common.Validation;
using FluentValidation;
using System.Linq.Expressions;

namespace Authorization.Application.Features.Registration.StartRegistration
{
    /// <summary>
    /// Містить специфічні правила прикладної валідації підтвердження пароля
    /// та згоди з умовами реєстрації.
    ///
    /// (Contains workflow-specific application validation rules for password confirmation
    /// and acceptance of registration terms.)
    /// </summary>
    public static class StartRegistrationValidationExtensions
    {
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
