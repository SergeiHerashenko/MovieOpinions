using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Users.Enums;
using Authorization.Domain.Users.ValueObjects;

namespace Authorization.Application.Common.Security
{
    /// <summary>
    /// Містить дані користувача, необхідні для формування access-токена.
    ///
    /// (Contains the user data required to generate an access token.)
    /// </summary>
    public class UserSessionDTO
    {
        /// <summary>
        /// Ідентифікатор користувача.
        ///
        /// (The user identifier.)
        /// </summary>
        public UserId UserId { get; }

        /// <summary>
        /// Доменний логін користувача.
        ///
        /// (The domain user login.)
        /// </summary>
        public Login Login { get; }

        /// <summary>
        /// Роль користувача.
        ///
        /// (The user role.)
        /// </summary>
        public Role Role { get; }

        /// <summary>
        /// Ініціалізує дані сесії користувача.
        ///
        /// (Initializes the user-session data.)
        /// </summary>
        /// <param name="userId">
        /// Ідентифікатор користувача.
        ///
        /// (The user identifier.)
        /// </param>
        /// <param name="login">
        /// Доменний логін користувача.
        ///
        /// (The domain user login.)
        /// </param>
        /// <param name="role">
        /// Роль користувача.
        ///
        /// (The user role.)
        /// </param>
        private UserSessionDTO(UserId userId, Login login, Role role)
        {
            UserId = userId;
            Login = login;
            Role = role;
        }

        /// <summary>
        /// Створює дані для формування access-токена.
        ///
        /// (Creates the data for access-token generation.)
        /// </summary>
        /// <param name="userId">
        /// Ідентифікатор користувача.
        ///
        /// (The user identifier.)
        /// </param>
        /// <param name="login">
        /// Доменний логін користувача.
        ///
        /// (The domain user login.)
        /// </param>
        /// <param name="role">
        /// Роль користувача.
        ///
        /// (The user role.)
        /// </param>
        /// <returns>
        /// Створений екземпляр.
        ///
        /// (The created instance.)
        /// </returns>
        public static UserSessionDTO Create(UserId userId, Login login, Role role)
        {
            return new(userId, login, role);
        }
    }
}
