using Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset.Enums;

namespace Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset
{
    public class RequestPasswordResetResponse
    {
        public PasswordResetNextStep NextStep { get; }

        public string PasswordResetFlowToken { get; }

        public RequestPasswordResetResponse(
            PasswordResetNextStep nextStep,
            string passwordResetFlowToken)
        {
            NextStep = nextStep;
            PasswordResetFlowToken = passwordResetFlowToken;
        }
    }
}
