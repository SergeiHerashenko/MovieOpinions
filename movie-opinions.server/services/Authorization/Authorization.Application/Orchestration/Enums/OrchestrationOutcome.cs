namespace Authorization.Application.Orchestration.Enums
{
    public enum OrchestrationOutcome
    {
        Succeeded = 0,

        FailedAndCompensated = 1,

        RecoveryRequired = 2
    }
}
