using Authorization.Application.Services.Access.Models;
using Authorization.Domain.Common.Models;

namespace Authorization.Application.Features.Authentication.SignIn.Response
{
    /// <summary>
    /// Містить дані видаленого користувача, для якого ще доступне відновлення.
    ///
    /// (Contains details of a deleted account that is still eligible for restoration.)
    /// </summary>
    /// <typeparam name="TId">
    /// Тип скалярного значення ідентифікатора користувача.
    ///
    /// (The scalar user-identifier value type.)
    /// </typeparam>
    public sealed class DeletedUserLogin<TId> : ISignInResult<TId>, IAccessDetails
    {
        /// <summary>
        /// Ідентифікатор користувача у скалярному вигляді.
        ///
        /// (The user identifier as a scalar value.)
        /// </summary>
        public TId UserId { get; }

        /// <summary>
        /// Часова межа дозволеного відновлення облікового запису.
        ///
        /// (The deadline for restoring the account.)
        /// </summary>
        public DateTimeOffset RestoreUntil { get; }

        /// <summary>
        /// Зберігає ідентифікатор і часову межу відновлення користувача.
        ///
        /// (Stores the user identifier and account restoration deadline.)
        /// </summary>
        /// <param name="userId">
        /// Ідентифікатор користувача.
        ///
        /// (The user identifier.)
        /// </param>
        /// <param name="restoreUntil">
        /// Часова межа відновлення облікового запису.
        ///
        /// (The account restoration deadline.)
        /// </param>
        internal DeletedUserLogin(
            TId userId,
            DateTimeOffset restoreUntil)
        {
            UserId = userId;
            RestoreUntil = restoreUntil;
        }
    }

    /// <summary>
    /// Формує відповідь із часовою межею відновлення видаленого користувача.
    ///
    /// (Builds a response containing the restoration deadline for a deleted account.)
    /// </summary>
    public static class DeletedUserLogin
    {
        /// <summary>
        /// Формує дані видаленого користувача з переданою межею відновлення.
        ///
        /// (Builds deleted-account details with the supplied restoration deadline.)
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
        public static DeletedUserLogin<TId> Create<TId>(
            StronglyTypedId<TId> aggregateId,
            DateTimeOffset restoreUntil)
        {
            return new(
                aggregateId.Value,
                restoreUntil
            );
        }
    }
}
