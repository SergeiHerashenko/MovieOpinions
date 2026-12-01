namespace Authorization.Domain.UsersPendingRegistration.Enums
{
    /// <summary>
    /// Визначає стани життєвого циклу незавершеної реєстрації.
    ///
    /// (Defines the lifecycle states of a pending registration.)
    /// </summary>
    /// <remarks>
    /// Статус і строк чинності перевіряються окремо. Спливання часу саме по собі не
    /// змінює збережений статус.
    ///
    /// (Status and lifetime are checked separately. The passage of time does not
    /// automatically change the stored status.)
    /// </remarks>
    public enum PendingRegistrationStatus
    {
        /// <summary>
        /// Реєстрація очікує підтвердження користувача. Чинність строку визначається
        /// окремою перевіркою.
        ///
        /// (The registration awaits user confirmation. Its lifetime validity is
        /// determined by a separate check.)
        /// </summary>
        Active = 0,

        /// <summary>
        /// Виконується фінальна обробка реєстрації. Потік може бути завершений або
        /// повернений до Active після компенсації.
        ///
        /// (Final registration processing is in progress. The flow can be completed or
        /// returned to Active after compensation.)
        /// </summary>
        Processing = 1,

        /// <summary>
        /// Реєстрацію успішно завершено. Метод Complete фіксує цей стан об'єкта та зміну
        /// для видалення його запису.
        ///
        /// (Registration has completed successfully. Complete records this object state
        /// and a change to delete its record.)
        /// </summary>
        Completed = 2,

        /// <summary>
        /// Реєстрацію позначено простроченою. Під час завершення за строком або заміни
        /// формується зміна видалення старого запису.
        ///
        /// (The registration has been marked expired. Expiration or replacement records a
        /// change to delete the old record.)
        /// </summary>
        Expired = 3,
    }
}
