namespace Authorization.Application.Features.Authentication.SignIn.Events.Models
{
    public sealed class NewDeviceLoginNotificationData
    {
        public string IpAddress { get; }

        public string DeviceType { get; }

        public string OperatingSystem { get; }

        public string Browser { get; }

        public string DeviceModel { get; }

        public DateTimeOffset OccurredOn { get; }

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
