using Authorization.Domain.Common.Results;
using MediatR;

namespace Authorization.Application.Features.Authentication.PasswordReset.CompletePasswordReset
{
    public class CompletePasswordResetCommand : IRequest<Result>
    {
        public Guid ResetPasswordId { get; }

        public string PasswordResetFlowToken { get; }

        public string NewPassword { get; }

        public CompletePasswordResetCommand(Guid resetPasswordId, string passwordResetFlowToken, string newPassword)
        {
            ResetPasswordId = resetPasswordId;
            PasswordResetFlowToken = passwordResetFlowToken;
            NewPassword = newPassword;
        }
    }
}
