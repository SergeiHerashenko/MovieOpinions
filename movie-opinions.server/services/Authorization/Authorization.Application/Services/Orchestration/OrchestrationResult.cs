using Authorization.Application.Services.Orchestration.Enums;
using Authorization.Domain.Common.Errors;

namespace Authorization.Application.Services.Orchestration
{
    /// <summary>
    /// Містить підсумок оркестрації та окремі помилки виконання й компенсації.
    ///
    /// (Contains the orchestration outcome and separate execution and compensation errors.)
    /// </summary>
    public sealed class OrchestrationResult
    {
        /// <summary>
        /// Вказує, що всі інтеграційні кроки завершилися успішно.
        ///
        /// (Indicates that all integration steps completed successfully.)
        /// </summary>
        public bool IsSuccess => Outcome == OrchestrationOutcome.Succeeded;

        /// <summary>
        /// Вказує на відмову виконання, незалежно від успішності компенсацій.
        ///
        /// (Indicates execution failure, regardless of whether compensation succeeded.)
        /// </summary>
        public bool IsFailure => !IsSuccess;

        /// <summary>
        /// Підсумок виконання та стан компенсації, за яким сценарій визначає подальшу дію.
        ///
        /// (The execution and compensation outcome used by the calling workflow to choose its next action.)
        /// </summary>
        public OrchestrationOutcome Outcome { get; }

        /// <summary>
        /// Помилки кроку, який повернув відмову; при успіху колекція порожня.
        ///
        /// (Errors from the step that returned failure; empty on success.)
        /// </summary>
        public IReadOnlyCollection<Error> ExecutionErrors { get; }

        /// <summary>
        /// Помилки компенсації попередніх успішних кроків; за їх відсутності колекція порожня.
        ///
        /// (Errors from compensating previously successful steps; empty when no compensation errors were reported.)
        /// </summary>
        public IReadOnlyCollection<Error> CompensationErrors { get; }

        /// <summary>
        /// Зберігає підсумок оркестрації та передані колекції помилок виконання й компенсації.
        ///
        /// (Stores the orchestration outcome and the supplied execution and compensation error collections.)
        /// </summary>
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
        /// Формує успішний підсумок із порожніми колекціями помилок.
        ///
        /// (Builds a successful outcome with empty error collections.)
        /// </summary>
        public static OrchestrationResult Success()
        {
            return new OrchestrationResult(
                OrchestrationOutcome.Succeeded,
                Array.Empty<Error>(),
                Array.Empty<Error>()
            );
        }

        /// <summary>
        /// Формує відмову виконання з помилками кроку та успішною компенсацією попередніх кроків.
        ///
        /// (Builds an execution failure with the step errors and successful compensation of preceding steps.)
        /// </summary>
        public static OrchestrationResult FailedAndCompensated(IReadOnlyCollection<Error> executionErrors)
        {
            return new OrchestrationResult(
                OrchestrationOutcome.FailedAndCompensated,
                executionErrors,
                Array.Empty<Error>()
            );
        }

        /// <summary>
        /// Формує результат, що потребує окремого відновлення, з помилками виконання та компенсації.
        ///
        /// (Builds an outcome requiring separate recovery, carrying execution and compensation errors.)
        /// </summary>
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
