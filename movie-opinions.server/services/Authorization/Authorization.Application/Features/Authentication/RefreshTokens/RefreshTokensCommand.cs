using Authorization.Domain.Results;
using MediatR;

namespace Authorization.Application.Features.Authentication.RefreshTokens
{
    public class RefreshTokensCommand : IRequest<Result<RefreshTokensResponse<Guid>>>
    {
        public string RefreshToken { get; }

        public RefreshTokensCommand(string refreshToken)
        {
            RefreshToken = refreshToken;
        }
    }
}
