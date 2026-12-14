using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Domain.Common.ValueObjects.PhoneUser.Errors
{
    /// <summary>
    /// Містить фабрики очікуваних доменних помилок валідації
    /// національної частини телефонного номера.
    ///
    /// (Provides factories for expected domain validation errors
    /// related to the national part of a telephone number.)
    /// </summary>
    public static class NationalNumberErrors
    {
        /// <summary>
        /// Створює очікувану помилку для випадку відсутньої національної частини
        /// телефону.
        ///
        /// (Creates an expected error for a missing national phone number.)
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
        public static Error EmptyNationalNumber<TType>()
            => new(
                DomainErrorCodes.NationalNumber.EmptyNationalNumber,
                $"National phone number is empty or missing. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку недозволених символів національної
        /// частини телефону.
        ///
        /// (Creates an expected error for unsupported characters in a national phone
        /// number.)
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
        public static Error InvalidFormatNationalNumber<TType>()
            => new(
                DomainErrorCodes.NationalNumber.InvalidFormatNationalNumber,
                $"National phone number contains unsupported characters. " +
                $"Only ASCII digits, whitespace characters, hyphens, and parentheses are allowed. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку надмірної кількості цифр національної
        /// частини.
        ///
        /// (Creates an expected error for too many national-number digits.)
        /// </summary>
        /// <typeparam name="TType">
        /// Доменний тип, для якого формується результат або діагностика.
        ///
        /// (The domain type for which the result or diagnostics is created.)
        /// </typeparam>
        /// <param name="actualDigitCount">
        /// Фактична довжина значення, для якого створюється помилка.
        ///
        /// (The actual length of the value described by the error.)
        /// </param>
        /// <param name="maximumDigitCount">
        /// Максимально дозволена довжина.
        ///
        /// (The maximum allowed length.)
        /// </param>
        /// <returns>
        /// Помилка категорії Validation зі стабільним доменним кодом.
        ///
        /// (An error in the Validation category with a stable domain code.)
        /// </returns>
        public static Error TooLongNationalNumber<TType>(int actualDigitCount, int maximumDigitCount)
            => new(
                DomainErrorCodes.NationalNumber.TooLongNationalNumber,
                $"National phone number contains too many digits. " +
                $"Actual digit count: {actualDigitCount}. " +
                $"Maximum allowed: {maximumDigitCount}. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку недостатньої кількості цифр національної
        /// частини.
        ///
        /// (Creates an expected error for too few national-number digits.)
        /// </summary>
        /// <typeparam name="TType">
        /// Доменний тип, для якого формується результат або діагностика.
        ///
        /// (The domain type for which the result or diagnostics is created.)
        /// </typeparam>
        /// <param name="actualDigitCount">
        /// Фактична довжина значення, для якого створюється помилка.
        ///
        /// (The actual length of the value described by the error.)
        /// </param>
        /// <param name="minimumDigitCount">
        /// Мінімально дозволена довжина.
        ///
        /// (The minimum allowed length.)
        /// </param>
        /// <returns>
        /// Помилка категорії Validation зі стабільним доменним кодом.
        ///
        /// (An error in the Validation category with a stable domain code.)
        /// </returns>
        public static Error TooShortNationalNumber<TType>(int actualDigitCount, int minimumDigitCount)
            => new(
                DomainErrorCodes.NationalNumber.TooShortNationalNumber,
                $"National phone number contains too few digits. " +
                $"Actual digit count: {actualDigitCount}. " +
                $"Minimum required: {minimumDigitCount}. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Validation
            );
    }
}
