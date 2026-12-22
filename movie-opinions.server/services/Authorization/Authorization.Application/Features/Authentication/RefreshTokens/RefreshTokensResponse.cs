using Authorization.Domain.Users.Enums;

namespace Authorization.Application.Features.Authentication.RefreshTokens
{
    /// <summary>
    /// Представляє результат успішного оновлення сесії,
    /// який містить дані користувача та нову пару токенів.
    ///
    /// (Represents a successful session renewal result
    /// containing user data and a new token pair.)
    /// </summary>
    /// <typeparam name="TId">
    /// Тип ідентифікатора користувача у відповіді.
    ///
    /// (The type of the user identifier in the response.)
    /// </typeparam>
    public class RefreshTokensResponse<TId>
    {
        /// <summary>
        /// Ідентифікатор власника оновленої сесії.
        ///
        /// (The identifier of the renewed session owner.)
        /// </summary>
        public TId UserId { get; }

        /// <summary>
        /// Актуальна роль користувача на момент оновлення сесії.
        ///
        /// (The user's current role at the time of session renewal.)
        /// </summary>
        public Role Role { get; }

        /// <summary>
        /// Новий access-токен, виданий під час оновлення сесії.
        ///
        /// (The new access token issued during session renewal.)
        /// </summary>
        public string AccessToken { get; }

        /// <summary>
        /// Новий секретний refresh-токен для наступного оновлення сесії.
        ///
        /// (The new secret refresh token for the next session renewal.)
        /// </summary>
        public string RefreshToken { get; }

        /// <summary>
        /// Формує відповідь із підготовлених даних користувача
        /// та нової пари токенів без повторної валідації.
        ///
        /// (Builds the response from prepared user data and
        /// the new token pair without repeated validation.)
        /// </summary>
        /// <param name="userId">
        /// Ідентифікатор власника оновленої сесії.
        ///
        /// (The identifier of the renewed session owner.)
        /// </param>
        /// <param name="role">
        /// Актуальна роль користувача.
        ///
        /// (The user's current role.)
        /// </param>
        /// <param name="accessToken">
        /// Новий access-токен.
        ///
        /// (The new access token.)
        /// </param>
        /// <param name="refreshToken">
        /// Новий refresh-токен.
        ///
        /// (The new refresh token.)
        /// </param>
        public RefreshTokensResponse(TId userId, Role role, string accessToken, string refreshToken)
        {
            UserId = userId;
            Role = role;
            AccessToken = accessToken;
            RefreshToken = refreshToken;
        }
    }
}
