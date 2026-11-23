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
    }
}
