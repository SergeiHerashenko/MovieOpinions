using Authorization.Application.Common.Errors;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Application.Orchestration.Errors
{
    /// <summary>
    /// Містить фабрики помилок виконання та компенсації зовнішніх інтеграцій.
    ///
    /// (Contains error factories for external integration execution and compensation.)
    /// </summary>
    public static class OrchestratorErrors
    {
        /// <summary>
        /// Створює помилку невдалої спроби компенсації кроку.
        ///
        /// (Creates the error for a failed step compensation attempt.)
        /// </summary>
        /// <typeparam name="TType">
        /// Тип, у контексті якого виникла помилка.
        ///
        /// (The type in whose context the error occurred.)
        /// </typeparam>
        /// <returns>
        /// Типізована помилка сценарію.
        ///
        /// (The typed workflow error.)
        /// </returns>
        public static Error CompensationError<TType>()
            => new(
                ApplicationErrorCodes.Orchestrator.CompensationError,
                $"Orchestration compensation failed for type '{typeof(TType).Name}'. " +
                "The workflow requires recovery.",
                ErrorType.Conflict
            );

        /// <summary>
        /// Створює помилку невідомого результату зовнішньої операції.
        ///
        /// (Creates the error for an unknown external operation outcome.)
        /// </summary>
        /// <typeparam name="TType">
        /// Тип, у контексті якого виникла помилка.
        ///
        /// (The type in whose context the error occurred.)
        /// </typeparam>
        /// <returns>
        /// Типізована помилка сценарію.
        ///
        /// (The typed workflow error.)
        /// </returns>
        public static Error IntegrationOutcomeUnknown<TType>()
            => new(
                ApplicationErrorCodes.Orchestrator.IntegrationOutcomeUnknown,
                "The outcome of an external operation could not be determined. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Conflict
            );
    }
}
