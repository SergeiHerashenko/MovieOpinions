using Authorization.Application.Common.Errors;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Application.Services.Orchestration.Errors
{
    /// <summary>
    /// Створює внутрішні діагностичні помилки координації інтеграцій.
    ///
    /// (Creates internal diagnostic errors for integration coordination.)
    /// </summary>
    public static class OrchestratorErrors
    {
        public static Error CompensationError<TType>()
            => new(
                ApplicationErrorCodes.Orchestrator.CompensationError,
                $"Orchestration compensation failed for type '{typeof(TType).Name}'. " +
                "The workflow requires recovery.",
                ErrorType.Conflict
            );
    }
}
