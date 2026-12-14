using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;
using Authorization.Domain.Users.Entities.UsersRefreshToken.Enums;

namespace Authorization.Domain.Users.Entities.UsersRefreshToken.Errors
{
    /// <summary>
    /// Містить фабрики очікуваних помилок переходів
    /// між станами refresh-токена.
    ///
    /// (Provides factories for expected refresh-token
    /// lifecycle transition errors.)
    /// </summary>
    public static class TokenStatusErrors
    {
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
        public static Error InvalidStatusTransition<TType>(TokenStatus currentStatus, TokenStatus targetStatus)
            => new(
                DomainErrorCodes.TokenStatus.InvalidStatusTransition,
                $"Refresh token status transition failed for type '{typeof(TType).Name}': " +
                $"transition from '{currentStatus}' to '{targetStatus}' is not allowed",
                ErrorType.Conflict
            );
    }
}
