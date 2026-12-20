using Authorization.Application.Orchestration.Enums;
using Authorization.Domain.Common.Errors;

namespace Authorization.Application.Orchestration
{
    /// <summary>
    /// Містить підсумок виконання оркестрації та окремі колекції помилок виконання й компенсації.
    ///
    /// (Contains the orchestration outcome and separate execution and compensation error collections.)
    /// </summary>
    public sealed class OrchestrationResult
    {
        /// <summary>
        /// Ознака успішного виконання всіх кроків.
        ///
        /// (Indicates successful completion of all steps.)
        /// </summary>
        public bool IsSuccess => Outcome == OrchestrationOutcome.Succeeded;

        /// <summary>
        /// Ознака результату, відмінного від успішного виконання.
        ///
        /// (Indicates an outcome other than success.)
        /// </summary>
        public bool IsFailure => !IsSuccess;

        /// <summary>
        /// Підсумковий стан виконання інтеграцій.
        ///
        /// (The final integration execution outcome.)
        /// </summary>
        public OrchestrationOutcome Outcome { get; }

        /// <summary>
        /// Помилки прямого виконання або невідомого результату операції.
        ///
        /// (Errors from forward execution or an unknown operation outcome.)
        /// </summary>
        public IReadOnlyCollection<Error> ExecutionErrors { get; }

        /// <summary>
        /// Помилки спроб компенсації; порожня колекція не означає, що компенсація виконувалась.
        ///
        /// (Compensation attempt errors; an empty collection does not mean compensation was attempted.)
        /// </summary>
        public IReadOnlyCollection<Error> CompensationErrors { get; }

        /// <summary>
        /// Ініціалізує підсумковий стан та колекції помилок.
        ///
        /// (Initializes the outcome and error collections.)
        /// </summary>
        /// <param name="outcome">
        /// Підсумковий стан виконання інтеграцій.
        ///
        /// (The final integration execution outcome.)
        /// </param>
        /// <param name="executionErrors">
        /// Помилки виконання або невідомого результату інтеграцій.
        ///
        /// (The execution or unknown-integration-outcome errors.)
        /// </param>
        /// <param name="compensationErrors">
        /// Помилки спроб компенсації.
        ///
        /// (The compensation attempt errors.)
        /// </param>
        private OrchestrationResult(
            OrchestrationOutcome outcome,
            IReadOnlyCollection<Error> executionErrors,
            IReadOnlyCollection<Error> compensationErrors)
        {
            Outcome = outcome;
            ExecutionErrors = executionErrors;
            CompensationErrors = compensationErrors;
        }

        /// <summary>
        /// Створює результат успішного виконання інтеграцій без помилок.
        ///
        /// (Creates a successful integration execution result with no errors.)
        /// </summary>
        /// <returns>
        /// Результат Succeeded.
        ///
        /// (The Succeeded result.)
        /// </returns>
        public static OrchestrationResult Success()
        {
            return new OrchestrationResult(OrchestrationOutcome.Succeeded, Array.Empty<Error>(), Array.Empty<Error>());
        }

        /// <summary>
        /// Створює результат підтвердженої відмови з успішною компенсацією попередніх кроків.
        ///
        /// (Creates a confirmed-failure result with successful compensation of previous steps.)
        /// </summary>
        /// <param name="executionErrors">
        /// Помилки виконання або невідомого результату інтеграцій.
        ///
        /// (The execution or unknown-integration-outcome errors.)
        /// </param>
        /// <returns>
        /// Результат FailedAndCompensated.
        ///
        /// (The FailedAndCompensated result.)
        /// </returns>
        public static OrchestrationResult FailedAndCompensated(IReadOnlyCollection<Error> executionErrors)
        {
            return new OrchestrationResult(
                OrchestrationOutcome.FailedAndCompensated,
                executionErrors,
                Array.Empty<Error>()
            );
        }

        /// <summary>
        /// Створює результат, який потребує перевірки та відновлення стану інтеграцій.
        ///
        /// (Creates a result requiring integration state inspection and recovery.)
        /// </summary>
        /// <param name="executionErrors">
        /// Помилки виконання або невідомого результату інтеграцій.
        ///
        /// (The execution or unknown-integration-outcome errors.)
        /// </param>
        /// <param name="compensationErrors">
        /// Помилки спроб компенсації.
        ///
        /// (The compensation attempt errors.)
        /// </param>
        /// <returns>
        /// Результат RecoveryRequired.
        ///
        /// (The RecoveryRequired result.)
        /// </returns>
        /// <remarks>
        /// Список помилок компенсації може бути порожнім, якщо результат
        /// прямої операції невідомий і компенсацію не запускали.
        ///
        /// (Compensation errors may be empty if the forward operation
        /// outcome is unknown and compensation was not attempted.)
        /// </remarks>
        public static OrchestrationResult RecoveryRequired(
            IReadOnlyCollection<Error> executionErrors,
            IReadOnlyCollection<Error> compensationErrors)
        {
            return new OrchestrationResult(
                OrchestrationOutcome.RecoveryRequired,
                executionErrors,
                compensationErrors
            );
        }
    }
}
