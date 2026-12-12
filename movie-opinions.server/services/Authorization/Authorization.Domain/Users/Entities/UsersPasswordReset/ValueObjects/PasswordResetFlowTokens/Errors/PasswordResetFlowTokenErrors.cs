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
        public static Error Empty<TType>()
            => new(
                DomainErrorCodes.PasswordResetFlowToken.Empty,
                $"Password reset flow token validation failed for type '{typeof(TType).Name}': " +
                "the value is missing, empty, or whitespace-only.",
                ErrorType.Validation
            );

        public static Error InvalidLength<TType>(int actualLength, int expectedLength)
            => new(
                DomainErrorCodes.PasswordResetFlowToken.InvalidLength,
                $"Password reset flow token validation failed for type '{typeof(TType).Name}': " +
                $"expected encoded length is {expectedLength}, " +
                $"but the actual length is {actualLength}.",
                ErrorType.Validation
            );

        public static Error InvalidFormat<TType>()
            => new(
                DomainErrorCodes.PasswordResetFlowToken.InvalidFormat,
                $"Password reset flow token validation failed for type '{typeof(TType).Name}': " +
                "the value is not valid Base64 encoding of a token with the expected decoded size.",
                ErrorType.Validation
            );

        public static Error ResetTokenMismatch<TType>()
           => new(
               DomainErrorCodes.PasswordResetFlowToken.ResetTokenMismatch,
               $"Password reset flow token validation failed for type '{typeof(TType).Name}': " +
               "the supplied token does not match the current password reset flow.",
               ErrorType.Validation
           );
    }
}
