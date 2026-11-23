using Authorization.Application.Common.Security;

namespace Authorization.Application.Abstractions.Security
{
    /// <summary>
    /// Визначає створення access-токена з даних авторизаційної сесії користувача.
    ///
    /// (Defines access-token creation from user session data.)
    /// </summary>
    public interface IUserJwtProvider
    {
        /// <summary>
        /// Формує підписаний access-токен із даних користувача та його ролі.
        ///
        /// (Builds a signed access token from the user identity and role.)
        /// </summary>
        string GenerateAccessToken(UserSessionDTO userSessionDTO);
    }
}
