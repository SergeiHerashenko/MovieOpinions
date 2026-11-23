using Authorization.Domain.Users.Entities.UsersRefreshToken;

namespace Authorization.Application.Common.Security
{
    /// <summary>
    /// Містить створений access-токен і доменний refresh-токен для подальшого збереження.
    ///
    /// (Contains the generated access token and a domain refresh token for subsequent persistence.)
    /// </summary>
    public sealed class TokenResponse
    {
        /// <summary>
        /// Створений access-токен авторизаційної сесії.
        ///
        /// (The generated session access token.)
        /// </summary>
        public required string AccessToken { get; set; }

        /// <summary>
        /// Доменна сутність нового refresh-токена, яку потрібно зберегти разом зі змінами сценарію.
        ///
        /// (The new domain refresh-token entity to persist with the use case changes.)
        /// </summary>
        public required UserRefreshToken UserRefreshToken { get; set; }
    }
}
