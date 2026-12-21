using Authorization.Domain.Common.Results;
using MediatR;

namespace Authorization.Application.Features.Authentication.LogOut
{
    public sealed class LogOutCommand : IRequest<Result>
    {
        public string RefreshToken { get; }

        public LogOutCommand(string refreshToken)
        {
            RefreshToken = refreshToken;
        }
    }
}
