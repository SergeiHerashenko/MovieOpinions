using Authorization.Domain.Common.Models;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Users.Enums;

namespace Authorization.Application.Contracts.Profiles
{
    /// <summary>
    /// Містить авторизаційні дані користувача для запиту на створення профілю.
    ///
    /// (Contains user authorization data for a profile creation request.)
    /// </summary>
    public sealed class CreateProfileRequest<TId>
    {
        /// <summary>
        /// Скалярний ідентифікатор користувача, до якого належить профіль.
        ///
        /// (The scalar ID of the user associated with the profile.)
        /// </summary>
        public TId UserId { get; }

        /// <summary>
        /// Рядковий логін користувача в запиті на створення профілю.
        ///
        /// (The user login string included in the profile creation request.)
        /// </summary>
        public string Login { get; }

        /// <summary>
        /// Роль користувача, передана в запиті на створення профілю.
        ///
        /// (The user role included in the profile creation request.)
        /// </summary>
        public Role Role { get; }

        /// <summary>
        /// Ініціалізує запит створення профілю скалярним ID, логіном і роллю користувача.
        ///
        /// (Initializes a profile creation request with the scalar user ID, login, and role.)
        /// </summary>
        internal CreateProfileRequest(
            TId userId,
            string login,
            Role role)
        {
            UserId = userId;
            Login = login;
            Role = role;
        }
    }

    /// <summary>
    /// Формує контракти створення профілю з доменних даних користувача.
    ///
    /// (Builds profile creation contracts from user domain data.)
    /// </summary>
    public static class CreateProfileRequest
    {
        /// <summary>
        /// Формує запит на створення профілю зі значень ID, логіна та ролі.
        ///
        /// (Builds a profile creation request from the ID, login, and role values.)
        /// </summary>
        public static CreateProfileRequest<TId> Create<TId>(
            StronglyTypedId<TId> aggregateId,
            Login login,
            Role role)
            => new(
                aggregateId.Value,
                login.Value,
                role
            );
    }
}
