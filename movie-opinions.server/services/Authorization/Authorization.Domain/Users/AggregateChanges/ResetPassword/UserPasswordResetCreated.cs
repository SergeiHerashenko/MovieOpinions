using Authorization.Domain.Common.Models;
using Authorization.Domain.Users.Entities.UsersPasswordReset;

namespace Authorization.Domain.Users.AggregateChanges.ResetPassword
{
    /// <summary>
    /// Зміна агрегату для збереження нового запиту скидання пароля.
    ///
    /// (An aggregate change used to persist a new password reset request.)
    /// </summary>
    public sealed class UserPasswordResetCreated : AggregateChange
    {
        /// <summary>
        /// Посилання на новий запит скидання пароля; окрема копія сутності не
        /// створюється.
        ///
        /// (A reference to the new password reset request; the entity is not cloned.)
        /// </summary>
        public UserPasswordReset UserPasswordReset { get; }

        /// <summary>
        /// Зберігає посилання на створений запит і час зміни.
        ///
        /// (Stores a reference to the created request and the change time.)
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
        public UserPasswordResetCreated(UserPasswordReset userPasswordReset, DateTimeOffset occurredOn)
            : base(occurredOn)
        {
            UserPasswordReset = userPasswordReset;
        }
    }
}
