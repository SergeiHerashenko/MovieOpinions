using Authorization.Domain.Common.Models;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.UsersPendingRegistration.ValueObjects;

namespace Authorization.Domain.UsersPendingRegistration.DomainEvents
{
    /// <summary>
    /// Фіксує бізнес-факт запиту реєстрації для нового або оновленого потоку.
    ///
    /// (Records the business fact that registration was requested for a new or
    /// refreshed flow.)
    /// </summary>
    /// <remarks>
    /// Містить ідентифікатор незавершеної реєстрації та пов'язаний логін для
    /// подальшої обробки запиту.
    ///
    /// (Contains the pending registration identifier and its associated login for
    /// subsequent request handling.)
    /// </remarks>
    public sealed class UserRegistrationRequestedEvent : DomainEvent
    {
        /// <summary>
        /// Ідентифікатор незавершеної реєстрації, для якої сформовано запит.
        ///
        /// (The identifier of the pending registration for which the request was raised.)
        /// </summary>
        public UserPendingRegistrationId PendingRegistrationId { get; }

        /// <summary>
        /// Логін, пов'язаний із запитаною реєстрацією.
        ///
        /// (The login associated with the requested registration.)
        /// </summary>
        public Login Login { get; }

        /// <summary>
        /// Створює доменну подію запиту реєстрації з ідентифікатором потоку, логіном і
        /// часом події.
        ///
        /// (Creates a registration request domain event with the flow identifier, login,
        /// and event time.)
        /// </summary>
        /// <param name="pendingRegistrationId">
        /// Ідентифікатор незавершеної реєстрації.
        ///
        /// (The pending registration identifier.)
        /// </param>
        /// <param name="login">
        /// Логін запитаної реєстрації.
        ///
        /// (The login of the requested registration.)
        /// </param>
        /// <param name="occurredOn">
        /// Час запиту реєстрації.
        ///
        /// (The registration request time.)
        /// </param>
        internal UserRegistrationRequestedEvent(
            UserPendingRegistrationId pendingRegistrationId,
            Login login,
            DateTimeOffset occurredOn)
            : base(occurredOn)
        {
            PendingRegistrationId = pendingRegistrationId;
            Login = login;
        }
    }
}
