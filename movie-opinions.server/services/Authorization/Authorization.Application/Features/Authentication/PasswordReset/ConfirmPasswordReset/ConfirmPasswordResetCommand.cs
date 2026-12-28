using Authorization.Domain.Common.Results;
using MediatR;

namespace Authorization.Application.Features.Authentication.PasswordReset.ConfirmPasswordReset
{
    public class ConfirmPasswordResetCommand : IRequest<Result>
    {
        public string PasswordResetFlowToken { get; }

        public string VerificationValue { get; }

        public ConfirmPasswordResetCommand(string passwordResetFlowToken, string verificationValue)
        {
            PasswordResetFlowToken = passwordResetFlowToken;
            VerificationValue = verificationValue;
        }
    }
}
