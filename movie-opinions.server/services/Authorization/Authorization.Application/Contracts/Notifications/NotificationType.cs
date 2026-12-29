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

        /// <summary>
        /// Сповіщення про вхід із нового пристрою.
        ///
        /// (Notification of sign-in from a new device.)
        /// </summary>
        NewDeviceSignIn = 2,

        /// <summary>
        /// Сповіщення про створення сесії обмежень.
        ///
        /// (Notification of restriction-session creation.)
        /// </summary>
        RestrictionSessionCreated = 3,

        /// <summary>
        /// Сповіщення про завершення сесії обмежень.
        ///
        /// (Notification of restriction-session completion.)
        /// </summary>
        RestrictionSessionCompleted = 4,

        /// <summary>
        /// Сповіщення про остаточне видалення акаунту.
        ///
        /// (Notification of permanent account deletion.)
        /// </summary>
        AccountDeletionFinalized = 5,

        /// <summary>
        /// Сповіщення про запит на відновлення пароля.
        ///
        /// (Notification of a password reset request.)
        /// </summary>
        RequestResetPassword = 6,

        /// <summary>
        /// Повторне сповіщення про наявний запит на відновлення пароля.
        ///
        /// (A repeated notification of an existing password reset request.)
        /// </summary>
        ResendRequestResetPassword = 7,

        /// <summary>
        /// Сповіщення про успішне завершення відновлення пароля користувача.
        ///
        /// (Notification of successful user password reset completion.)
        /// </summary>
        CompletePasswordReset = 8,
    }
}
