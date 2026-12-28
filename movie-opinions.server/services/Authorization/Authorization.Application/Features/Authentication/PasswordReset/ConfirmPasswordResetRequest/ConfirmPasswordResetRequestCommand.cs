using Authorization.Application.Common.Models;
using Authorization.Domain.Common.Results;
using MediatR;

namespace Authorization.Application.Features.Authentication.PasswordReset.ConfirmPasswordResetRequest
{
    public class ConfirmPasswordResetRequestCommand
        : IRequest<Result<AccessAwareResponse<Guid, ConfirmPasswordResetRequestResponse>>>
    {
        public Guid ResetPasswordId { get; }

        public string VerificationValue { get; }

        public ConfirmPasswordResetRequestCommand(Guid resetPasswordId, string verificationValue)
        {
            ResetPasswordId = resetPasswordId;
            VerificationValue = verificationValue;
        }
    }
}
