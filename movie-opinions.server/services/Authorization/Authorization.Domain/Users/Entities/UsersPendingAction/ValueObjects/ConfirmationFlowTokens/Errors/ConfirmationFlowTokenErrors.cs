using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Domain.Users.Entities.UsersPendingAction.ValueObjects.ConfirmationFlowTokens.Errors
{
    /// <summary>
    /// Містить очікувані помилки валідації ConfirmationFlowToken.
    ///
    /// (Contains expected validation errors for ConfirmationFlowToken.)
    /// </summary>
    public static class ConfirmationFlowTokenErrors
    {
        /// <summary>
        /// Створює очікувану помилку для випадку відсутнього значення токена
        /// підтвердження дії.
        ///
        /// (Creates an expected error for a missing action confirmation token.)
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
                DomainErrorCodes.ConfirmationFlowToken.Empty,
                $"Confirmation flow token validation failed for type '{typeof(TType).Name}': the value is empty!",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку неправильної довжини токена
        /// підтвердження дії.
        ///
        /// (Creates an expected error for an invalid action confirmation token length.)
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
                DomainErrorCodes.ConfirmationFlowToken.InvalidLength,
                $"Confirmation flow token validation failed for type '{typeof(TType).Name}': " +
                $"expected encoded length is {expectedLength}, " +
                $"but the actual length is {actualLength}.",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку неправильного формату токена
        /// підтвердження дії.
        ///
        /// (Creates an expected error for an invalid action confirmation token format.)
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
                DomainErrorCodes.ConfirmationFlowToken.InvalidFormat,
                $"Confirmation flow token validation failed for type '{typeof(TType).Name}': " +
                $"the value is not valid Base64.",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку невідповідності токена підтвердження
        /// дії.
        ///
        /// (Creates an expected error for an action confirmation token mismatch.)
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
        public static Error ConfirmationTokenMismatch<TType>()
           => new(
               DomainErrorCodes.ConfirmationFlowToken.ConfirmationTokenMismatch,
               $"Pending action confirmation failed for type '{typeof(TType).Name}': " +
               "the provided confirmation token does not match.",
               ErrorType.Validation
           );
    }
}
