using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Domain.Common.ValueObjects.EmailUser.Errors
{
    /// <summary>
    /// Містить фабричні методи доменних помилок, пов’язаних
    /// із локальною частиною електронної адреси.
    ///
    /// (Provides domain-error factories related
    /// to the local part of an email address.)
    /// </summary>
    public static class EmailLocalErrors
    {
        /// <summary>
        /// Створює очікувану помилку для випадку відсутньої локальної частини email.
        ///
        /// (Creates an expected error for a missing email local part.)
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
        public static Error EmptyEmailLocal<TType>()
            => new(
                DomainErrorCodes.EmailLocal.EmptyEmailLocal,
                $"Email local part is empty or missing. Owner: '{typeof(TType).Name}'.",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку неправильного формату локальної частини
        /// email.
        ///
        /// (Creates an expected error for an invalid email local-part format.)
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
        public static Error InvalidFormatEmailLocal<TType>()
            => new(
                DomainErrorCodes.EmailLocal.InvalidFormatEmailLocal,
                $"Email local part has an invalid format. Owner: '{typeof(TType).Name}'.",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку перевищення максимальної довжини
        /// локальної частини email.
        ///
        /// (Creates an expected error for an email local part exceeding its maximum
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
        public static Error TooLongEmailLocal<TType>(int actualLength, int maximumLength)
            => new(
                DomainErrorCodes.EmailLocal.TooLongEmailLocal,
                $"Email local part length '{actualLength}' exceeds the maximum " +
                $"allowed length of '{maximumLength}'. Owner: '{typeof(TType).Name}'.",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку недостатньої довжини локальної частини
        /// email.
        ///
        /// (Creates an expected error for an email local part below its minimum length.)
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
        public static Error TooShortEmailLocal<TType>(int actualLength, int minimumLength)
            => new(
                DomainErrorCodes.EmailLocal.TooShortEmailLocal,
                $"Email local part length '{actualLength}' is shorter than the minimum " +
                $"allowed length of '{minimumLength}'. Owner: '{typeof(TType).Name}'.",
                ErrorType.Validation
            );
    }
}
