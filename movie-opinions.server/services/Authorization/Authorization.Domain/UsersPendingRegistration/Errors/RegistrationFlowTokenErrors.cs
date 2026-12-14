using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Domain.UsersPendingRegistration.Errors
{
    /// <summary>
    /// Створює очікувані помилки валідації зовнішнього значення токена потоку
    /// реєстрації.
    ///
    /// (Creates expected validation errors for an externally supplied registration
    /// flow token value.)
    /// </summary>
    /// <remarks>
    /// Описує порожнє значення, неправильну довжину та непридатний Base64-формат або
    /// розмір декодованого токена. Повідомлення не містять переданого значення
    /// токена.
    ///
    /// (Describes an empty value, an invalid length, and an invalid Base64 format or
    /// decoded token size. Messages do not contain the supplied token value.)
    /// </remarks>
    public static class RegistrationFlowTokenErrors
    {
        /// <summary>
        /// Створює очікувану помилку для випадку відсутнього значення токена реєстрації.
        ///
        /// (Creates an expected error for a missing registration token.)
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
                DomainErrorCodes.RegistrationFlowToken.Empty,
                $"Registration flow token validation failed for type '{typeof(TType).Name}': the value is empty!",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку неправильної довжини токена реєстрації.
        ///
        /// (Creates an expected error for an invalid registration token length.)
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
        /// <param name="expectedLength">
        /// Очікувана довжина закодованого токена.
        ///
        /// (The expected encoded token length.)
        /// </param>
        /// <returns>
        /// Помилка категорії Validation зі стабільним доменним кодом.
        ///
        /// (An error in the Validation category with a stable domain code.)
        /// </returns>
        public static Error InvalidLength<TType>(int actualLength, int expectedLength)
            => new(
                DomainErrorCodes.RegistrationFlowToken.InvalidLength,
                $"Registration flow token validation failed for type '{typeof(TType).Name}': " +
                $"expected encoded length is {expectedLength}, " +
                $"but the actual length is {actualLength}.",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку неправильного формату токена реєстрації.
        ///
        /// (Creates an expected error for an invalid registration token format.)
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
                DomainErrorCodes.RegistrationFlowToken.InvalidFormat,
                $"Registration flow token validation failed for type '{typeof(TType).Name}': " +
                $"the value is not valid Base64.",
                ErrorType.Validation
            );
    }
}
