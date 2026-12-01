using Authorization.Domain.Common.Models;
using Authorization.Domain.Common.ValueObjects.PasswordUser;
using Authorization.Domain.UsersPendingRegistration.Enums;
using Authorization.Domain.UsersPendingRegistration.ValueObjects;

namespace Authorization.Domain.UsersPendingRegistration.AggregateChanges
{
    /// <summary>
    /// Фіксує значення змінюваних полів незавершеної реєстрації для подальшого
    /// оновлення запису.
    ///
    /// (Records the mutable field values of a pending registration for a subsequent
    /// record update.)
    /// </summary>
    /// <remarks>
    /// Зберігає передані значення станом на момент створення зміни. Подальші переходи
    /// статусу агрегату не змінюють збережений у цій зміні статус.
    ///
    /// (Stores the supplied values at the time the change is created. Subsequent
    /// aggregate status transitions do not alter the status stored in this change.)
    /// </remarks>
    public sealed class UserPendingRegistrationUpdated : AggregateChange
    {
        /// <summary>
        /// Ідентифікатор запису незавершеної реєстрації для оновлення.
        ///
        /// (The identifier of the pending registration record to update.)
        /// </summary>
        public UserPendingRegistrationId UserPendingRegistrationId { get; }

        /// <summary>
        /// Пароль у формі хешу, який потрібно зберегти для реєстрації.
        ///
        /// (The password represented by its hash to persist for the registration.)
        /// </summary>
        public Password Password { get; }

        /// <summary>
        /// Токен поточного потоку реєстрації, який потрібно зберегти.
        ///
        /// (The current registration flow token to persist.)
        /// </summary>
        public RegistrationFlowToken RegistrationFlowToken { get; }

        /// <summary>
        /// Граничний момент чинності потоку реєстрації для збереження.
        ///
        /// (The registration flow expiration boundary to persist.)
        /// </summary>
        public DateTimeOffset ExpiresAt { get; }

        /// <summary>
        /// Час операції успішного завершення реєстрації або null.
        ///
        /// (The operation time of successful registration completion, or null.)
        /// </summary>
        public DateTimeOffset? CompletedTime { get; }

        /// <summary>
        /// Статус незавершеної реєстрації на момент формування зміни.
        ///
        /// (The pending registration status when the change was recorded.)
        /// </summary>
        public PendingRegistrationStatus Status { get; }

        /// <summary>
        /// Зберігає передані значення оновлюваних полів реєстрації та час зміни.
        ///
        /// (Stores the supplied registration field values to update and the change time.)
        /// </summary>
        /// <param name="userPendingRegistrationId">
        /// Ідентифікатор запису для оновлення.
        ///
        /// (The identifier of the record to update.)
        /// </param>
        /// <param name="password">
        /// Пароль у формі хешу для збереження.
        ///
        /// (The password represented by its hash to persist.)
        /// </param>
        /// <param name="registrationFlowToken">
        /// Токен поточного потоку реєстрації.
        ///
        /// (The current registration flow token.)
        /// </param>
        /// <param name="expiresAt">
        /// Граничний момент чинності потоку.
        ///
        /// (The flow expiration boundary.)
        /// </param>
        /// <param name="completedTime">
        /// Час операції завершення або null.
        ///
        /// (The completion operation time, or null.)
        /// </param>
        /// <param name="status">
        /// Статус реєстрації для збереження.
        ///
        /// (The registration status to persist.)
        /// </param>
        /// <param name="occurredOn">
        /// Переданий час настання зміни агрегату.
        ///
        /// (The supplied time when the aggregate change occurred.)
        /// </param>
        public UserPendingRegistrationUpdated(
            UserPendingRegistrationId userPendingRegistrationId,
            Password password,
            RegistrationFlowToken registrationFlowToken,
            DateTimeOffset expiresAt,
            DateTimeOffset? completedTime,
            PendingRegistrationStatus status,
            DateTimeOffset occurredOn)
            : base(occurredOn)
        {
            UserPendingRegistrationId = userPendingRegistrationId;
            Password = password;
            RegistrationFlowToken = registrationFlowToken;
            ExpiresAt = expiresAt;
            CompletedTime = completedTime;
            Status = status;
        }
    }
}
