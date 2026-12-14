using Authorization.Domain.Common.Models;
using Authorization.Domain.Users.Entities.UsersPasswordReset;

namespace Authorization.Domain.Users.AggregateChanges.ResetPassword
{
    /// <summary>
    /// Зміна агрегату для збереження оновленого запиту скидання пароля.
    ///
    /// (An aggregate change used to persist an updated password reset request.)
    /// </summary>
    public sealed class UserPasswordResetUpdated : AggregateChange
    {
        /// <summary>
        /// Посилання на запит у його поточному стані; окрема копія сутності не
        /// створюється.
        ///
        /// (A reference to the request in its current state; the entity is not cloned.)
        /// </summary>
        public UserPasswordReset UserPasswordReset { get; }

        /// <summary>
        /// Зберігає посилання на оновлений запит і час зміни.
        ///
        /// (Stores a reference to the updated request and the change time.)
        /// </summary>
        /// <param name="userPasswordReset">
        /// Поточний запит скидання пароля.
        ///
        /// (The current password reset request.)
        /// </param>
        /// <param name="occurredOn">
        /// Час факту або зміни, який зберігається у повідомленні.
        ///
        /// (The time of the fact or change stored in the message.)
        /// </param>
        public UserPasswordResetUpdated(UserPasswordReset userPasswordReset, DateTimeOffset occurredOn)
            : base(occurredOn)
        {
            UserPasswordReset = userPasswordReset;
        }
    }
}
