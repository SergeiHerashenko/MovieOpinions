using Authorization.Application.Orchestration;

namespace Authorization.Application.Abstractions.Orchestrator
{
    /// <summary>
    /// Визначає запуск упорядкованих зовнішніх інтеграцій для прикладного сценарію.
    ///
    /// (Defines execution of ordered external integrations for an application workflow.)
    /// </summary>
    /// <typeparam name="TContext">
    /// Тип контексту оркестрованого сценарію.
    ///
    /// (The orchestrated workflow context type.)
    /// </typeparam>
    public interface IOrchestrator<TContext>
    {
        /// <summary>
        /// Виконує інтеграції та визначає наслідок їх виконання або компенсації.
        ///
        /// (Executes integrations and determines their execution or compensation outcome.)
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
        /// Результат оркестрації з ознакою успіху, компенсації або потреби відновлення.
        ///
        /// (The orchestration outcome indicating success, compensation, or required recovery.)
        /// </returns>
        /// <remarks>
        /// Потреба відновлення не означає, що стан зовнішніх сервісів уже встановлено або виправлено.
        ///
        /// (Required recovery does not mean that external
        /// service state has already been established or repaired.)
        /// </remarks>
        Task<OrchestrationResult> RunIntegrationsAsync(
            TContext context,
            CancellationToken cancellationToken = default);
    }
}
