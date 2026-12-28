using Authorization.Domain.Common.Results;
using MediatR;

namespace Authorization.Application.Features.Authentication.PasswordReset.ResendPasswordResetConfirmation
{
    public class ResendPasswordResetConfirmationCommand : IRequest<Result<ResendPasswordResetConfirmationResponse>>
    {
        public Guid ResetPasswordId { get; }

        public ResendPasswordResetConfirmationCommand(Guid resetPasswordId)
        {
            ResetPasswordId = resetPasswordId;
        }
    }
}
