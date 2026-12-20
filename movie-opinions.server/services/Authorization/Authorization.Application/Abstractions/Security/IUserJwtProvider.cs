using Authorization.Application.Common.Security;

namespace Authorization.Application.Abstractions.Security
{
    /// <summary>
    /// Визначає порт формування access-токена користувача.
    ///
    /// (Defines the user access-token generation port.)
    /// </summary>
    public interface IUserJwtProvider
    {
        /// <summary>
        /// Формує access-токен на основі підготовлених даних користувача.
        ///
        /// (Generates an access token from the prepared user data.)
        /// </summary>
        /// <param name="userSessionDTO">
        /// Дані користувача для формування access-токена.
        ///
        /// (The user data for generating an access token.)
        /// </param>
        /// <returns>
        /// Сформований access-токен.
        ///
        /// (The generated access token.)
        /// </returns>
        string GenerateAccessToken(UserSessionDTO userSessionDTO);
    }
}
