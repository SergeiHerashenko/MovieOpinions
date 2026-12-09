using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.RefreshTokens.Errors
{
    /// <summary>
    /// Описує очікувані помилки перетворення
    /// вхідного значення refresh-токена.
    ///
    /// (Provides expected errors for parsing
    /// an incoming refresh token value.)
    /// </summary>
    public static class RefreshTokenErrors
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

        public static Error ExpiredToken<TType>()
            => new(
                DomainErrorCodes.RefreshToken.ExpiredToken,
                $"Refresh token operation failed for type '{typeof(TType).Name}': " +
                "the token has expired and can no longer be used.",
                ErrorType.Forbidden
            );

        public static Error UnexpiredToken<TType>()
            => new(
                DomainErrorCodes.RefreshToken.UnexpiredToken,
                $"Refresh token operation failed for type '{typeof(TType).Name}': " +
                "the token has not yet expired, and it cannot be set to 'Expired' status.",
                ErrorType.Forbidden
            );

        public static Error NotFoundToken<TType>()
            => new(
                DomainErrorCodes.RefreshToken.NotFoundToken,
                $"The requested token was not found. Owner: '{typeof(TType).Name}'.",
                ErrorType.NotFound
            );
    }
}
