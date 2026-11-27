using Authorization.Application.Services.Access.Models;
using Authorization.Domain.Common.Models;

namespace Authorization.Application.Features.Authentication.SignIn.Response
{
    /// <summary>
    /// Позначає відмову у вході для остаточно видаленого облікового запису.
    ///
    /// (Represents a sign-in denial for a permanently deleted account.)
    /// </summary>
    /// <typeparam name="TId">
    /// Тип скалярного значення ідентифікатора користувача.
    ///
    /// (The scalar user-identifier value type.)
    /// </typeparam>
    public sealed class PermanentlyDeletedUserLogin<TId> : ISignInResult<TId>, IAccessDetails
    {
        /// <summary>
        /// Ідентифікатор користувача у скалярному вигляді.
        ///
        /// (The user identifier as a scalar value.)
        /// </summary>
        public TId UserId { get; }

        /// <summary>
        /// Зберігає ідентифікатор остаточно видаленого користувача.
        ///
        /// (Stores the identifier of the permanently deleted user.)
        /// </summary>
        /// <param name="userId">
        /// Ідентифікатор користувача.
        ///
        /// (The user identifier.)
        /// </param>
        internal PermanentlyDeletedUserLogin(TId userId)
        {
            UserId = userId;
        }
    }

    /// <summary>
    /// Формує відповідь про остаточне видалення користувача.
    ///
    /// (Builds a permanently deleted account response.)
    /// </summary>
    public static class PermanentlyDeletedUserLogin
    {
        /// <summary>
        /// Формує дані остаточно видаленого користувача з його скалярним ідентифікатором.
        ///
        /// (Builds permanent-deletion details with the scalar user identifier.)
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
        /// <returns>
        /// Створена модель відповіді.
        ///
        /// (The created response model.)
        /// </returns>
        public static PermanentlyDeletedUserLogin<TId> Create<TId>(StronglyTypedId<TId> aggregateId)
        {
            return new(aggregateId.Value);
        }
    }
}
