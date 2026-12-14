using Authorization.Domain.Common.Models;
using Authorization.Domain.Users.Entities.UsersDeletion;

namespace Authorization.Domain.Users.AggregateChanges.Deletion
{
    /// <summary>
    /// Зміна агрегату для збереження нового запису видалення користувача.
    ///
    /// (An aggregate change used to persist a new user deletion record.)
    /// </summary>
    public sealed class UserDeletionCreated : AggregateChange
    {
        /// <summary>
        /// Посилання на створений запис видалення; окрема копія сутності не створюється.
        ///
        /// (A reference to the created deletion record; the entity is not cloned.)
        /// </summary>
        public UserDeletion UserDeletion { get; }

        /// <summary>
        /// Зберігає посилання на новий запис видалення та час зміни.
        ///
        /// (Stores a reference to the new deletion record and the change time.)
        /// </summary>
        /// <param name="userDeletion">
        /// Запис видалення користувача.
        ///
        /// (The user deletion record.)
        /// </param>
        /// <param name="occurredOn">
        /// Час факту або зміни, який зберігається у повідомленні.
        ///
        /// (The time of the fact or change stored in the message.)
        /// </param>
        public UserDeletionCreated(UserDeletion userDeletion, DateTimeOffset occurredOn)
            : base(occurredOn)
        {
            UserDeletion = userDeletion;
        }
    }
}
