using Authorization.Domain.Common.Results;

namespace Authorization.Application.Abstractions.Orchestrator
{
    /// <summary>
    /// Визначає окремий крок зовнішньої інтеграції та його компенсацію.
    ///
    /// (Defines an external integration step and its compensation.)
    /// </summary>
    /// <typeparam name="TContext">
    /// Тип контексту оркестрованого сценарію.
    ///
    /// (The orchestrated workflow context type.)
    /// </typeparam>
    public interface IOrchestratorStep<TContext>
    {
        /// <summary>
        /// Визначає позицію кроку в прямому порядку виконання.
        ///
        /// (Gets the step position in forward execution order.)
        /// </summary>
        int Order { get; }

        /// <summary>
        /// Виконує зовнішню операцію для переданого контексту.
        ///
        /// (Executes the external operation for the supplied context.)
        /// </summary>
        /// <param name="context">
        /// Контекст виконання сценарію.
        ///
        /// (The workflow execution context.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Підтверджений успіх або підтверджена відмова без побічних ефектів кроку.
        ///
        /// (Confirmed success or confirmed rejection without step side effects.)
        /// </returns>
        /// <remarks>
        /// Невідомий наслідок зовнішнього виклику повідомляється винятком IntegrationOutcomeUnknownException.
        ///
        /// (An unknown external call outcome is reported through IntegrationOutcomeUnknownException.)
        /// </remarks>
        Task<Result> ExecuteAsync(TContext context, CancellationToken cancellationToken = default);

        /// <summary>
        /// Компенсує раніше успішно виконаний крок.
        ///
        /// (Compensates a previously successful step.)
        /// </summary>
        /// <param name="context">
        /// Контекст виконання сценарію.
        ///
        /// (The workflow execution context.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Підтверджений успіх компенсації або її очікувані помилки.
        ///
        /// (Confirmed compensation success or its expected errors.)
        /// </returns>
        Task<Result> RollbackAsync(TContext context, CancellationToken cancellationToken = default);
    }
}
