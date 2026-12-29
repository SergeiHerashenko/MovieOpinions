namespace Authorization.Application.Common.RateLimiting
{
    /// <summary>
    /// Визначає типи прикладних дій, для яких може застосовуватися обмеження частоти.
    ///
    /// (Defines application actions that can be rate-limited.)
    /// </summary>
    public enum RateLimitAction
    {
        /// <summary>
        /// Початок реєстрації.
        ///
        /// (Registration start.)
        /// </summary>
        StartRegistration = 0,

        /// <summary>
        /// Повторне надсилання підтвердження реєстрації.
        ///
        /// (Resending registration confirmation.)
        /// </summary>
        ResendRegistrationConfirmation = 1,

        /// <summary>
        /// Підтвердження реєстрації.
        ///
        /// (Registration confirmation.)
        /// </summary>
        ConfirmRegistration = 2,

        /// <summary>
        /// Вхід користувача.
        ///
        /// (User sign-in.)
        /// </summary>
        SignIn = 3,

        /// <summary>
        /// Оновлення refresh-токена.
        ///
        /// (Refresh token renewal.)
        /// </summary>
        UpdatedRefrehToken = 4,

        /// <summary>
        /// Початок відновлення пароля користувача.
        ///
        /// (User password reset initiation.)
        /// </summary>
        RequestResetPassword = 5,

        /// <summary>
        /// Повторне надсилання сповіщення для наявного запиту на відновлення пароля.
        ///
        /// (Resending a notification for an existing password reset request.)
        /// </summary>
        ResendRequestResetPassword = 6,

        /// <summary>
        /// Підтвердження запиту на відновлення пароля шляхом перевірки коду.
        ///
        /// (Password reset request confirmation through code verification.)
        /// </summary>
        ConfirmResetPasswordRequest = 7,

        /// <summary>
        /// Завершення відновлення пароля за секретним токеном та ідентифікатором запиту.
        ///
        /// (Password reset completion using the secret token and request identifier.)
        /// </summary>
        CompletePasswordReset = 8,
    }
}
