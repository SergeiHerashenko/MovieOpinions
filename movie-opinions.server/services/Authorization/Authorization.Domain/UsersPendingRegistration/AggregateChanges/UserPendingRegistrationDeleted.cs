using Authorization.Domain.Common.Models;
using Authorization.Domain.UsersPendingRegistration.ValueObjects;

namespace Authorization.Domain.UsersPendingRegistration.AggregateChanges
{
    /// <summary>
    /// Фіксує необхідність видалення запису незавершеної реєстрації за його
    /// ідентифікатором.
    ///
    /// (Records the need to delete a pending registration record by its identifier.)
    /// </summary>
    /// <remarks>
    /// Зміна описує подальше видалення під час збереження агрегату; її створення саме
    /// по собі не виконує операцію з базою даних.
    ///
    /// (The change describes a deletion to be applied when persisting the aggregate;
    /// constructing it does not perform a database operation.)
    /// </remarks>
    public sealed class UserPendingRegistrationDeleted : AggregateChange
    {
        /// <summary>
        /// Ідентифікатор запису незавершеної реєстрації, який потрібно видалити.
        ///
        /// (The identifier of the pending registration record to delete.)
        /// </summary>
        public UserPendingRegistrationId UserPendingRegistrationId { get; }

        /// <summary>
        /// Зберігає ідентифікатор запису для видалення та час відповідної зміни.
        ///
        /// (Stores the identifier of the record to delete and the time of the
        /// corresponding change.)
        /// </summary>
        /// <param name="userPendingRegistrationId">
        /// Ідентифікатор запису, який підлягає видаленню.
        ///
        /// (The identifier of the record scheduled for deletion.)
        /// </param>
        /// <param name="occurredOn">
        /// Переданий час настання зміни агрегату.
        ///
        /// (The supplied time when the aggregate change occurred.)
        /// </param>
        public UserPendingRegistrationDeleted(
            UserPendingRegistrationId userPendingRegistrationId,
            DateTimeOffset occurredOn)
            : base(occurredOn)
        {
            UserPendingRegistrationId = userPendingRegistrationId;
        }
    }
}
