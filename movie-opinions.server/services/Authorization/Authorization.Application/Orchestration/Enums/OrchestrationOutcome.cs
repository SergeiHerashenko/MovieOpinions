namespace Authorization.Application.Orchestration.Enums
{
    /// <summary>
    /// Визначає підсумковий результат виконання зовнішніх інтеграцій.
    ///
    /// (Defines the final outcome of external integration execution.)
    /// </summary>
    public enum OrchestrationOutcome
    {
        /// <summary>
        /// Усі зареєстровані кроки виконано успішно.
        ///
        /// (All registered steps completed successfully.)
        /// </summary>
        Succeeded = 0,

        /// <summary>
        /// Отримано підтверджену відмову; усі попередні успішні кроки компенсовано.
        ///
        /// (A confirmed failure occurred; all previously successful steps were compensated.)
        /// </summary>
        FailedAndCompensated = 1,

        /// <summary>
        /// Результат інтеграції невідомий або компенсацію не підтверджено.
        ///
        /// (An integration outcome is unknown or compensation has not been established.)
        /// </summary>
        RecoveryRequired = 2
    }
}
