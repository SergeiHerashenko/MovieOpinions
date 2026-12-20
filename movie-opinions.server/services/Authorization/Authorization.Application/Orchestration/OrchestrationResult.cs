using Authorization.Application.Orchestration.Enums;
using Authorization.Domain.Common.Errors;

namespace Authorization.Application.Orchestration
{
    public sealed class OrchestrationResult
    {
        public bool IsSuccess => Outcome == OrchestrationOutcome.Succeeded;

        public bool IsFailure => !IsSuccess;

        public OrchestrationOutcome Outcome { get; }

        public IReadOnlyCollection<Error> ExecutionErrors { get; }

        public IReadOnlyCollection<Error> CompensationErrors { get; }

        private OrchestrationResult(
            OrchestrationOutcome outcome,
            IReadOnlyCollection<Error> executionErrors,
            IReadOnlyCollection<Error> compensationErrors)
        {
            Outcome = outcome;
            ExecutionErrors = executionErrors;
            CompensationErrors = compensationErrors;
        }

        public static OrchestrationResult Success()
        {
            return new OrchestrationResult(OrchestrationOutcome.Succeeded, Array.Empty<Error>(), Array.Empty<Error>());
        }

        public static OrchestrationResult FailedAndCompensated(IReadOnlyCollection<Error> executionErrors)
        {
            return new OrchestrationResult(
                OrchestrationOutcome.FailedAndCompensated,
                executionErrors,
                Array.Empty<Error>()
            );
        }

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
