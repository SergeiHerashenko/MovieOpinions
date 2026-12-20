using Authorization.Domain.Common.Models;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Users.Enums;

namespace Authorization.Application.Contracts.Profiles
{
    /// <summary>
    /// Містить дані запиту на видалення профілю користувача.
    ///
    /// (Contains the user profile видалення request data.)
    /// </summary>
    /// <typeparam name="TId">
    /// Тип значення ідентифікатора.
    ///
    /// (The identifier value type.)
    /// </typeparam>
    public sealed class DeleteProfileRequest<TId>
    {
        /// <summary>
        /// Значення ідентифікатора користувача в інтеграційному контракті.
        ///
        /// (The user identifier value in the integration contract.)
        /// </summary>
        public TId UserId { get; }

        /// <summary>
        /// Значення логіна користувача.
        ///
        /// (The user login value.)
        /// </summary>
        public string Login { get; }

        /// <summary>
        /// Роль користувача, передана сервісу профілів.
        ///
        /// (The user role supplied to the profile service.)
        /// </summary>
        public Role Role { get; }

        /// <summary>
        /// Ініціалізує контракт видалення профілю.
        ///
        /// (Initializes the profile видалення contract.)
        /// </summary>
        /// <param name="userId">
        /// Ідентифікатор користувача.
        ///
        /// (The user identifier.)
        /// </param>
        /// <param name="login">
        /// Значення логіна користувача.
        ///
        /// (The user login value.)
        /// </param>
        /// <param name="role">
        /// Роль користувача.
        ///
        /// (The user role.)
        /// </param>
        internal DeleteProfileRequest(TId userId, string login, Role role)
        {
            UserId = userId;
            Login = login;
            Role = role;
        }
    }

    /// <summary>
    /// Містить фабрику запиту на видалення профілю з доменних значень.
    ///
    /// (Contains the factory for a profile видалення request from domain values.)
    /// </summary>
    public static class DeleteProfileRequest
    {
        /// <summary>
        /// Створює контракт видалення профілю, витягуючи значення доменних ідентифікатора та логіна.
        ///
        /// (Creates the profile видалення contract by extracting the domain identifier and login values.)
        /// </summary>
        /// <typeparam name="TId">
        /// Тип значення ідентифікатора.
        ///
        /// (The identifier value type.)
        /// </typeparam>
        /// <param name="aggregateId">
        /// Типізований ідентифікатор агрегату.
        ///
        /// (The strongly typed aggregate identifier.)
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
        /// Створений інтеграційний запит.
        ///
        /// (The created integration request.)
        /// </returns>
        public static DeleteProfileRequest<TId> Create<TId>(StronglyTypedId<TId> aggregateId, Login login, Role role)
            => new(aggregateId.Value, login.Value, role);
    }
}
