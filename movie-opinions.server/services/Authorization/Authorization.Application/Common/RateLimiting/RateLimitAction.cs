namespace Authorization.Application.Common.RateLimiting
{
    /// <summary>
    /// Визначає дію, для якої перевіряється обмеження частоти запитів.
    ///
    /// (Identifies the action subject to request-rate limits.)
    /// </summary>
    public enum RateLimitAction
    {
        /// <summary>
        /// Початок реєстрації.
        ///
        /// (Starting registration.)
        /// </summary>
        StartRegistration = 0,

        /// <summary>
        /// Повторне надсилання підтвердження незавершеної реєстрації.
        ///
        /// (Resending confirmation for a pending registration.)
        /// </summary>
        ResendRegistrationConfirmation = 1,

        /// <summary>
        /// Спроба підтвердження реєстрації за токеном потоку та перевірочним значенням.
        ///
        /// (An attempt to confirm registration using a flow token and verification value.)
        /// </summary>
        ConfirmRegistration = 2,

        /// <summary>
        /// Спроба входу користувача за логіном і паролем.
        ///
        /// (A user sign-in attempt using a login and password.)
        /// </summary>
        SignIn = 3,

        UpdatedRefrehToken = 4,
    }
}
