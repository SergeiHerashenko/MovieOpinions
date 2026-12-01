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
        public static Error Empty<TType>()
            => new(
                DomainErrorCodes.RegistrationFlowToken.Empty,
                $"Registration flow token validation failed for type '{typeof(TType).Name}': the value is empty!",
                ErrorType.Validation
            );

        public static Error InvalidLength<TType>(
            int actualLength,
            int expectedLength)
            => new(
                DomainErrorCodes.RegistrationFlowToken.InvalidLength,
                $"Registration flow token validation failed for type '{typeof(TType).Name}': " +
                $"expected encoded length is {expectedLength}, " +
                $"but the actual length is {actualLength}.",
                ErrorType.Validation
            );

        public static Error InvalidFormat<TType>()
            => new(
                DomainErrorCodes.RegistrationFlowToken.InvalidFormat,
                $"Registration flow token validation failed for type '{typeof(TType).Name}': " +
                $"the value is not valid Base64.",
                ErrorType.Validation
            );
    }
}
