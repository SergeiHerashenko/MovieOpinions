using Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset.Enums;

namespace Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset
{
    public class RequestPasswordResetResponse
    {
        public PasswordResetNextStep NextStep { get; }

        public Guid ResetPasswordId { get; }

        public RequestPasswordResetResponse(PasswordResetNextStep nextStep, Guid resetPasswordId)
        {
            NextStep = nextStep;
            ResetPasswordId = resetPasswordId;
        }
    }
}
