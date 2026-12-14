using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Domain.Common.ValueObjects.EmailUser.Errors
{
    /// <summary>
    /// Містить фабричні методи доменних помилок,
    /// пов’язаних із повною електронною адресою.
    ///
    /// (Provides domain-error factories related
    /// to a complete email address.)
    /// </summary>
    public static class EmailErrors
    {
        /// <summary>
        /// Створює очікувану помилку для випадку відсутньої повної email-адреси.
        ///
        /// (Creates an expected error for a missing complete email address.)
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
        public static Error EmptyEmail<TType>()
            => new(
                DomainErrorCodes.Email.EmptyEmail,
                $"Email address is empty or missing. Owner: '{typeof(TType).Name}'.",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку неправильної структури повної
        /// email-адреси.
        ///
        /// (Creates an expected error for an invalid complete email address structure.)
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
        public static Error InvalidFormatEmail<TType>()
            => new(
                DomainErrorCodes.Email.InvalidFormatEmail,
                $"Email address has an invalid structure. It must contain exactly one " +
                $"'@' separator, non-empty local and domain parts, and no whitespace. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку перевищення максимальної довжини повної
        /// email-адреси.
        ///
        /// (Creates an expected error for a complete email address exceeding its maximum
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
        public static Error TooLongEmail<TType>(int actualLength, int maximumLength)
            => new(
                DomainErrorCodes.Email.TooLongEmail,
                $"Email address length '{actualLength}' exceeds the maximum " +
                $"allowed length of '{maximumLength}'. Owner: '{typeof(TType).Name}'.",
                ErrorType.Validation
            );
    }
}
