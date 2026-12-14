using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Domain.Common.ValueObjects.PasswordUser.Errors
{
    /// <summary>
    /// Надає очікувані доменні помилки,
    /// пов’язані з перевіркою пароля у відкритому вигляді.
    ///
    /// Повідомлення не повинні містити саме значення пароля.
    ///
    /// (Provides expected domain errors associated
    /// with plaintext-password validation.
    ///
    /// Messages must never contain the password value itself.)
    /// </summary>
    public static class PlainPasswordErrors
    {
        /// <summary>
        /// Створює очікувану помилку для випадку відсутнього або порожнього відкритого
        /// пароля.
        ///
        /// (Creates an expected error for a missing or blank plain password.)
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
        public static Error EmptyPlainPassword<TType>()
            => new(
                DomainErrorCodes.PlainPassword.EmptyPlainPassword,
                $"Plain password is empty, missing, or contains only whitespace. Owner: '{typeof(TType).Name}'!",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку відсутності літери нижнього регістру в
        /// новому паролі.
        ///
        /// (Creates an expected error for a new password missing a lowercase letter.)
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
        public static Error MissingLowercaseLetterPlainPassword<TType>()
            => new(
                DomainErrorCodes.PlainPassword.MissingLowercaseLetterPlainPassword,
                $"Plain password must contain at least one lowercase letter. Owner: '{typeof(TType).Name}'!",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку відсутності літери верхнього регістру в
        /// новому паролі.
        ///
        /// (Creates an expected error for a new password missing an uppercase letter.)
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
        public static Error MissingUppercaseLetterPlainPassword<TType>()
            => new(
                DomainErrorCodes.PlainPassword.MissingUppercaseLetterPlainPassword,
                $"Plain password must contain at least one uppercase letter. Owner: '{typeof(TType).Name}'!",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку відсутності ASCII-цифри в новому паролі.
        ///
        /// (Creates an expected error for a new password missing an ASCII digit.)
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
        public static Error MissingDigitPlainPassword<TType>()
            => new(
                DomainErrorCodes.PlainPassword.MissingNumberPlainPassword,
                "Plain password must contain at least one ASCII digit from '0' to '9'. " +
                $"Owner: '{typeof(TType).Name}'!",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку перевищення максимальної довжини нового
        /// пароля.
        ///
        /// (Creates an expected error for a new password exceeding its maximum length.)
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
        public static Error TooLongPlainPassword<TType>(int actualLength, int maximumLength)
            => new(
                DomainErrorCodes.PlainPassword.TooLongPlainPassword,
                $"Plain password length exceeds the allowed maximum. Actual length: '{actualLength}'. " +
                $"Maximum length: '{maximumLength}'. Owner: '{typeof(TType).Name}'!",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку недостатньої довжини нового пароля.
        ///
        /// (Creates an expected error for a new password below its minimum length.)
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
        public static Error TooShortPlainPassword<TType>(int actualLength, int minimumLength)
            => new(
                DomainErrorCodes.PlainPassword.TooShortPlainPassword,
                $"Plain password length is below the required minimum. Actual length: '{actualLength}'. " +
                $"Minimum length: '{minimumLength}'. Owner: '{typeof(TType).Name}'!",
                ErrorType.Validation
            );
    }
}
