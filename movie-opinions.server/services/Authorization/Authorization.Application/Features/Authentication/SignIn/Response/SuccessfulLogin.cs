using Authorization.Domain.Common.Models;
using Authorization.Domain.Users.Enums;

namespace Authorization.Application.Features.Authentication.SignIn.Response
{
    /// <summary>
    /// Містить ідентифікатор, роль і токени успішно автентифікованого користувача.
    ///
    /// (Contains the identifier, role, and tokens of a successfully authenticated user.)
    /// </summary>
    /// <typeparam name="TId">
    /// Тип скалярного значення ідентифікатора користувача.
    ///
    /// (The scalar user-identifier value type.)
    /// </typeparam>
    public sealed class SuccessfulLogin<TId> : ISignInResult<TId>
    {
        /// <summary>
        /// Ідентифікатор користувача у скалярному вигляді.
        ///
        /// (The user identifier as a scalar value.)
        /// </summary>
        public TId UserId { get; private set; }

        /// <summary>
        /// Роль користувача на момент формування відповіді.
        ///
        /// (The user role when the response was created.)
        /// </summary>
        public Role Role { get; private set; }

        /// <summary>
        /// Access-токен створеної сесії.
        ///
        /// (The access token for the created session.)
        /// </summary>
        public string AccessToken { get; private set; }

        /// <summary>
        /// Значення refresh-токена створеної сесії.
        ///
        /// (The refresh token value for the created session.)
        /// </summary>  
        public string RefreshToken { get; private set; }

        /// <summary>
        /// Зберігає дані автентифікованого користувача й видані токени.
        ///
        /// (Stores the authenticated user details and issued tokens.)
        /// </summary>
        /// <param name="userId">
        /// Ідентифікатор користувача.
        ///
        /// (The user identifier.)
        /// </param>
        /// <param name="role">
        /// Роль користувача.
        ///
        /// (The user role.)
        /// </param>
        /// <param name="accessToken">
        /// Сформований access-токен.
        ///
        /// (The generated access token.)
        /// </param>
        /// <param name="refreshToken">
        /// Значення сформованого refresh-токена.
        ///
        /// (The generated refresh-token value.)
        /// </param>
        internal SuccessfulLogin(
            TId userId,
            Role role,
            string accessToken,
            string refreshToken)
        {
            UserId = userId;
            Role = role;
            AccessToken = accessToken;
            RefreshToken = refreshToken;
        }
    }

    /// <summary>
    /// Формує дані відповіді успішного входу.
    ///
    /// (Builds a successful sign-in response payload.)
    /// </summary>
    public static class SuccessfulLogin
    {
        /// <summary>
        /// Формує дані успішного входу зі скалярним ідентифікатором, роллю та токенами.
        ///
        /// (Builds successful sign-in details with the scalar identifier, role, and tokens.)
        /// </summary>
        /// <typeparam name="TId">
        /// Тип скалярного значення ідентифікатора користувача.
        ///
        /// (The scalar user-identifier value type.)
        /// </typeparam>
        /// <param name="aggregateId">
        /// Типізований ідентифікатор користувача, з якого береться скалярне значення.
        ///
        /// (The strongly typed user identifier whose scalar value is extracted.)
        /// </param>
        /// <param name="role">
        /// Роль користувача.
        ///
        /// (The user role.)
        /// </param>
        /// <param name="accessToken">
        /// Сформований access-токен.
        ///
        /// (The generated access token.)
        /// </param>
        /// <param name="refreshToken">
        /// Значення сформованого refresh-токена.
        ///
        /// (The generated refresh-token value.)
        /// </param>
        /// <returns>
        /// Створена модель відповіді.
        ///
        /// (The created response model.)
        /// </returns>
        public static SuccessfulLogin<TId> Create<TId>(
            StronglyTypedId<TId> aggregateId,
            Role role,
            string accessToken,
            string refreshToken)
        {
            return new(
                aggregateId.Value,
                role,
                accessToken,
                refreshToken
            );
        }
    }
}
