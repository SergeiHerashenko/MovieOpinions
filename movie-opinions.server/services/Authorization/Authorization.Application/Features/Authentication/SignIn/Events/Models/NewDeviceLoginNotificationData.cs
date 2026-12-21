namespace Authorization.Application.Features.Authentication.SignIn.Events.Models
{
    /// <summary>
    /// Містить дані сповіщення про вхід із нового пристрою.
    ///
    /// (Contains sign-in notification data for a new device.)
    /// </summary>
    public sealed class NewDeviceLoginNotificationData
    {
        /// <summary>
        /// Текстове значення IP-адреси.
        ///
        /// (The IP address string.)
        /// </summary>
        public string IpAddress { get; }

        /// <summary>
        /// Текстовий тип пристрою.
        ///
        /// (The textual device type.)
        /// </summary>
        public string DeviceType { get; }

        /// <summary>
        /// Операційна система пристрою.
        ///
        /// (The device operating system.)
        /// </summary>
        public string OperatingSystem { get; }

        /// <summary>
        /// Браузер пристрою.
        ///
        /// (The device browser.)
        /// </summary>
        public string Browser { get; }

        /// <summary>
        /// Модель пристрою.
        ///
        /// (The device model.)
        /// </summary>
        public string DeviceModel { get; }

        /// <summary>
        /// Час доменної події входу.
        ///
        /// (The sign-in domain event time.)
        /// </summary>
        public DateTimeOffset OccurredOn { get; }

        /// <summary>
        /// Зберігає клієнтські дані та час входу.
        ///
        /// (Stores client details and the sign-in time.)
        /// </summary>
        /// <param name="ipAddress">
        /// Текстове значення IP-адреси.
        ///
        /// (The IP address string.)
        /// </param>
        /// <param name="deviceType">
        /// Текстовий тип пристрою.
        ///
        /// (The textual device type.)
        /// </param>
        /// <param name="operatingSystem">
        /// Операційна система пристрою.
        ///
        /// (The device operating system.)
        /// </param>
        /// <param name="browser">
        /// Браузер пристрою.
        ///
        /// (The device browser.)
        /// </param>
        /// <param name="deviceModel">
        /// Модель пристрою.
        ///
        /// (The device model.)
        /// </param>
        /// <param name="occurredOn">
        /// Час доменної події входу.
        ///
        /// (The sign-in domain event time.)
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
