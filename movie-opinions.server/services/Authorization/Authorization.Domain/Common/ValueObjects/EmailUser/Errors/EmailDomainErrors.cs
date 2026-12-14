using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Domain.Common.ValueObjects.EmailUser.Errors
{
    /// <summary>
    /// Містить очікувані доменні помилки, пов’язані
    /// з перевіркою доменної частини email-адреси.
    ///
    /// (Contains expected domain errors related
    /// to email domain-part validation.)
    /// </summary>
    public static class EmailDomainErrors
    {
        /// <summary>
        /// Створює очікувану помилку для випадку відсутньої доменної частини email.
        ///
        /// (Creates an expected error for a missing email domain.)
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
        public static Error EmptyEmailDomain<TType>()
            => new(
                DomainErrorCodes.EmailDomain.EmptyDomainPart,
                $"Email domain is empty or missing. Owner: '{typeof(TType).Name}'!",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку домену email, забороненого поточною
        /// політикою.
        ///
        /// (Creates an expected error for an email domain disallowed by the current
        /// policy.)
        /// </summary>
        /// <typeparam name="TType">
        /// Доменний тип, для якого формується результат або діагностика.
        ///
        /// (The domain type for which the result or diagnostics is created.)
        /// </typeparam>
        /// <returns>
        /// Помилка категорії BusinessRule зі стабільним доменним кодом.
        ///
        /// (An error in the BusinessRule category with a stable domain code.)
        /// </returns>
        public static Error NotAllowedEmailDomain<TType>()
            => new(
                DomainErrorCodes.EmailDomain.NotAllowedDomainPart,
                $"Email domain is not allowed. Owner: '{typeof(TType).Name}'!",
                ErrorType.BusinessRule
            );

        /// <summary>
        /// Створює очікувану помилку для випадку неправильного формату доменної частини
        /// email.
        ///
        /// (Creates an expected error for an invalid email domain format.)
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
        public static Error InvalidFormatEmailDomain<TType>()
            => new(
                DomainErrorCodes.EmailDomain.InvalidFormatEmailDomain,
                $"Email domain has an invalid format. Owner: '{typeof(TType).Name}'!",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку перевищення максимальної довжини домену
        /// email.
        ///
        /// (Creates an expected error for an email domain exceeding its maximum length.)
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
        public static Error TooLongEmailDomain<TType>(int actualLength, int maximumLength)
            => new(
                DomainErrorCodes.EmailDomain.TooLongEmailDomain,
                $"Email domain length '{actualLength}' exceeds the maximum allowed " +
                $"length of '{maximumLength}' characters. Owner: '{typeof(TType).Name}'!",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку недостатньої довжини домену email.
        ///
        /// (Creates an expected error for an email domain below its minimum length.)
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
        public static Error TooShortEmailDomain<TType>(int actualLength, int minimumLength)
            => new(
                DomainErrorCodes.EmailDomain.TooShortEmailDomain,
                $"Email domain length '{actualLength}' is below the minimum required " +
                $"length of '{minimumLength}' characters. Owner: '{typeof(TType).Name}'!",
                ErrorType.Validation
            );
    }
}
