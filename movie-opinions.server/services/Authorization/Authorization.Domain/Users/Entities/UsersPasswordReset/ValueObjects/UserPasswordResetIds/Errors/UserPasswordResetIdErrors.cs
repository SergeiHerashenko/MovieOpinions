using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.UserPasswordResetIds.Errors
{
    /// <summary>
    /// Створює очікувані помилки перевірки ідентифікатора скидання пароля.
    ///
    /// (Creates expected errors for validating a password reset identifier.)
    /// </summary>
    public static class UserPasswordResetIdErrors
    {
        /// <summary>
        /// Створює очікувану помилку для порожнього ідентифікатора скидання пароля.
        ///
        /// (Creates an expected error for an empty password reset identifier.)
        /// </summary>
        /// <typeparam name="TType">
        /// Доменний тип, для якого формується результат або діагностика.
        ///
        /// (The domain type for which the result or diagnostics is created.)
        /// </typeparam>
        /// <returns>
        /// Помилка категорії Validation зі стабільним доменним кодом.
        ///
        /// (An error in the Validation category with a stable domain code.)
        /// </returns>
        public static Error Empty<TType>()
            => new(
                DomainErrorCodes.UserPasswordResetId.Empty,
                $"Password reset identifier validation failed for type '{typeof(TType).Name}': " +
                "the value is empty.",
                ErrorType.Validation
            );
    }
}
