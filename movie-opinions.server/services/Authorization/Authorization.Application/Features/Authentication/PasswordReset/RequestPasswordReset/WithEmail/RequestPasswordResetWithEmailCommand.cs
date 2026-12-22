using Authorization.Domain.Common.Results;
using MediatR;

namespace Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset.WithEmail
{
    public class RequestPasswordResetWithEmailCommand : IRequest<Result<RequestPasswordResetResponse>>
    {
        public string Email { get; }

        public RequestPasswordResetWithEmailCommand(string email)
        {
            Email = email;
        }
    }
}
