using Authorization.Application.Services.AccessServices.Models.Interfaces;
using Authorization.Domain.Common.Models;

namespace Authorization.Application.Services.AccessServices.Models
{
    /// <summary>
    /// Містить дані видаленого акаунту, доступного для відновлення.
    ///
    /// (Contains details of a deleted account eligible for restoration.)
    /// </summary>
    /// <typeparam name="TId">
    /// Тип скалярного значення ідентифікатора.
    ///
    /// (The scalar identifier value type.)
    /// </typeparam>
    public sealed class DeletedUserDetails<TId> : IUserAccessDetails<TId>
    {
        /// <summary>
        /// Скалярний ідентифікатор користувача.
        ///
        /// (The scalar user identifier.)
        /// </summary>
        public TId UserId { get; }

        /// <summary>
        /// Часова межа відновлення облікового запису.
        ///
        /// (The account restoration deadline.)
        /// </summary>
        public DateTimeOffset RestoreUntil { get; }

        /// <summary>
        /// Зберігає ідентифікатор та межу відновлення.
        ///
        /// (Stores the identifier and restoration deadline.)
        /// </summary>
        /// <param name="userId">
        /// Скалярний ідентифікатор користувача.
        ///
        /// (The scalar user identifier.)
        /// </param>
        /// <param name="restoreUntil">
        /// Часова межа відновлення облікового запису.
        ///
        /// (The account restoration deadline.)
        /// </param>
        internal DeletedUserDetails(TId userId, DateTimeOffset restoreUntil)
        {
            UserId = userId;
            RestoreUntil = restoreUntil;
        }
    }

    /// <summary>
    /// Формує деталі видаленого акаунту.
    ///
    /// (Builds deleted-account details.)
    /// </summary>
    public static class DeletedUserDetails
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
        /// <param name="restoreUntil">
        /// Часова межа відновлення облікового запису.
        ///
        /// (The account restoration deadline.)
        /// </param>
        /// <returns>
        /// Створена модель відповіді.
        ///
        /// (The created response model.)
        /// </returns>
        public static DeletedUserDetails<TId> Create<TId>(
            StronglyTypedId<TId> aggregateId,
            DateTimeOffset restoreUntil)
        {
            return new(aggregateId.Value, restoreUntil);
        }
    }
}
