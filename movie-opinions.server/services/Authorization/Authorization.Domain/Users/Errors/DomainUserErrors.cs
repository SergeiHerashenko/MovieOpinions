using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;
using Authorization.Domain.Users.Enums;

namespace Authorization.Domain.Users.Errors
{
    /// <summary>
    /// Фабрики очікуваних помилок стану користувача, доступу, незміненого значення та
    /// запитів до обмежень і їхніх сесій.
    ///
    /// (Factories for expected errors concerning user state, access, unchanged
    /// values, and restriction or session requests.)
    /// </summary>
    public static class DomainUserErrors
    {
        /// <summary>
        /// Створює очікувану помилку для випадку заборони доступу видаленому користувачу.
        ///
        /// (Creates an expected error for access denied to a deleted user.)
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
        public static Error UserDeleted<TType>()
           => new(
               DomainErrorCodes.AccessUser.UserDeleted,
               $"Access is denied because the user is deleted. Owner: '{typeof(TType).Name}'.",
               ErrorType.Forbidden
           );

        /// <summary>
        /// Створює очікувану помилку для випадку заборони доступу через чинний Ban.
        ///
        /// (Creates an expected error for access denied because of an unexpired Ban.)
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
        public static Error UserBlocked<TType>()
            => new(
                DomainErrorCodes.AccessUser.UserBlocked,
                $"Access is denied because the user is blocked. Owner: '{typeof(TType).Name}'.",
                ErrorType.Forbidden
            );

        /// <summary>
        /// Створює очікувану помилку для випадку відсутності зміни порівняно з поточним
        /// значенням.
        ///
        /// (Creates an expected error for a value unchanged from the current value.)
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
        public static Error NoUpdateNeeded<TType>()
            => new(
                DomainErrorCodes.PendingAction.NoUpdateNeeded,
                $"No update is needed for the requested pending action. Owner: '{typeof(TType).Name}'.",
                ErrorType.Conflict
            );

        /// <summary>
        /// Створює очікувану помилку для випадку порожньої колекції обмежень у запиті.
        ///
        /// (Creates an expected error for an empty requested restriction collection.)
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
        public static Error EmptyRestrictionList<TType>()
            => new(
                DomainErrorCodes.RestrictionUser.EmptyRestrictionList,
                $"Restriction list is empty or missing. Owner: '{typeof(TType).Name}'.",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку відсутності сесії обмежень указаного
        /// типу.
        ///
        /// (Creates an expected error for a missing restriction session of the specified
        /// type.)
        /// </summary>
        /// <typeparam name="TType">
        /// Доменний тип, для якого формується результат або діагностика.
        ///
        /// (The domain type for which the result or diagnostics is created.)
        /// </typeparam>
        /// <param name="restrictionType">
        /// Тип обмеження або сесії обмежень.
        ///
        /// (The restriction or restriction session type.)
        /// </param>
        /// <returns>
        /// Помилка категорії NotFound зі стабільним доменним кодом.
        ///
        /// (An error in the NotFound category with a stable domain code.)
        /// </returns>
        public static Error NotFoundRestrictionSession<TType>(RestrictionType restrictionType)
            => new(
                DomainErrorCodes.RestrictionSession.NotFoundSession,
                $"Restriction session was not found for restriction type '{restrictionType}'. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.NotFound
            );
    }
}
