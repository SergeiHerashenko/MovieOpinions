using Authorization.Application.Services.Orchestration;

namespace Authorization.Application.Abstractions.Orchestrator
{
    /// <summary>
    /// Координує виконання зовнішніх кроків і компенсацію раніше успішних кроків.
    ///
    /// (Coordinates external steps and compensation of previously successful steps.)
    /// </summary>
    public interface IOrchestrator<TContext>
    {
        /// <summary>
        /// Виконує інтеграційні кроки та повертає підсумок виконання й компенсації.
        ///
        /// (Runs integration steps and returns their execution and compensation outcome.)
        /// </summary>
        /// <returns>
        /// Успіх, відмова з успішною компенсацією або стан, що потребує окремого відновлення.
        ///
        /// (Success, failure with successful compensation, or an outcome requiring separate recovery.)
        /// </returns>
        Task<OrchestrationResult> RunIntegrationsAsync(
            TContext context,
            CancellationToken cancellationToken = default);
    }
}
