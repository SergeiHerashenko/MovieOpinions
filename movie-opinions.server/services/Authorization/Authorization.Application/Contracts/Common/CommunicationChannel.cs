namespace Authorization.Application.Contracts.Common
{
    /// <summary>
    /// Визначає канали, доступні в контракті надсилання сповіщень.
    ///
    /// (Defines channels available in the notification request contract.)
    /// </summary>
    public enum CommunicationChannel
    {
        /// <summary>
        /// Електронна пошта.
        ///
        /// (Email.)
        /// </summary>
        Email = 0,

        /// <summary>
        /// Телефонний канал.
        ///
        /// (Phone channel.)
        /// </summary>
        Phone = 1,

        /// <summary>
        /// Надсилання через Telegram.
        ///
        /// (Delivery via Telegram.)
        /// </summary>
        Telegram = 2,

        /// <summary>
        /// Надсилання через Viber.
        ///
        /// (Delivery via Viber.)
        /// </summary>
        Viber = 3
    }
}
