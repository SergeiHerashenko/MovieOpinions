using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Domain.Users.Entities.UsersPendingAction.Errors
{
    /// <summary>
    /// Містить очікувані доменні помилки, пов’язані
    /// з підтвердженням і життєвим циклом відкладених дій.
    ///
    /// (Contains expected domain errors related to confirmation
    /// and the lifecycle of pending actions.)
    /// </summary>
    public static class PendingActionErrors
    {
        /// <summary>
        /// Створює очікувану помилку для випадку завершення строку дії відкладеної дії.
        ///
        /// (Creates an expected error for an expired pending action.)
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
        public static Error ExpiredAction<TType>()
            => new(
                DomainErrorCodes.PendingAction.ExpiredAction,
                $"Pending action processing failed for type '{typeof(TType).Name}': " +
                "the action has expired.",
                ErrorType.Conflict
            );

        /// <summary>
        /// Створює очікувану помилку для випадку наявності чинної відкладеної дії.
        ///
        /// (Creates an expected error for an existing unexpired pending action.)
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
        public static Error ActionAlreadyExists<TType>()
            => new(
                DomainErrorCodes.PendingAction.ActionAlreadyExists,
                $"A pending action already exists. Owner: '{typeof(TType).Name}'.",
                ErrorType.Conflict
            );

        /// <summary>
        /// Створює очікувану помилку для випадку відсутності поточної відкладеної дії.
        ///
        /// (Creates an expected error for a missing current pending action.)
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
        public static Error EmptyAction<TType>()
            => new(
                DomainErrorCodes.PendingAction.EmptyAction,
                $"Pending action is empty or missing. Owner: '{typeof(TType).Name}'.",
                ErrorType.NotFound
            );

        /// <summary>
        /// Створює очікувану помилку для випадку невідповідності ідентифікатора поточної
        /// дії.
        ///
        /// (Creates an expected error for a current pending action identifier mismatch.)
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
        public static Error NotFoundAction<TType>()
            => new(
                DomainErrorCodes.PendingAction.NotFoundAction,
                $"Pending action was not found. Owner: '{typeof(TType).Name}'.",
                ErrorType.NotFound
            );

        /// <summary>
        /// Створює очікувану помилку для випадку невідповідності типу поточної
        /// відкладеної дії.
        ///
        /// (Creates an expected error for a current pending action type mismatch.)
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
        public static Error InvalidActionType<TType>()
            => new(
                DomainErrorCodes.PendingAction.InvalidActionType,
                $"The current pending action type does not match the requested operation. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Conflict
            );
    }
}
