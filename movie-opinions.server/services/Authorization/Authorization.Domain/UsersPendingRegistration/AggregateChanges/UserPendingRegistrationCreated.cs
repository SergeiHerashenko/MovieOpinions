using Authorization.Domain.Common.Models;

namespace Authorization.Domain.UsersPendingRegistration.AggregateChanges
{
    /// <summary>
    /// Фіксує створення незавершеної реєстрації як зміну агрегату для подальшого
    /// збереження.
    ///
    /// (Records the creation of a pending registration as an aggregate change to be
    /// persisted.)
    /// </summary>
    /// <remarks>
    /// Містить посилання на переданий агрегат. Окрема копія його стану не
    /// створюється.
    ///
    /// (Contains a reference to the supplied aggregate. A separate copy of its state
    /// is not created.)
    /// </remarks>
    public sealed class UserPendingRegistrationCreated : AggregateChange
    {
        /// <summary>
        /// Агрегат незавершеної реєстрації, дані якого потрібно зберегти як новий запис.
        ///
        /// (The pending registration aggregate whose data must be persisted as a new
        /// record.)
        /// </summary>
        public UserPendingRegistration UserPendingRegistration { get; }

        /// <summary>
        /// Зберігає посилання на створений агрегат і передає час зміни базовому класу.
        ///
        /// (Stores a reference to the created aggregate and passes the change time to the
        /// base class.)
        /// </summary>
        /// <param name="userPendingRegistration">
        /// Створений агрегат незавершеної реєстрації.
        ///
        /// (The created pending registration aggregate.)
        /// </param>
        /// <param name="occurredOn">
        /// Переданий час настання зміни агрегату.
        ///
        /// (The supplied time when the aggregate change occurred.)
        /// </param>
        public UserPendingRegistrationCreated(
            UserPendingRegistration userPendingRegistration,
            DateTimeOffset occurredOn)
            : base(occurredOn)
        {
            UserPendingRegistration = userPendingRegistration;
        }
    }
}
