using Authorization.Application.Services.AccessServices.Models.Interfaces;
using Authorization.Domain.Common.Models;

namespace Authorization.Application.Services.AccessServices.Models
{
    /// <summary>
    /// Містить дані остаточно видаленого акаунту.
    ///
    /// (Contains details of a permanently deleted account.)
    /// </summary>
    /// <typeparam name="TId">
    /// Тип скалярного значення ідентифікатора.
    ///
    /// (The scalar identifier value type.)
    /// </typeparam>
    public sealed class PermanentlyDeletedUserDetails<TId> : IUserAccessDetails<TId>
    {
        /// <summary>
        /// Скалярний ідентифікатор користувача.
        ///
        /// (The scalar user identifier.)
        /// </summary>
        public TId UserId { get; }

        /// <summary>
        /// Зберігає ідентифікатор остаточно видаленого користувача.
        ///
        /// (Stores the permanently deleted user identifier.)
        /// </summary>
        /// <param name="userId">
        /// Скалярний ідентифікатор користувача.
        ///
        /// (The scalar user identifier.)
        /// </param>
        internal PermanentlyDeletedUserDetails(TId userId)
        {
            UserId = userId;
        }
    }

    /// <summary>
    /// Формує деталі остаточного видалення акаунту.
    ///
    /// (Builds permanent account-deletion details.)
    /// </summary>
    public static class PermanentlyDeletedUserDetails
    {
        /// <summary>
        /// Створює деталі зі скалярним ідентифікатором.
        ///
        /// (Creates details with a scalar identifier.)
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
        /// <returns>
        /// Створена модель відповіді.
        ///
        /// (The created response model.)
        /// </returns>
        public static PermanentlyDeletedUserDetails<TId> Create<TId>(StronglyTypedId<TId> aggregateId)
        {
            return new(aggregateId.Value);
        }
    }
}
