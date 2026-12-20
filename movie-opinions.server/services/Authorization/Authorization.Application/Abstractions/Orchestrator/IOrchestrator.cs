using Authorization.Application.Orchestration;

namespace Authorization.Application.Abstractions.Orchestrator
{
    public interface IOrchestrator<TContext>
    {
        Task<OrchestrationResult> RunIntegrationsAsync(
            TContext context,
            CancellationToken cancellationToken = default);
    }
}
