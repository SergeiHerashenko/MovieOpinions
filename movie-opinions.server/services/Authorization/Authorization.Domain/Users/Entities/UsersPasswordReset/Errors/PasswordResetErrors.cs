using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Domain.Users.Entities.UsersPasswordReset.Errors
{
    /// <summary>
    /// Створює очікувані помилки виконання операцій потоку скидання пароля.
    ///
    /// (Creates expected errors for password reset flow operations.)
    /// </summary>
    public static class PasswordResetErrors
    {
        /// <summary>
        /// Створює очікувану помилку для випадку завершення строку дії запиту скидання
        /// пароля.
        ///
        /// (Creates an expected error for an expired password reset request.)
        /// </summary>
        /// <typeparam name="TType">
        /// Доменний тип, для якого формується результат або діагностика.
        ///
        /// (The domain type for which the result or diagnostics is created.)
        /// </typeparam>
        /// <returns>
        /// Помилка категорії Forbidden зі стабільним доменним кодом.
        ///
        /// (An error in the Forbidden category with a stable domain code.)
        /// </returns>
        public static Error ExpiredReset<TType>()
            => new(
                DomainErrorCodes.PasswordReset.ExpiredReset,
                $"Password reset operation failed for type '{typeof(TType).Name}': " +
                "the reset flow has expired.",
                ErrorType.Forbidden
            );

        /// <summary>
        /// Створює очікувану помилку для випадку наявності чинного запиту скидання
        /// пароля.
        ///
        /// (Creates an expected error for an existing unexpired password reset request.)
        /// </summary>
        /// <typeparam name="TType">
        /// Доменний тип, для якого формується результат або діагностика.
        ///
        /// (The domain type for which the result or diagnostics is created.)
        /// </typeparam>
        /// <returns>
        /// Помилка категорії Forbidden зі стабільним доменним кодом.
        ///
        /// (An error in the Forbidden category with a stable domain code.)
        /// </returns>
        public static Error AlreadyExistsReset<TType>()
            => new(
                DomainErrorCodes.PasswordReset.ResetAlreadyExists,
                $"An active password reset request already exists. Owner: '{typeof(TType).Name}'.",
                ErrorType.Forbidden
            );

        /// <summary>
        /// Створює очікувану помилку для випадку відсутності поточного запиту скидання
        /// пароля.
        ///
        /// (Creates an expected error for a missing current password reset request.)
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
        public static Error EmptyReset<TType>()
            => new(
                DomainErrorCodes.PasswordReset.EmptyReset,
                $"The user has no current password reset request. Owner: '{typeof(TType).Name}'.",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку невідповідності ідентифікатора поточного
        /// скидання пароля.
        ///
        /// (Creates an expected error for a current password reset identifier mismatch.)
        /// </summary>
        /// <typeparam name="TType">
        /// Доменний тип, для якого формується результат або діагностика.
        ///
        /// (The domain type for which the result or diagnostics is created.)
        /// </typeparam>
        /// <returns>
        /// Помилка категорії NotFound зі стабільним доменним кодом.
        ///
        /// (An error in the NotFound category with a stable domain code.)
        /// </returns>
        public static Error NotFoundReset<TType>()
            => new(
                DomainErrorCodes.PasswordReset.NotFoundReset,
                $"The requested password reset does not match the user's current request. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.NotFound
            );
    }
}
