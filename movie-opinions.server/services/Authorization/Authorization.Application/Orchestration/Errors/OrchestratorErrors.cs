using Authorization.Application.Common.Errors;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Application.Orchestration.Errors
{
    public static class OrchestratorErrors
    {
        public static Error CompensationError<TType>()
            => new(
                ApplicationErrorCodes.Orchestrator.CompensationError,
                $"Orchestration compensation failed for type '{typeof(TType).Name}'. " +
                "The workflow requires recovery.",
                ErrorType.Conflict
            );

        public static Error IntegrationOutcomeUnknown<TType>()
            => new(
                ApplicationErrorCodes.Orchestrator.IntegrationOutcomeUnknown,
                "The outcome of an external operation could not be determined. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Conflict
            );
    }
}
