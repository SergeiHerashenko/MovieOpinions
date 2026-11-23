using Authorization.Domain.Results;

namespace Authorization.Application.Abstractions.Orchestrator
{
    /// <summary>
    /// Описує один крок інтеграції та операцію компенсації його результату.
    ///
    /// (Describes an integration step and an operation that compensates its result.)
    /// </summary>
    public interface IOrchestratorStep<TContext>
    {
        /// <summary>
        /// Порядок виконання кроку; менші значення виконуються раніше.
        ///
        /// (The execution order; lower values run first.)
        /// </summary>
        int Order { get; }

        /// <summary>
        /// Виконує дію кроку з даними спільного контексту.
        ///
        /// (Executes the step using the shared context.)
        /// </summary>
        Task<Result> ExecuteAsync(
            TContext context,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Виконує компенсацію раніше успішного кроку та повертає її результат.
        ///
        /// (Compensates a previously successful step and returns the compensation result.)
        /// </summary>
        Task<Result> RollbackAsync(
            TContext context,
            CancellationToken cancellationToken = default);
    }
}
