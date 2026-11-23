namespace Authorization.Application.Contracts.Common
{
    /// <summary>
    /// Визначає канал зв’язку в контрактах взаємодії із сусідніми сервісами.
    ///
    /// (Identifies the communication channel in contracts with other services.)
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
        /// Телефонний канал зв’язку.
        ///
        /// (Phone communication.)
        /// </summary>
        Phone = 1,

        /// <summary>
        /// Канал Telegram.
        ///
        /// (The Telegram channel.)
        /// </summary>
        Telegram = 2,

        /// <summary>
        /// Канал Viber.
        ///
        /// (The Viber channel.)
        /// </summary>
        Viber = 3
    }
}
