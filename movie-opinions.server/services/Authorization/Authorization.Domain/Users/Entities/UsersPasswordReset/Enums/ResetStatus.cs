namespace Authorization.Domain.Users.Entities.UsersPasswordReset.Enums
{
    /// <summary>
    /// Статус життєвого циклу запису скидання пароля користувача.
    ///
    /// (Lifecycle status of a user password reset record.)
    /// </summary>
    public enum ResetStatus
    {
        /// <summary>
        /// Запис має активний статус і може бути оброблений за умови дотримання часових
        /// правил.
        ///
        /// (The record has an active status and can be processed when its timing rules
        /// are satisfied.)
        /// </summary>
        Active = 0,

        /// <summary>
        /// Запис позначений як підтверджений; час переходу збережений у ConfirmationTime.
        ///
        /// (The record has been marked confirmed; the transition timestamp is stored in
        /// ConfirmationTime.)
        /// </summary>
        Confirmed = 1,

        /// <summary>
        /// Запис скасовано; час переходу збережений у CancelledTime.
        ///
        /// (The record has been cancelled; the transition timestamp is stored in
        /// CancelledTime.)
        /// </summary>
        Cancelled = 2,

        /// <summary>
        /// Запис явно позначений простроченим; час переходу збережений у ExpiredAt.
        ///
        /// (The record has explicitly been marked expired; the transition timestamp is
        /// stored in ExpiredAt.)
        /// </summary>
        Expired = 3
    }
}
