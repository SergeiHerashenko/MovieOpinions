using Authorization.Application.Common.Errors;
using Authorization.Application.Common.Validation;
using FluentValidation;
using System.Linq.Expressions;

namespace Authorization.Application.Features.Authentication.PasswordReset.CompletePasswordReset
{
    /// <summary>
    /// Містить специфічні правила прикладної валідації підтвердження нового пароля
    /// під час завершення його відновлення.
    ///
    /// (Contains workflow-specific application validation rules for new password
    /// confirmation during password reset completion.)
    /// </summary>
    public static class CompletePasswordResetValidationExtensions
    {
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
        /// (The password confirmation rule with typed application error codes.)
        /// </returns>
        public static IRuleBuilderOptions<T, string> ConfirmResetPasswordRules<T>(
           this IRuleBuilder<T, string> ruleBuilder,
           Expression<Func<T, string>> passwordPropertySelector)
        {
            return ruleBuilder
                .NotEmpty()
                    .WithApplicationErrorCode(ApplicationErrorCodes.CompletePasswordReset.ConfirmPasswordRequired)

                .Equal(passwordPropertySelector)
                    .WithApplicationErrorCode(ApplicationErrorCodes.CompletePasswordReset.PasswordsDoNotMatch);
        }
    }
}
