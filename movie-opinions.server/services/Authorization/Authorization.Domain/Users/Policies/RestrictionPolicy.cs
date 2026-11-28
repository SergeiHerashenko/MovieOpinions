namespace Authorization.Domain.Users.Policies
{
    /// <summary>
    /// Визначає параметри системного блокування користувача
    /// через надмірну кількість невдалих спроб входу.
    ///
    /// (Defines the parameters of a user ban applied by the system
    /// after too many failed login attempts.)
    /// </summary>
    public static class RestrictionPolicy
    {
        /// <summary>
        /// Назва системного обмеження за невдалі спроби перевірки пароля.
        ///
        /// (The system restriction name for failed password-verification attempts.)
        /// </summary>
        public const string FailedLoginBanName = "System lock";

        /// <summary>
        /// Тривалість системного бану за невдалі спроби в хвилинах.
        ///
        /// (The duration in minutes of the system ban for failed attempts.)
        /// </summary>
        public const int FailedLoginBanDurationMinutes = 10;

        /// <summary>
        /// Позначення системи як джерела накладеного бану.
        ///
        /// (The label identifying the system as the source of the ban.)
        /// </summary>
        public const string FailedLoginBanRestrictedBy = "System";

        /// <summary>
        /// Пояснення причини автоматичного бану за невдалі спроби.
        ///
        /// (The reason for the automatic ban caused by failed attempts.)
        /// </summary>
        public const string FailedLoginBanReason = "Too many failed login attempts";
    }
}
