using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.IpAddresses.Errors
{
    /// <summary>
    /// Містить фабрики очікуваних помилок валідації IP-адреси.
    ///
    /// (Provides factories for expected IP-address validation errors.)
    /// </summary>
    public static class IpAddressErrors
    {
        /// <summary>
        /// Створює очікувану помилку для випадку відсутнього значення IPv4-адреси.
        ///
        /// (Creates an expected error for a missing IPv4 address.)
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
                DomainErrorCodes.IpAddress.Empty,
                $"Ip address is empty or missing. Owner: {typeof(TType).Name}!",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку неправильного формату IPv4-адреси.
        ///
        /// (Creates an expected error for an invalid IPv4 address format.)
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
        public static Error InvalidFormat<TType>()
            => new(
                DomainErrorCodes.IpAddress.InvalidFormat,
                $"Incorrect IP address format. Owner: {typeof(TType).Name}!",
                ErrorType.Validation
            );
    }
}
