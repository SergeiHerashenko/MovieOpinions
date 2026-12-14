using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;
using Authorization.Domain.UsersPendingRegistration.Enums;

namespace Authorization.Domain.UsersPendingRegistration.Errors
{
    /// <summary>
    /// Створює очікувані доменні помилки перевірки токена, строку чинності та
    /// допустимості переходів статусу незавершеної реєстрації.
    ///
    /// (Creates expected domain errors for pending registration token checks,
    /// lifetime checks, and allowed status transitions.)
    /// </summary>
    /// <remarks>
    /// Повідомлення містять внутрішню діагностику з назвою доменного типу та, за
    /// потреби, статусами переходу.
    ///
    /// (Messages contain internal diagnostics with the domain type name and, when
    /// applicable, transition statuses.)
    /// </remarks>
    public static class PendingRegistrationErrors
    {
        /// <summary>
        /// Створює очікувану помилку для випадку невідповідності токена поточної
        /// реєстрації.
        ///
        /// (Creates an expected error for a current registration flow token mismatch.)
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
        public static Error InvalidFlowToken<TType>()
            => new(
                DomainErrorCodes.PendingRegistration.InvalidFlowToken,
                $"Pending registration operation failed for type '{typeof(TType).Name}': " +
                "the provided flow token does not match the current flow.",
                ErrorType.Forbidden
            );

        /// <summary>
        /// Створює очікувану помилку для випадку завершення строку дії реєстрації.
        ///
        /// (Creates an expected error for an expired pending registration.)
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
        public static Error ExpiredRegistration<TType>()
            => new(
                DomainErrorCodes.PendingRegistration.ExpiredRegistration,
                $"Pending registration processing failed for type '{typeof(TType).Name}': " +
                "the registration flow has expired.",
                ErrorType.Forbidden
            );

        /// <summary>
        /// Створює очікувану помилку для випадку спроби прострочити реєстрацію до
        /// завершення її строку.
        ///
        /// (Creates an expected error for an attempt to expire a registration before its
        /// lifetime has elapsed.)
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
        public static Error RegistrationNotExpired<TType>()
            => new(
                DomainErrorCodes.PendingRegistration.RegistrationNotExpired,
                $"Pending registration expiration failed for type '{typeof(TType).Name}': " +
                "the registration flow has not expired yet.",
                ErrorType.Forbidden
            );

        /// <summary>
        /// Створює очікувану помилку для випадку недозволеного переходу між статусами.
        ///
        /// (Creates an expected error for a disallowed status transition.)
        /// </summary>
        /// <typeparam name="TType">
        /// Доменний тип, для якого формується результат або діагностика.
        ///
        /// (The domain type for which the result or diagnostics is created.)
        /// </typeparam>
        /// <param name="currentStatus">
        /// Поточний статус, який не дозволяє запитаний перехід.
        ///
        /// (The current status that does not allow the requested transition.)
        /// </param>
        /// <param name="targetStatus">
        /// Цільовий статус переходу.
        ///
        /// (The target transition status.)
        /// </param>
        /// <returns>
        /// Помилка категорії Conflict зі стабільним доменним кодом.
        ///
        /// (An error in the Conflict category with a stable domain code.)
        /// </returns>
        public static Error InvalidStatusTransition<TType>(
            PendingRegistrationStatus currentStatus,
            PendingRegistrationStatus targetStatus)
            => new(
                DomainErrorCodes.PendingRegistration.InvalidStatusTransition,
                $"Pending registration status transition failed for type '{typeof(TType).Name}': " +
                $"transition from '{currentStatus}' to '{targetStatus}' is not allowed.",
                ErrorType.Conflict
            );
    }
}
