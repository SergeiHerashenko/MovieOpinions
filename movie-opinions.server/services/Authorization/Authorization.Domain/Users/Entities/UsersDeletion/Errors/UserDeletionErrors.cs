using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Domain.Users.Entities.UsersDeletion.Errors
{
    /// <summary>
    /// Містить очікувані помилки операцій, пов’язаних із видаленням користувача.
    ///
    /// (Contains expected failures related to user deletion operations.)
    /// </summary>
    public static class UserDeletionErrors
    {
        /// <summary>
        /// Створює очікувану помилку для випадку повторного відновлення вже відновленого
        /// видалення.
        ///
        /// (Creates an expected error for restoring an already restored deletion record.)
        /// </summary>
        /// <typeparam name="TType">
        /// Доменний тип, для якого формується результат або діагностика.
        ///
        /// (The domain type for which the result or diagnostics is created.)
        /// </typeparam>
        /// <returns>
        /// Помилка категорії Conflict зі стабільним доменним кодом.
        ///
        /// (An error in the Conflict category with a stable domain code.)
        /// </returns>
        public static Error AlreadyRestored<TType>()
            => new(
                DomainErrorCodes.UserDeletion.UserAlreadyRestored,
                $"User account has already been restored. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Conflict
            );

        /// <summary>
        /// Створює очікувану помилку для випадку недоступного відновлення після
        /// завершення його періоду.
        ///
        /// (Creates an expected error for restoration unavailable after its allowed
        /// period.)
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
        public static Error RestorationPeriodExpired<TType>()
            => new(
                DomainErrorCodes.UserDeletion.RestorationPeriodExpired,
                $"The account restoration period has expired. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Forbidden
            );

        /// <summary>
        /// Створює очікувану помилку для випадку остаточного видалення до завершення
        /// періоду відновлення.
        ///
        /// (Creates an expected error for finalizing deletion before the restoration
        /// period has elapsed.)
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
        public static Error CannotPermanentlyDeleted<TType>()
            => new(
                DomainErrorCodes.UserDeletion.CannotPermanentlyDeleted,
                $"User account cannot be permanently deleted because the restoration period " +
                $"has not yet expired. Owner: '{typeof(TType).Name}'.",
                ErrorType.Forbidden
            );

        /// <summary>
        /// Створює очікувану помилку для випадку повторного остаточного видалення.
        ///
        /// (Creates an expected error for finalizing an already permanent deletion.)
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
        public static Error AlreadyPermanentlyDeleted<TType>()
            => new(
                DomainErrorCodes.UserDeletion.AlreadyPermanentlyDeleted,
                $"User account has already been permanently deleted. " +
                 $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Forbidden
            );

        /// <summary>
        /// Створює очікувану помилку для випадку відсутності поточного видалення
        /// користувача.
        ///
        /// (Creates an expected error for the absence of a current user deletion.)
        /// </summary>
        /// <typeparam name="TType">
        /// Доменний тип, для якого формується результат або діагностика.
        ///
        /// (The domain type for which the result or diagnostics is created.)
        /// </typeparam>
        /// <returns>
        /// Помилка категорії Conflict зі стабільним доменним кодом.
        ///
        /// (An error in the Conflict category with a stable domain code.)
        /// </returns>
        public static Error UserNotDeleted<TType>()
            => new(
                DomainErrorCodes.UserDeletion.UserNotDeleted,
                $"User is not in the deleted state. Owner: '{typeof(TType).Name}'.",
                ErrorType.Conflict
            );

        /// <summary>
        /// Створює очікувану помилку для випадку повторного видалення вже видаленого
        /// користувача.
        ///
        /// (Creates an expected error for deleting an already deleted user.)
        /// </summary>
        /// <typeparam name="TType">
        /// Доменний тип, для якого формується результат або діагностика.
        ///
        /// (The domain type for which the result or diagnostics is created.)
        /// </typeparam>
        /// <returns>
        /// Помилка категорії Conflict зі стабільним доменним кодом.
        ///
        /// (An error in the Conflict category with a stable domain code.)
        /// </returns>
        public static Error UserAlreadyDeleted<TType>()
            => new(
                DomainErrorCodes.UserDeletion.UserAlreadyDeleted,
                $"User account is already deleted. Owner: '{typeof(TType).Name}'.",
                ErrorType.Conflict
            );
    }
}
