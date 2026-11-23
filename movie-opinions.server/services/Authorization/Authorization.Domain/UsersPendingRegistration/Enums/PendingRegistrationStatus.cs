namespace Authorization.Domain.UsersPendingRegistration.Enums
{
    /// <summary>
    /// Стан обробки реєстрації; строк дії потоку перевіряється окремо.
    ///
    /// (The registration processing state; flow expiration is checked separately.)
    /// </summary>
    public enum PendingRegistrationStatus
    {
        /// <summary>
        /// Реєстрація очікує початку підтвердження.
        ///
        /// (The registration is awaiting confirmation processing.)
        /// </summary>  
        Active = 0,

        /// <summary>
        /// Підтвердження реєстрації виконується.
        ///
        /// (Registration confirmation is in progress.)
        /// </summary>
        Processing = 1,

        /// <summary>
        /// Реєстрацію успішно підтверджено.
        ///
        /// (The registration has been successfully confirmed.)
        /// </summary>
        Completed = 2,
    }
}
