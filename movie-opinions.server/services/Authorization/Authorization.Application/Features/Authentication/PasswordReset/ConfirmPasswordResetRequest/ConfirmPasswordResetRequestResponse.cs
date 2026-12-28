namespace Authorization.Application.Features.Authentication.PasswordReset.ConfirmPasswordResetRequest
{
    public class ConfirmPasswordResetRequestResponse
    {
        public string PasswordResetFlowToken { get; }

        public ConfirmPasswordResetRequestResponse(string passwordResetFlowToken)
        {
            PasswordResetFlowToken = passwordResetFlowToken;
        }
    }
}
