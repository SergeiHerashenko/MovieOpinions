using Authorization.Domain.Common.Models;
using Authorization.Domain.Users.Aggregate;

namespace Authorization.Domain.Users.AggregateChanges.Users
{
    /// <summary>
    /// Фіксує створення користувача як зміну агрегату,
    /// яку потрібно зберегти.
    ///
    /// (Records user creation as an aggregate change
    /// to be persisted.)
    /// </summary>
    public sealed class UserCreated : AggregateChange
    {
        /// <summary>
        /// Посилання на створений агрегат користувача,
        /// який потрібно зберегти.
        ///
        /// (Reference to the created user aggregate
        /// to be persisted.)
        /// </summary>
        public User User { get; }

        /// <summary>
        /// Створює зміну агрегату для збереження нового користувача.
        ///
        /// (Creates an aggregate change for persisting a new user.)
        /// </summary>
        /// <param name="user">
        /// Створений агрегат користувача.
        ///
        /// (Created user aggregate.)
        /// </param>
        /// <param name="occurredOn">
        /// Час виникнення зміни агрегату.
        ///
        /// (Time when the aggregate change occurred.)
        /// </param>
        public UserCreated(User user, DateTimeOffset occurredOn)
            : base(occurredOn)
        {
            User = user;
        }
    }
}
