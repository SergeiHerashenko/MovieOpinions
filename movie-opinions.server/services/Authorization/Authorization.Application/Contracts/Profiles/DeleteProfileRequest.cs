using Authorization.Domain.Common.Models;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Users.Enums;

namespace Authorization.Application.Contracts.Profiles
{
    /// <summary>
    /// Містить авторизаційні дані користувача для запиту на видалення профілю.
    ///
    /// (Contains user authorization data for a profile deletion request.)
    /// </summary>
    public sealed class DeleteProfileRequest<TId>
    {
        /// <summary>
        /// Скалярний ідентифікатор користувача, до якого належить профіль.
        ///
        /// (The scalar ID of the user associated with the profile.)
        /// </summary>
        public TId UserId { get; }

        /// <summary>
        /// Рядковий логін користувача в запиті на видалення профілю.
        ///
        /// (The user login string included in the profile deletion request.)
        /// </summary>
        public string Login { get; }

        /// <summary>
        /// Роль користувача, передана в запиті на видалення профілю.
        ///
        /// (The user role included in the profile deletion request.)
        /// </summary>
        public Role Role { get; }

        /// <summary>
        /// Ініціалізує запит видалення профілю скалярним ID, логіном і роллю користувача.
        ///
        /// (Initializes a profile deletion request with the scalar user ID, login, and role.)
        /// </summary>
        internal DeleteProfileRequest(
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
    /// Формує контракти видалення профілю з доменних даних користувача.
    ///
    /// (Builds profile deletion contracts from user domain data.)
    /// </summary>
    public static class DeleteProfileRequest
    {
        /// <summary>
        /// Формує запит на видалення профілю зі значень ID, логіна та ролі.
        ///
        /// (Builds a profile deletion request from the ID, login, and role values.)
        /// </summary>
        public static DeleteProfileRequest<TId> Create<TId>(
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
