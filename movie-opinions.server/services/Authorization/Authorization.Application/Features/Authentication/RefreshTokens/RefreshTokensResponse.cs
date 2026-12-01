using Authorization.Domain.Users.Enums;

namespace Authorization.Application.Features.Authentication.RefreshTokens
{
    public class RefreshTokensResponse<TId>
    {
        public TId UserId { get; private set; }

        public Role Role { get; private set; }

        public string AccessToken { get; private set; }

        public string RefreshToken { get; private set; }

        public RefreshTokensResponse(
            TId userid,
            Role role,
            string accessToken,
            string refreshToken)
        {
            UserId = userid;
            Role = role;
            AccessToken = accessToken;
            RefreshToken = refreshToken;
        }
    }
}
