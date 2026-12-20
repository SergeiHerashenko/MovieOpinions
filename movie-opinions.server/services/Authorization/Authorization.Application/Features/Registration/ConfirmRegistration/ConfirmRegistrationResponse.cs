using Authorization.Domain.Common.Models;
using Authorization.Domain.Users.Enums;

namespace Authorization.Application.Features.Registration.ConfirmRegistration
{
    /// <summary>
    /// Містить результат успішного підтвердження реєстрації та дані створеної сесії.
    ///
    /// (Contains a successful registration confirmation result and created session data.)
    /// </summary>
    /// <typeparam name="TId">
    /// Тип значення ідентифікатора.
    ///
    /// (The identifier value type.)
    /// </typeparam>
    public class ConfirmRegistrationResponse<TId>
    {
        /// <summary>
        /// Ознака успішного завершення реєстрації.
        ///
        /// (The successful-registration indicator.)
        /// </summary>
        public bool IsSuccess { get; private set; }

        /// <summary>
        /// Значення ідентифікатора створеного користувача.
        ///
        /// (The created user identifier value.)
        /// </summary>
        public TId UserId { get; private set; }

        /// <summary>
        /// Роль створеного користувача.
        ///
        /// (The created user role.)
        /// </summary>
        public Role Role { get; private set; }

        /// <summary>
        /// Access-токен створеної сесії.
        ///
        /// (The created session access token.)
        /// </summary>
        public string AccessToken { get; private set; }

        /// <summary>
        /// Значення refresh-токена створеної сесії.
        ///
        /// (The created session refresh-token value.)
        /// </summary>
        public string RefreshToken { get; private set; }

        /// <summary>
        /// Ініціалізує дані результату підтвердження реєстрації.
        ///
        /// (Initializes the registration confirmation result data.)
        /// </summary>
        /// <param name="isSuccess">
        /// Ознака успішного завершення реєстрації.
        ///
        /// (The successful-registration indicator.)
        /// </param>
        /// <param name="userid">
        /// Ідентифікатор створеного користувача.
        ///
        /// (The created user identifier.)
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
        /// Сформоване значення refresh-токена.
        ///
        /// (The generated refresh-token value.)
        /// </param>
        internal ConfirmRegistrationResponse(
            bool isSuccess,
            TId userid,
            Role role,
            string accessToken,
            string refreshToken)
        {
            IsSuccess = isSuccess;
            UserId = userid;
            Role = role;
            AccessToken = accessToken;
            RefreshToken = refreshToken;
        }
    }

    /// <summary>
    /// Містить фабрику успішної відповіді підтвердження реєстрації.
    ///
    /// (Contains the successful registration confirmation response factory.)
    /// </summary>
    public static class ConfirmRegistrationResponse
    {
        /// <summary>
        /// Створює успішну відповідь із даних користувача та підготовлених токенів.
        ///
        /// (Creates a successful response from user data and prepared tokens.)
        /// </summary>
        /// <typeparam name="TId">
        /// Тип значення ідентифікатора.
        ///
        /// (The identifier value type.)
        /// </typeparam>
        /// <param name="stronglyTypedId">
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
        /// Успішна відповідь підтвердження.
        ///
        /// (The successful confirmation response.)
        /// </returns>
        /// <remarks>
        /// Фабрика лише формує відповідь; завершення транзакції забезпечує прикладний сценарій.
        ///
        /// (The factory only constructs the response; the application workflow ensures transaction completion.)
        /// </remarks>
        public static ConfirmRegistrationResponse<TId> Success<TId>(
            StronglyTypedId<TId> stronglyTypedId,
            Role role,
            string accessToken,
            string refreshToken)
        {
            return new(true, stronglyTypedId.Value, role, accessToken, refreshToken);
        }
    }
}
