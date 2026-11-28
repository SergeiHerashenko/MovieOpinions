using Authorization.Application.Abstractions.Orchestrator;
using Authorization.Application.Services.Orchestration.Errors;
using Authorization.Domain.Common.Errors;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Services.Orchestration
{
    /// <summary>
    /// Послідовно виконує інтеграційні кроки та компенсує попередні успіхи після поверненої відмови.
    ///
    /// (Executes integration steps sequentially and compensates preceding successes after a returned failure.)
    /// </summary>
    /// <remarks>
    /// Стек успішних кроків зберігається в пам’яті лише під час цього виклику; окрему транзакцію БД оркестратор
    /// не відкриває.
    ///
    /// (The successful-step stack exists in memory only for this invocation; the orchestrator does not open a
    /// database transaction.)
    /// </remarks>
    public sealed class Orchestrator<TContext> : IOrchestrator<TContext>
    {
        private readonly IEnumerable<IOrchestratorStep<TContext>> _step;
        private readonly ILogger<Orchestrator<TContext>> _logger;

        /// <summary>
        /// Приймає кроки й журнал та задає впорядкування кроків за Order.
        ///
        /// (Accepts the steps and logger and defines step ordering by Order.)
        /// </summary>
        public Orchestrator(
            IEnumerable<IOrchestratorStep<TContext>> step,
            ILogger<Orchestrator<TContext>> logger)
        {
            _step = step.OrderBy(s => s.Order);
            _logger = logger;
        }

        /// <summary>
        /// Виконує кроки за зростанням Order; після Result.Failure компенсує кроки, уже додані до стеку успіхів.
        ///
        /// (Runs steps in ascending Order; after Result.Failure, compensates steps already pushed onto the success
        /// stack.)
        /// </summary>
        /// <remarks>
        /// Винятки ExecuteAsync не перетворюються цим методом на OrchestrationResult. Крок, що повернув Failure, до
        /// стеку не додається.
        ///
        /// (Exceptions from ExecuteAsync are not converted into OrchestrationResult by this method. A step
        /// returning Failure is not pushed onto the stack.)
        /// </remarks>
        /// <returns>
        /// Підсумок виконання з урахуванням повернених помилок і результату компенсації.
        ///
        /// (The execution outcome accounting for returned errors and the compensation result.)
        /// </returns>
        public async Task<OrchestrationResult> RunIntegrationsAsync(
            TContext context,
            CancellationToken cancellationToken = default)
        {
            var executeSteps = new Stack<IOrchestratorStep<TContext>>();

            foreach (var step in _step)
            {
                var stepResult = await step.ExecuteAsync(
                    context,
                    cancellationToken
                );

                if (stepResult.IsFailure)
                {
                    _logger.LogWarning(
                        "Orchestration step failed. StepName: {StepName}, ContextType: {ContextType}, " +
                        "CompletedSteps: {CompletedSteps}, ErrorCodes: {ErrorCodes}.",
                        step.GetType().Name,
                        typeof(TContext).Name,
                        executeSteps.Count,
                        string.Join(", ", stepResult.Errors.Select(error => error.Code).Distinct())
                    );

                    var compensationErrors = await RollbackStepsAsync(
                        executeSteps,
                        context,
                        cancellationToken
                    );

                    if (compensationErrors.Count > 0)
                    {
                        return OrchestrationResult.RecoveryRequired(
                            stepResult.Errors,
                            compensationErrors
                        );
                    }

                    return OrchestrationResult.FailedAndCompensated(stepResult.Errors);
                }

                executeSteps.Push(step);
            }

            return OrchestrationResult.Success();
        }

        /// <summary>
        /// Компенсує передані успішні кроки у зворотному порядку та збирає помилки їх компенсації.
        ///
        /// (Compensates the supplied successful steps in reverse order and collects compensation errors.)
        /// </summary>
        /// <remarks>
        /// Під час обробки стек спустошується. Виняток окремої компенсації логується та додається як помилка, після
        /// чого обробка інших кроків триває.
        ///
        /// (The stack is consumed during processing. A compensation exception is logged and recorded as an error,
        /// and processing continues with the remaining steps.)
        /// </remarks>
        /// <returns>
        /// Порожня колекція при відсутності помилок компенсації або всі зібрані помилки.
        ///
        /// (An empty collection when compensation reports no errors, or all collected errors.)
        /// </returns>
        public async Task<IReadOnlyCollection<Error>> RollbackStepsAsync(
            Stack<IOrchestratorStep<TContext>> executedSteps,
            TContext context,
            CancellationToken cancellationToken = default)
        {
            var compensationErrors = new List<Error>();

            while (executedSteps.Count > 0)
            {
                var step = executedSteps.Pop();

                try
                {
                    var rollbackResult = await step.RollbackAsync(
                        context,
                        cancellationToken
                    );

                    if (rollbackResult.IsFailure)
                    {
                        _logger.LogError(
                            "Orchestration compensation failed. StepName: {StepName}, ContextType: {ContextType}, " +
                            "ErrorCodes: {ErrorCodes}.",
                            step.GetType().Name,
                            typeof(TContext).Name,
                            string.Join(", ", rollbackResult.Errors.Select(error => error.Code).Distinct())
                        );

                        compensationErrors.AddRange(rollbackResult.Errors);
                    }
                }
                catch (Exception exception)
                {
                    _logger.LogCritical(
                        exception,
                        "Saga rollback failed at step {StepName} for workflow context {ContextType}!",
                        step.GetType().Name,
                        typeof(TContext).Name
                    );

                    compensationErrors.Add(
                        OrchestratorErrors.CompensationError<Orchestrator<TContext>>()
                    );
                }
            }

            return compensationErrors.AsReadOnly();
        }
    }
}
