using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.PasswordResetFlowTokens.Errors
{
    /// <summary>
    /// Створює очікувані помилки перевірки вхідного токена та його відповідності
    /// поточному потоку скидання пароля.
    ///
    /// (Creates expected errors for validating an incoming token and matching it to
    /// the current password reset flow.)
    /// </summary>
    /// <remarks>
    /// Повідомлення містять внутрішню діагностику без значення секретного токена.
    ///
    /// (Messages contain internal diagnostics without the secret token value.)
    /// </remarks>
    public static class PasswordResetFlowTokenErrors
    {
        /// <summary>
        /// Створює очікувану помилку для випадку відсутнього значення токена скидання
        /// пароля.
        ///
        /// (Creates an expected error for a missing password reset token.)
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
                DomainErrorCodes.PasswordResetFlowToken.Empty,
                $"Password reset flow token validation failed for type '{typeof(TType).Name}': " +
                "the value is missing, empty, or whitespace-only.",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку неправильної довжини токена скидання
        /// пароля.
        ///
        /// (Creates an expected error for an invalid password reset token length.)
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
                DomainErrorCodes.PasswordResetFlowToken.InvalidLength,
                $"Password reset flow token validation failed for type '{typeof(TType).Name}': " +
                $"expected encoded length is {expectedLength}, " +
                $"but the actual length is {actualLength}.",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку неправильного формату токена скидання
        /// пароля.
        ///
        /// (Creates an expected error for an invalid password reset token format.)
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
                DomainErrorCodes.PasswordResetFlowToken.InvalidFormat,
                $"Password reset flow token validation failed for type '{typeof(TType).Name}': " +
                "the value is not valid Base64 encoding of a token with the expected decoded size.",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку невідповідності токена скидання пароля.
        ///
        /// (Creates an expected error for a password reset token mismatch.)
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
        public static Error ResetTokenMismatch<TType>()
           => new(
               DomainErrorCodes.PasswordResetFlowToken.ResetTokenMismatch,
               $"Password reset flow token validation failed for type '{typeof(TType).Name}': " +
               "the supplied token does not match the current password reset flow.",
               ErrorType.Validation
           );
    }
}
