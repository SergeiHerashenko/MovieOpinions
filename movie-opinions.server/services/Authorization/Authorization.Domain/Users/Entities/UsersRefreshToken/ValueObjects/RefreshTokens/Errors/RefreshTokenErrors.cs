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
        /// <summary>
        /// Створює очікувану помилку для випадку відсутнього значення refresh-токена.
        ///
        /// (Creates an expected error for a missing refresh token.)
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
                DomainErrorCodes.RefreshToken.Empty,
                "Refresh token must not be null, empty, or whitespace. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку неправильної довжини переданого
        /// refresh-токена.
        ///
        /// (Creates an expected error for an invalid supplied refresh token length.)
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
        public static Error InvalidParseLength<TType>()
            => new(
                DomainErrorCodes.RefreshToken.InvalidParseLength,
                "Refresh token has an invalid encoded length. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку неправильного Base64-формату
        /// refresh-токена.
        ///
        /// (Creates an expected error for an invalid refresh token Base64 format.)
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
        public static Error InvalidParseFormat<TType>()
            => new(
                DomainErrorCodes.RefreshToken.InvalidParseFormat,
                "Refresh token must be valid Base64 representing the expected number of bytes. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку завершення строку дії refresh-токена.
        ///
        /// (Creates an expected error for an expired refresh token.)
        /// </summary>
        /// <typeparam name="TType">
        /// Доменний тип, для якого формується результат або діагностика.
        ///
        /// (The domain type for which the result or diagnostics is created.)
        /// </typeparam>
        /// <returns>
        /// Помилка категорії Forbidden зі стабільним доменним кодом.
        ///
        /// (An error in the Forbidden category with a stable domain code.)
        /// </returns>
        public static Error ExpiredToken<TType>()
            => new(
                DomainErrorCodes.RefreshToken.ExpiredToken,
                $"Refresh token operation failed for type '{typeof(TType).Name}': " +
                "the token has expired and can no longer be used.",
                ErrorType.Forbidden
            );

        /// <summary>
        /// Створює очікувану помилку для випадку спроби прострочити refresh-токен до
        /// завершення його строку.
        ///
        /// (Creates an expected error for an attempt to expire a refresh token before its
        /// lifetime has elapsed.)
        /// </summary>
        /// <typeparam name="TType">
        /// Доменний тип, для якого формується результат або діагностика.
        ///
        /// (The domain type for which the result or diagnostics is created.)
        /// </typeparam>
        /// <returns>
        /// Помилка категорії Forbidden зі стабільним доменним кодом.
        ///
        /// (An error in the Forbidden category with a stable domain code.)
        /// </returns>
        public static Error UnexpiredToken<TType>()
            => new(
                DomainErrorCodes.RefreshToken.UnexpiredToken,
                $"Refresh token operation failed for type '{typeof(TType).Name}': " +
                "the token has not yet expired, and it cannot be set to 'Expired' status.",
                ErrorType.Forbidden
            );

        /// <summary>
        /// Створює очікувану помилку для випадку відсутності токена в поточній колекції
        /// користувача.
        ///
        /// (Creates an expected error for a token missing from the current user
        /// collection.)
        /// </summary>
        /// <typeparam name="TType">
        /// Доменний тип, для якого формується результат або діагностика.
        ///
        /// (The domain type for which the result or diagnostics is created.)
        /// </typeparam>
        /// <returns>
        /// Помилка категорії NotFound зі стабільним доменним кодом.
        ///
        /// (An error in the NotFound category with a stable domain code.)
        /// </returns>
        public static Error NotFoundToken<TType>()
            => new(
                DomainErrorCodes.RefreshToken.NotFoundToken,
                $"The requested token was not found. Owner: '{typeof(TType).Name}'.",
                ErrorType.NotFound
            );
    }
}
