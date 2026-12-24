using Authorization.Domain.Common.Results;
using MediatR;

namespace Authorization.Application.Features.Authentication.PasswordReset.ResendPasswordResetConfirmation
{
    public class ResendPasswordResetConfirmationCommand : IRequest<Result<ResendPasswordResetConfirmationResponse>>
    {
        public string PasswordResetFlowToken { get; }

        public ResendPasswordResetConfirmationCommand(string passwordResetFlowToken)
        {
            PasswordResetFlowToken = passwordResetFlowToken;
        }
    }
}
