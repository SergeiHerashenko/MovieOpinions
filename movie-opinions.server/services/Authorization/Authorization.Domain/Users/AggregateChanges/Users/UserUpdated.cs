using Authorization.Domain.Common.Models;
using Authorization.Domain.Users.Aggregate;

namespace Authorization.Domain.Users.AggregateChanges.Users
{
    /// <summary>
    /// Зміна агрегату для збереження актуального стану та UpdatedAt користувача.
    ///
    /// (An aggregate change used to persist the current user state and UpdatedAt.)
    /// </summary>
    public sealed class UserUpdated : AggregateChange
    {
        /// <summary>
        /// Посилання на поточний агрегат користувача; знімок його полів не створюється.
        ///
        /// (A reference to the current user aggregate; its fields are not snapshotted.)
        /// </summary>
        public User User { get; }

        /// <summary>
        /// Зберігає посилання на користувача та час оновлення агрегату.
        ///
        /// (Stores a user reference and the aggregate update time.)
        /// </summary>
        /// <param name="user">
        /// Агрегат користувача, до якого застосовується підготовлена операція.
        ///
        /// (The user aggregate to which the prepared operation applies.)
        /// </param>
        /// <param name="occurredOn">
        /// Час факту або зміни, який зберігається у повідомленні.
        ///
        /// (The time of the fact or change stored in the message.)
        /// </param>
        public UserUpdated(User user, DateTimeOffset occurredOn)
            : base(occurredOn)
        {
            User = user;
        }
    }
}
