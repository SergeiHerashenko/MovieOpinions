namespace Authorization.Application.Contracts.Notifications
{
    /// <summary>
    /// Визначає призначення сповіщення в інтеграційному контракті.
    ///
    /// (Defines the notification purpose in the integration contract.)
    /// </summary>
    public enum NotificationType
    {
        /// <summary>
        /// Сповіщення для підтвердження початку реєстрації.
        ///
        /// (Notification for confirming registration start.)
        /// </summary>
        StartRegistration = 0,

        ConfirmRegistration = 1,
    }
}
