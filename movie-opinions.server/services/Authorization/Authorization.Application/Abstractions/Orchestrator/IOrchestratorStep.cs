using Authorization.Domain.Common.Results;

namespace Authorization.Application.Abstractions.Orchestrator
{
    public interface IOrchestratorStep<TContext>
    {
        int Order { get; }

        Task<Result> ExecuteAsync(TContext context, CancellationToken cancellationToken = default);

        Task<Result> RollbackAsync(TContext context, CancellationToken cancellationToken = default);
    }
}
