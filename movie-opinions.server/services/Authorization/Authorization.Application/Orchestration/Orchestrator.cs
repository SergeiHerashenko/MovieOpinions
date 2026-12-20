using Authorization.Application.Abstractions.Orchestrator;
using Authorization.Application.Common.Exceptions.Integration;
using Authorization.Application.Orchestration.Errors;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Results;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Orchestration
{
    public sealed class Orchestrator<TContext> : IOrchestrator<TContext>
    {
        private static readonly TimeSpan CompensationTimeout = TimeSpan.FromSeconds(15);

        private readonly IEnumerable<IOrchestratorStep<TContext>> _step;
        private readonly ILogger<Orchestrator<TContext>> _logger;

        public Orchestrator(
            IEnumerable<IOrchestratorStep<TContext>> step,
            ILogger<Orchestrator<TContext>> logger)
        {
            _step = step.OrderBy(s => s.Order);
            _logger = logger;
        }

        public async Task<OrchestrationResult> RunIntegrationsAsync(
            TContext context,
            CancellationToken cancellationToken = default)
        {
            var executeSteps = new Stack<IOrchestratorStep<TContext>>();

            foreach (var step in _step)
            {
                Result stepResult;

                try
                {
                    stepResult = await step.ExecuteAsync(context, cancellationToken);
                }
                catch (IntegrationOutcomeUnknownException exception)
                {
                    _logger.LogCritical(
                        exception,
                        "Orchestration step outcome is unknown. " +
                        "StepName: {StepName}, ContextType: {ContextType}, " +
                        "ServiceName: {ServiceName}, OperationName: {OperationName}, " +
                        "CompletedSteps: {CompletedSteps}.",
                        step.GetType().Name,
                        typeof(TContext).Name,
                        exception.ServiceName,
                        exception.OperationName,
                        executeSteps.Count
                    );

                    return OrchestrationResult.RecoveryRequired(
                        new[] { OrchestratorErrors.IntegrationOutcomeUnknown<Orchestrator<TContext>>() },
                        Array.Empty<Error>()
                    );
                }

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

                    using var compensationCancellation = new CancellationTokenSource(CompensationTimeout);

                    var compensationErrors = await RollbackStepsAsync(
                        executeSteps,
                        context,
                        compensationCancellation.Token
                    );

                    if (compensationErrors.Count > 0)
                    {
                        return OrchestrationResult.RecoveryRequired(stepResult.Errors, compensationErrors);
                    }

                    return OrchestrationResult.FailedAndCompensated(stepResult.Errors);
                }

                executeSteps.Push(step);
            }

            return OrchestrationResult.Success();
        }

        private async Task<IReadOnlyCollection<Error>> RollbackStepsAsync(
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
                    var rollbackResult = await step.RollbackAsync(context, cancellationToken);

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

                    compensationErrors.Add(OrchestratorErrors.CompensationError<Orchestrator<TContext>>());
                }
            }

            return compensationErrors.AsReadOnly();
        }
    }
}
