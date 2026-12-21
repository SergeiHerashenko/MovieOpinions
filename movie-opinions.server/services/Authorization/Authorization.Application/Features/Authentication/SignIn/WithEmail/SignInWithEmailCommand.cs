using Authorization.Application.Common.Models;
using Authorization.Application.Features.Authentication.SignIn.Response;
using Authorization.Domain.Common.Results;
using MediatR;

namespace Authorization.Application.Features.Authentication.SignIn.WithEmail
{
    public sealed class SignInWithEmailCommand : IRequest<Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>>>
    {
        public string Email { get; }

        public string Password { get; }

        public SignInWithEmailCommand(string email, string password)
        {
            Email = email;
            Password = password;
        }
    }
}
