using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.DevicesInfo.Errors
{
    /// <summary>
    /// Містить очікувані помилки валідації інформації про пристрій.
    ///
    /// (Contains expected device-information validation errors.)
    /// </summary>
    public static class DeviceInfoErrors
    {
        /// <summary>
        /// Створює очікувану помилку для випадку відсутньої назви операційної системи.
        ///
        /// (Creates an expected error for a missing operating system name.)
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
        public static Error EmptyOperatingSystem<TType>()
            => new(
                DomainErrorCodes.DeviceInfo.EmptyOperatingSystem,
                $"Device information validation failed for type " +
                $"'{typeof(TType).Name}': operating system is required.",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку відсутньої назви браузера.
        ///
        /// (Creates an expected error for a missing browser name.)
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
        public static Error EmptyBrowser<TType>()
            => new(
                DomainErrorCodes.DeviceInfo.EmptyBrowser,
                $"Device information validation failed for type " +
                $"'{typeof(TType).Name}': browser is required.",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку відсутньої моделі пристрою.
        ///
        /// (Creates an expected error for a missing device model.)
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
        public static Error EmptyDeviceModel<TType>()
            => new(
                DomainErrorCodes.DeviceInfo.EmptyDeviceModel,
                $"Device information validation failed for type " +
                $"'{typeof(TType).Name}': device model is required.",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку невизначеного типу пристрою.
        ///
        /// (Creates an expected error for an undefined device type.)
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
        public static Error InvalidDeviceType<TType>()
            => new(
                DomainErrorCodes.DeviceInfo.InvalidDeviceType,
                $"Device information validation failed for type " +
                $"'{typeof(TType).Name}': device type is invalid or unsupported.",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку перевищення максимальної довжини назви
        /// операційної системи.
        ///
        /// (Creates an expected error for an operating system name exceeding its maximum
        /// length.)
        /// </summary>
        /// <typeparam name="TType">
        /// Доменний тип, для якого формується результат або діагностика.
        ///
        /// (The domain type for which the result or diagnostics is created.)
        /// </typeparam>
        /// <param name="actualLength">
        /// Фактична довжина значення, для якого створюється помилка.
        ///
        /// (The actual length of the value described by the error.)
        /// </param>
        /// <param name="maximumLength">
        /// Максимально дозволена довжина.
        ///
        /// (The maximum allowed length.)
        /// </param>
        /// <returns>
        /// Помилка категорії Validation зі стабільним доменним кодом.
        ///
        /// (An error in the Validation category with a stable domain code.)
        /// </returns>
        public static Error TooLongOperatingSystem<TType>(int actualLength, int maximumLength)
            => new(
                DomainErrorCodes.DeviceInfo.TooLongOperatingSystem,
                $"Device information validation failed for type " +
                $"'{typeof(TType).Name}': operating system length is {actualLength}, " +
                $"but the maximum allowed is {maximumLength}.",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку перевищення максимальної довжини назви
        /// браузера.
        ///
        /// (Creates an expected error for a browser name exceeding its maximum length.)
        /// </summary>
        /// <typeparam name="TType">
        /// Доменний тип, для якого формується результат або діагностика.
        ///
        /// (The domain type for which the result or diagnostics is created.)
        /// </typeparam>
        /// <param name="actualLength">
        /// Фактична довжина значення, для якого створюється помилка.
        ///
        /// (The actual length of the value described by the error.)
        /// </param>
        /// <param name="maximumLength">
        /// Максимально дозволена довжина.
        ///
        /// (The maximum allowed length.)
        /// </param>
        /// <returns>
        /// Помилка категорії Validation зі стабільним доменним кодом.
        ///
        /// (An error in the Validation category with a stable domain code.)
        /// </returns>
        public static Error TooLongBrowser<TType>(int actualLength, int maximumLength)
            => new(
                DomainErrorCodes.DeviceInfo.TooLongBrowser,
                $"Device information validation failed for type " +
                $"'{typeof(TType).Name}': browser length is {actualLength}, " +
                $"but the maximum allowed is {maximumLength}.",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку перевищення максимальної довжини моделі
        /// пристрою.
        ///
        /// (Creates an expected error for a device model exceeding its maximum length.)
        /// </summary>
        /// <typeparam name="TType">
        /// Доменний тип, для якого формується результат або діагностика.
        ///
        /// (The domain type for which the result or diagnostics is created.)
        /// </typeparam>
        /// <param name="actualLength">
        /// Фактична довжина значення, для якого створюється помилка.
        ///
        /// (The actual length of the value described by the error.)
        /// </param>
        /// <param name="maximumLength">
        /// Максимально дозволена довжина.
        ///
        /// (The maximum allowed length.)
        /// </param>
        /// <returns>
        /// Помилка категорії Validation зі стабільним доменним кодом.
        ///
        /// (An error in the Validation category with a stable domain code.)
        /// </returns>
        public static Error TooLongDeviceModel<TType>(int actualLength, int maximumLength)
            => new(
                DomainErrorCodes.DeviceInfo.TooLongDeviceModel,
                $"Device information validation failed for type " +
                $"'{typeof(TType).Name}': device model length is {actualLength}, " +
                $"but the maximum allowed is {maximumLength}.",
                ErrorType.Validation
            );
    }
}
