using Authorization.Domain.Users.Entities.UsersRefreshToken;

namespace Authorization.Application.Common.Security
{
    /// <summary>
    /// Містить підготовлені токени користувацької сесії.
    ///
    /// (Contains the prepared user-session tokens.)
    /// </summary>
    /// <remarks>
    /// Refresh-токен представлено доменною сутністю, створеною в агрегаті; це внутрішній результат підготовки, а не
    /// підтвердження запису в БД.
    ///
    /// (The refresh token is the domain entity created on the aggregate; this preparation result does not confirm
    /// database persistence.)
    /// </remarks>
    public sealed class TokenResponse
    {
        /// <summary>
        /// Сформований access-токен.
        ///
        /// (The generated access token.)
        /// </summary>
        public required string AccessToken { get; set; }

        /// <summary>
        /// Створена доменна сутність refresh-токена.
        ///
        /// (The created refresh-token domain entity.)
        /// </summary>
        public required UserRefreshToken UserRefreshToken { get; set; }
    }
}
