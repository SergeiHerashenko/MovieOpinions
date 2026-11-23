using Authorization.Domain.Common.Models;
using Authorization.Domain.Users.Enums;

namespace Authorization.Application.Features.Registration.ConfirmRegistration
{
    /// <summary>
    /// Містить результат успішного підтвердження реєстрації та дані створеної сесії.
    ///
    /// (Contains a successful registration confirmation response and the created session data.)
    /// </summary>
    public class ConfirmRegistrationResponse<TId>
    {
        /// <summary>
        /// Ознака успішного підтвердження в даних відповіді.
        ///
        /// (Indicates successful confirmation in the response data.)
        /// </summary>
        public bool IsSuccess { get; private set; }

        /// <summary>
        /// Скалярний ідентифікатор створеного користувача.
        ///
        /// (The scalar ID of the created user.)
        /// </summary>
        public TId UserId { get; private set; }

        /// <summary>
        /// Фактична роль створеного користувача.
        ///
        /// (The created user’s actual role.)
        /// </summary>
        public Role Role { get; private set; }

        /// <summary>
        /// Access-токен створеної авторизаційної сесії.
        ///
        /// (The access token of the created authorization session.)
        /// </summary>
        public string AccessToken { get; private set; }

        /// <summary>
        /// Рядкове значення refresh-токена створеної сесії.
        ///
        /// (The refresh-token string of the created session.)
        /// </summary>
        public string RefreshToken { get; private set; }

        /// <summary>
        /// Ініціалізує дані відповіді підтвердження та токени створеної сесії.
        ///
        /// (Initializes confirmation response data and the created session tokens.)
        /// </summary>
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
    /// Формує відповіді успішного підтвердження реєстрації.
    ///
    /// (Builds successful registration confirmation responses.)
    /// </summary>
    public static class ConfirmRegistrationResponse
    {
        /// <summary>
        /// Формує успішну відповідь зі скалярним ID користувача, його роллю та токенами сесії.
        ///
        /// (Builds a successful response containing the scalar user ID, role, and session tokens.)
        /// </summary>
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
