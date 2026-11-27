namespace Authorization.Application.Features.Authentication.SignIn.Events.Models
{
    /// <summary>
    /// Містить IP-адресу, дані пристрою та час події для сповіщення про новий пристрій.
    ///
    /// (Contains the IP address, device data, and event time for a new-device sign-in notification.)
    /// </summary>
    public sealed class NewDeviceLoginNotificationData
    {
        /// <summary>
        /// IP-адреса клієнта, зафіксована у події входу.
        ///
        /// (The client IP address recorded in the sign-in event.)
        /// </summary>
        public string IpAddress { get; }

        /// <summary>
        /// Текстове позначення типу пристрою.
        ///
        /// (The textual representation of the device type.)
        /// </summary>
        public string DeviceType { get; }

        /// <summary>
        /// Назва операційної системи пристрою.
        ///
        /// (The device operating-system name.)
        /// </summary>
        public string OperatingSystem { get; }

        /// <summary>
        /// Відомості про браузер пристрою.
        ///
        /// (The device browser information.)
        /// </summary>
        public string Browser { get; }

        /// <summary>
        /// Відомості про модель пристрою.
        ///
        /// (The device model information.)
        /// </summary>
        public string DeviceModel { get; }

        /// <summary>
        /// Час виникнення доменної події входу.
        ///
        /// (The time when the sign-in domain event occurred.)
        /// </summary>
        public DateTimeOffset OccurredOn { get; }

        /// <summary>
        /// Зберігає передані дані клієнта й час події входу.
        ///
        /// (Stores the supplied client data and sign-in event time.)
        /// </summary>
        /// <param name="ipAddress">
        /// Текстове значення IP-адреси клієнта.
        ///
        /// (The client IP address as a string.)
        /// </param>
        /// <param name="deviceType">
        /// Текстове позначення типу пристрою.
        ///
        /// (The textual device-type representation.)
        /// </param>
        /// <param name="operatingSystem">
        /// Відомості про операційну систему.
        ///
        /// (The operating-system information.)
        /// </param>
        /// <param name="browser">
        /// Відомості про браузер.
        ///
        /// (The browser information.)
        /// </param>
        /// <param name="deviceModel">
        /// Відомості про модель пристрою.
        ///
        /// (The device model information.)
        /// </param>
        /// <param name="occurredOn">
        /// Час виникнення події входу.
        ///
        /// (The time when the sign-in event occurred.)
        /// </param>
        public NewDeviceLoginNotificationData(
            string ipAddress,
            string deviceType,
            string operatingSystem,
            string browser,
            string deviceModel,
            DateTimeOffset occurredOn)
        {
            IpAddress = ipAddress;
            DeviceType = deviceType;
            OperatingSystem = operatingSystem;
            Browser = browser;
            DeviceModel = deviceModel;
            OccurredOn = occurredOn;
        }
    }
}
