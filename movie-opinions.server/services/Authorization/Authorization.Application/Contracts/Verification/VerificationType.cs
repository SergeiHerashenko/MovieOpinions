namespace Authorization.Application.Contracts.Verification
{
    /// <summary>
    /// Визначає призначення коду підтвердження в контракті сервісу перевірки.
    ///
    /// (Identifies the confirmation-code purpose in the verification service contract.)
    /// </summary>
    public enum VerificationType
    {
        /// <summary>
        /// Перевірка коду для підтвердження незавершеної реєстрації.
        ///
        /// (Code verification for confirming a pending registration.)
        /// </summary>
        ConfirmRegistration = 0,
    }
}
