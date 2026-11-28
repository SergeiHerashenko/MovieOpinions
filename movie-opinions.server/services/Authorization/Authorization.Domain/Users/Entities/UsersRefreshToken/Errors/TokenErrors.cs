using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Domain.Users.Entities.UsersRefreshToken.Errors
{
    /// <summary>
    /// Описує очікувані помилки перетворення
    /// вхідного значення refresh-токена.
    ///
    /// (Provides expected errors for parsing
    /// an incoming refresh token value.)
    /// </summary>
    public static class TokenErrors
    {
        public static Error Empty<TType>()
            => new(
                DomainErrorCodes.RefreshToken.Empty,
                "Refresh token must not be null, empty, or whitespace. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Validation
            );

        public static Error InvalidParseLength<TType>()
            => new(
                DomainErrorCodes.RefreshToken.InvalidParseLength,
                "Refresh token has an invalid encoded length. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Validation
            );

        public static Error InvalidParseFormat<TType>()
            => new(
                DomainErrorCodes.RefreshToken.InvalidParseFormat,
                "Refresh token must be valid Base64 representing the expected number of bytes. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Validation
            );
    }
}
