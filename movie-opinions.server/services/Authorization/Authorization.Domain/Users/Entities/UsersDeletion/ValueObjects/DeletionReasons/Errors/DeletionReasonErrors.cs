using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Domain.Users.Entities.UsersDeletion.ValueObjects.DeletionReasons.Errors
{
    /// <summary>
    /// Надає очікувані доменні помилки валідації
    /// причини видалення користувача.
    ///
    /// (Provides expected domain errors for validating
    /// a user deletion reason.)
    /// </summary>
    public static class DeletionReasonErrors
    {
        /// <summary>
        /// Створює очікувану помилку для випадку перевищення максимальної довжини причини
        /// видалення.
        ///
        /// (Creates an expected error for a deletion reason exceeding its maximum
        /// length.)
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
        public static Error TooLongReason<TType>()
            => new(
                DomainErrorCodes.DeletionReason.TooLongReason,
                $"Deletion reason exceeds the maximum allowed length. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Validation
            );
    }
}
