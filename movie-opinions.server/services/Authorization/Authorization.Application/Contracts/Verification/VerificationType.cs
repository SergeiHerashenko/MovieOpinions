namespace Authorization.Application.Contracts.Verification
{
    /// <summary>
    /// Визначає призначення перевірки коду.
    ///
    /// (Defines the code verification purpose.)
    /// </summary>
    public enum VerificationType
    {
        /// <summary>
        /// Перевірка коду підтвердження реєстрації.
        ///
        /// (Registration confirmation code verification.)
        /// </summary>
        ConfirmRegistration = 0,

        /// <summary>
        /// Перевірка коду підтвердження запиту на відновлення пароля.
        ///
        /// (Code verification for password reset request confirmation.)
        /// </summary>
        ConfirmResetPassword = 1,
    }
}
