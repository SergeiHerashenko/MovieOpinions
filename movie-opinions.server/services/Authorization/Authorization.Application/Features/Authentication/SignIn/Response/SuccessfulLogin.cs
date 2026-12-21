using Authorization.Domain.Common.Models;
using Authorization.Domain.Users.Enums;

namespace Authorization.Application.Features.Authentication.SignIn.Response
{
    /// <summary>
    /// Містить дані успішного входу та створеної сесії.
    ///
    /// (Contains successful sign-in and created-session data.)
    /// </summary>
    /// <typeparam name="TId">
    /// Тип скалярного значення ідентифікатора.
    ///
    /// (The scalar identifier value type.)
    /// </typeparam>
    public sealed class SuccessfulLogin<TId>
    {
        /// <summary>
        /// Скалярний ідентифікатор користувача.
        ///
        /// (The scalar user identifier.)
        /// </summary>
        public TId UserId { get; private set; }

        /// <summary>
        /// Роль користувача.
        ///
        /// (The user role.)
        /// </summary>
        public Role Role { get; private set; }

        /// <summary>
        /// Сформований access-токен.
        ///
        /// (The generated access token.)
        /// </summary>
        public string AccessToken { get; private set; }

        /// <summary>
        /// Значення створеного refresh-токена.
        ///
        /// (The created refresh-token value.)
        /// </summary>
        public string RefreshToken { get; private set; }

        /// <summary>
        /// Зберігає дані користувача та його токени.
        ///
        /// (Stores user details and tokens.)
        /// </summary>
        /// <param name="userId">
        /// Скалярний ідентифікатор користувача.
        ///
        /// (The scalar user identifier.)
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
        /// Значення створеного refresh-токена.
        ///
        /// (The created refresh-token value.)
        /// </param>
        internal SuccessfulLogin(TId userId, Role role, string accessToken, string refreshToken)
        {
            UserId = userId;
            Role = role;
            AccessToken = accessToken;
            RefreshToken = refreshToken;
        }
    }

    /// <summary>
    /// Формує модель успішного входу.
    ///
    /// (Builds the successful sign-in model.)
    /// </summary>
    public static class SuccessfulLogin
    {
        /// <summary>
        /// Створює модель зі скалярним ідентифікатором користувача.
        ///
        /// (Creates a model with the scalar user identifier.)
        /// </summary>
        /// <typeparam name="TId">
        /// Тип скалярного значення ідентифікатора.
        ///
        /// (The scalar identifier value type.)
        /// </typeparam>
        /// <param name="aggregateId">
        /// Типізований ідентифікатор користувача.
        ///
        /// (The strongly typed user identifier.)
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
        /// Значення створеного refresh-токена.
        ///
        /// (The created refresh-token value.)
        /// </param>
        /// <returns>
        /// Модель успішного входу.
        ///
        /// (The successful sign-in model.)
        /// </returns>
        public static SuccessfulLogin<TId> Create<TId>(
            StronglyTypedId<TId> aggregateId,
            Role role,
            string accessToken,
            string refreshToken)
        {
            return new(aggregateId.Value, role, accessToken, refreshToken);
        }
    }
}
