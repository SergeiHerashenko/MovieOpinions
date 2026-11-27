using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Users.Enums;
using Authorization.Domain.Users.ValueObjects;

namespace Authorization.Application.Common.Security
{
    /// <summary>
    /// Передає ідентифікатор, логін і роль користувача провайдеру access-токена.
    ///
    /// (Passes the user ID, login, and role to the access-token provider.)
    /// </summary>
    public class UserSessionDTO
    {
        /// <summary>
        /// Доменний ідентифікатор користувача, для якого створюється сесія.
        ///
        /// (The domain ID of the user whose session is being created.)
        /// </summary>
        public UserId UserId { get; }

        /// <summary>
        /// Доменний логін користувача.
        ///
        /// (The user’s domain login.)
        /// </summary>
        public Login Login { get; }

        /// <summary>
        /// Роль користувача для даних авторизації.
        ///
        /// (The user role included in authorization data.)
        /// </summary>
        public Role Role { get; }

        /// <summary>
        /// Зберігає доменні дані користувача для формування access-токена.
        ///
        /// (Stores the user domain data used to generate an access token.)
        /// </summary>
        /// <param name="userId">
        /// Ідентифікатор користувача.
        ///
        /// (The user identifier.)
        /// </param>
        /// <param name="login">
        /// Доменний логін користувача.
        ///
        /// (The user domain login.)
        /// </param>
        /// <param name="role">
        /// Роль користувача.
        ///
        /// (The user role.)
        /// </param>
        private UserSessionDTO(
            UserId userId,
            Login login,
            Role role)
        {
            UserId = userId;
            Login = login;
            Role = role;
        }

        /// <summary>
        /// Формує дані користувача для створення access-токена.
        ///
        /// (Builds user session data for access-token creation.)
        /// </summary>
        public static UserSessionDTO Create(
            UserId userId,
            Login login,
            Role role)
        {
            return new(
                userId,
                login,
                role
            );
        }
    }
}
