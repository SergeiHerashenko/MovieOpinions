namespace Authorization.Application.Services.Orchestration.Enums
{
    /// <summary>
    /// Визначає підсумок виконання інтеграцій і компенсації раніше успішних кроків.
    ///
    /// (Identifies the outcome of integration execution and compensation of previously successful steps.)
    /// </summary>
    public enum OrchestrationOutcome
    {
        /// <summary>
        /// Усі інтеграційні кроки завершилися успішно.
        ///
        /// (All integration steps completed successfully.)
        /// </summary>
        Succeeded = 0,

        /// <summary>
        /// Крок повернув відмову, а компенсації попередніх успішних кроків завершилися без помилок.
        ///
        /// (A step returned failure, and compensation of previously successful steps completed without errors.)
        /// </summary>
        FailedAndCompensated = 1,

        /// <summary>
        /// Сценарій потребує окремого відновлення перед безпечним повторенням.
        ///
        /// (The workflow requires separate recovery before it can be safely retried.)
        /// </summary>
        RecoveryRequired = 2
    }
}
