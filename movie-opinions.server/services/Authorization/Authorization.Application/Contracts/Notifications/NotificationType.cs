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

        /// <summary>
        /// Сповіщення про успішне завершення реєстрації користувача.
        ///
        /// (Notification of successful user registration.)
        /// </summary>
        ConfirmRegistration = 1,

        NewDeviceSignIn = 2,

        RestrictionSessionCreated = 3,

        RestrictionSessionCompleted = 4,

        AccountDeletionFinalized = 5,
    }
}
