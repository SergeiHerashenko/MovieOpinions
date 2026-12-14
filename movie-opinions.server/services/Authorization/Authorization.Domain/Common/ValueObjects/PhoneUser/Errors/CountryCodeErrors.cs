using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Domain.Common.ValueObjects.PhoneUser.Errors
{
    /// <summary>
    /// Містить фабричні методи доменних помилок,
    /// пов’язаних із міжнародним телефонним кодом країни.
    ///
    /// (Provides domain-error factories related
    /// to an international phone country calling code.)
    /// </summary>
    public static class CountryCodeErrors
    {
        /// <summary>
        /// Створює очікувану помилку для випадку відсутнього міжнародного коду телефону.
        ///
        /// (Creates an expected error for a missing international calling code.)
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
        public static Error EmptyCountryCode<TType>()
            => new(
                DomainErrorCodes.CountryCode.EmptyCountryCode,
                $"Phone country calling code is empty or missing. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку неправильного формату міжнародного коду
        /// телефону.
        ///
        /// (Creates an expected error for an invalid international calling code format.)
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
        public static Error InvalidFormatCountryCode<TType>()
            => new(
                DomainErrorCodes.CountryCode.InvalidFormatCountryCode,
                $"Phone country calling code has an invalid format. It must begin with '+' " +
                $"and contain only ASCII digits, with the first digit from '1' to '9'. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку перевищення максимальної довжини
        /// міжнародного коду.
        ///
        /// (Creates an expected error for an international calling code exceeding its
        /// maximum length.)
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
        public static Error TooLongCountryCode<TType>(int actualLength, int maximumLength)
            => new(
                DomainErrorCodes.CountryCode.TooLongCountryCode,
                $"Phone country calling code length '{actualLength}' exceeds the maximum " +
                $"allowed length of '{maximumLength}'. Owner: '{typeof(TType).Name}'.",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку недостатньої довжини міжнародного коду.
        ///
        /// (Creates an expected error for an international calling code below its minimum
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
        /// <param name="minimumLength">
        /// Мінімально дозволена довжина.
        ///
        /// (The minimum allowed length.)
        /// </param>
        /// <returns>
        /// Помилка категорії Validation зі стабільним доменним кодом.
        ///
        /// (An error in the Validation category with a stable domain code.)
        /// </returns>
        public static Error TooShortCountryCode<TType>(int actualLength, int minimumLength)
            => new(
                DomainErrorCodes.CountryCode.TooShortCountryCode,
                $"Phone country calling code length '{actualLength}' is shorter than the minimum " +
                $"allowed length of '{minimumLength}'. Owner: '{typeof(TType).Name}'.",
                ErrorType.Validation
            );
    }
}
