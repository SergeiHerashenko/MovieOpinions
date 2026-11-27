namespace Authorization.Application.Contracts.Notifications
{
    /// <summary>
    /// Визначає тип повідомлення в контракті із сервісом повідомлень.
    ///
    /// (Identifies the notification type in the notification service contract.)
    /// </summary>
    public enum NotificationType
    {
        /// <summary>
        /// Повідомлення для підтвердження реєстрації.
        ///
        /// (A message for confirming registration.)
        /// </summary>
        StartRegistration = 0,

        /// <summary>
        /// Вітальне повідомлення після успішного підтвердження реєстрації.
        ///
        /// (A welcome notification following successful registration confirmation.)
        /// </summary>
        ConfirmRegistration = 1,

        /// <summary>
        /// Сповіщення про вхід із нового поєднання пристрою та IP-адреси.
        ///
        /// (A notification about a sign-in from a new device and IP-address combination.)
        /// </summary>
        NewDeviceSignIn = 2,

        /// <summary>
        /// Сповіщення про створення сесії обмежень користувача.
        ///
        /// (A notification about a newly created user restriction session.)
        /// </summary>
        RestrictionSessionCreated = 3,

        /// <summary>
        /// Сповіщення про завершення сесії обмежень користувача.
        ///
        /// (A notification about a completed user restriction session.)
        /// </summary>
        RestrictionSessionCompleted = 4,

        /// <summary>
        /// Сповіщення про остаточне завершення видалення облікового запису.
        ///
        /// (A notification about account deletion being finalized.)
        /// </summary>
        AccountDeletionFinalized = 5,
    }
}
