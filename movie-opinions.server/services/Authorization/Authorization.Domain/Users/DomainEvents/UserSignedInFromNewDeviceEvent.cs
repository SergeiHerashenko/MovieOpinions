using Authorization.Domain.Common.Models;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.DevicesInfo;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.IpAddresses;
using Authorization.Domain.Users.ValueObjects;

namespace Authorization.Domain.Users.DomainEvents
{
    /// <summary>
    /// Доменна подія, що фіксує успішний вхід користувача
    /// з пристрою, який система визначила як новий.
    ///
    /// (Domain event indicating that the user successfully signed in
    /// from a device identified by the system as new.)
    /// </summary>
    public sealed class UserSignedInFromNewDeviceEvent : DomainEvent
    {
        /// <summary>
        /// Ідентифікатор користувача, до якого належать дані.
        ///
        /// (The identifier of the user to whom the data belongs.)
        /// </summary>
        public UserId UserId { get; }

        /// <summary>
        /// Доменний логін користувача, зафіксований у події.
        ///
        /// (The user domain login recorded in the event.)
        /// </summary>
        public Login Login { get; }

        /// <summary>
        /// Дані пристрою, з якого зафіксовано новий вхід.
        ///
        /// (The device information recorded for the new sign-in.)
        /// </summary>
        public DeviceInfo DeviceInfo { get; }

        /// <summary>
        /// IP-адреса клієнта під час зафіксованого входу.
        ///
        /// (The client IP address at the time of the recorded sign-in.)
        /// </summary>
        public IpAddress IpAddress { get; }

        /// <summary>
        /// Створює подію успішного входу користувача
        /// з пристрою, який система визначила як новий.
        ///
        /// (Creates an event representing a successful user login
        /// from a device identified by the system as new.)
        /// </summary>
        /// <param name="userId">
        /// Ідентифікатор користувача, який виконав вхід.
        ///
        /// (Identifier of the user who signed in.)
        /// </param>
        /// <param name="login">
        /// Логін користувача.
        ///
        /// (The user login.)
        /// </param>
        /// <param name="deviceInfo">
        /// Інформація про пристрій, з якого виконано вхід.
        ///
        /// (Information about the device used to sign in.)
        /// </param>
        /// <param name="ipAddress">
        /// IP-адреса, з якої виконано вхід.
        ///
        /// (The IP address from which the user signed in.)
        /// </param>
        /// <param name="occurredOn">
        /// Час успішного входу.
        ///
        /// (The successful login time.)
        /// </param>
        public UserSignedInFromNewDeviceEvent(
            UserId userId,
            Login login,
            DeviceInfo deviceInfo,
            IpAddress ipAddress,
            DateTimeOffset occurredOn)
            : base(occurredOn)
        {
            UserId = userId;
            Login = login;
            DeviceInfo = deviceInfo;
            IpAddress = ipAddress;
        }
    }
}
