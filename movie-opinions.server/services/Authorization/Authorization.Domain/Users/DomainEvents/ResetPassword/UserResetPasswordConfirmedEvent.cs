using Authorization.Domain.Common.Models;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.UserPasswordResetIds;
using Authorization.Domain.Users.ValueObjects;

namespace Authorization.Domain.Users.DomainEvents.ResetPassword
{
    /// <summary>
    /// Доменний факт успішного підтвердження скидання пароля користувача.
    ///
    /// (The domain fact that a user password reset was successfully confirmed.)
    /// </summary>
    public sealed class UserResetPasswordConfirmedEvent : DomainEvent
    {
        /// <summary>
        /// Ідентифікатор користувача, пароль якого змінено.
        ///
        /// (The identifier of the user whose password changed.)
        /// </summary>
        public UserId UserId { get; }

        /// <summary>
        /// Ідентифікатор підтвердженого запиту скидання пароля.
        ///
        /// (The confirmed password reset request identifier.)
        /// </summary>
        public UserPasswordResetId UserPasswordResetId { get; }

        /// <summary>
        /// Логін користувача на момент підтвердження.
        ///
        /// (The user login at confirmation time.)
        /// </summary>
        public Login Login { get; }

        /// <summary>
        /// Зберігає ідентифікатори користувача й запиту, логін та час підтвердження.
        ///
        /// (Stores the user/request identifiers, login, and confirmation time.)
        /// </summary>
        /// <param name="userId">
        /// Ідентифікатор користувача, якому мають належати дані.
        ///
        /// (The identifier of the user who must own the data.)
        /// </param>
        /// <param name="userPasswordResetId">
        /// Ідентифікатор запиту скидання пароля.
        ///
        /// (The password reset request identifier.)
        /// </param>
        /// <param name="login">
        /// Логін, використаний у відповідній операції.
        ///
        /// (The login used by the corresponding operation.)
        /// </param>
        /// <param name="occurredOn">
        /// Час факту або зміни, який зберігається у повідомленні.
        ///
        /// (The time of the fact or change stored in the message.)
        /// </param>
        public UserResetPasswordConfirmedEvent(
            UserId userId,
            UserPasswordResetId userPasswordResetId,
            Login login,
            DateTimeOffset occurredOn)
            : base(occurredOn)
        {
            UserId = userId;
            UserPasswordResetId = userPasswordResetId;
            Login = login;
        }
    }
}
