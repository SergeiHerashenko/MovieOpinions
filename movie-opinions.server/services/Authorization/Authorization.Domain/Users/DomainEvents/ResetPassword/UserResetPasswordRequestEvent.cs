using Authorization.Domain.Common.Models;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Users.ValueObjects;

namespace Authorization.Domain.Users.DomainEvents.ResetPassword
{
    /// <summary>
    /// Доменний факт прийнятого запиту на скидання пароля користувача.
    ///
    /// (The domain fact that a user password reset request was accepted.)
    /// </summary>
    public sealed class UserResetPasswordRequestEvent : DomainEvent
    {
        /// <summary>
        /// Ідентифікатор користувача, який запросив скидання пароля.
        ///
        /// (The identifier of the user who requested a password reset.)
        /// </summary>
        public UserId UserId { get; }

        /// <summary>
        /// Логін для подальшої обробки прийнятого запиту.
        ///
        /// (The login used for subsequent processing of the accepted request.)
        /// </summary>
        public Login Login { get; }

        /// <summary>
        /// Зберігає користувача, логін та час прийняття запиту; секретний токен у подію
        /// не включає.
        ///
        /// (Stores the user identifier, login, and request time; the event does not
        /// contain the secret token.)
        /// </summary>
        /// <param name="userId">
        /// Ідентифікатор користувача, якому мають належати дані.
        ///
        /// (The identifier of the user who must own the data.)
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
        public UserResetPasswordRequestEvent(UserId userId, Login login, DateTimeOffset occurredOn)
            : base(occurredOn)
        {
            UserId = userId;
            Login = login;
        }
    }
}
