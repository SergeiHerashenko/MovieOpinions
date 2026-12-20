using Authorization.Application.Common.Security;

namespace Authorization.Application.Abstractions.Security
{
    public interface IUserJwtProvider
    {
        string GenerateAccessToken(UserSessionDTO userSessionDTO);
    }
}
