using Authorization.Domain.Common.Models;
using Authorization.Domain.Users.Enums;

namespace Authorization.Application.Features.Authentication.SignIn.Response
{
    public sealed class SuccessfulLogin<TId>
    {
        public TId UserId { get; private set; }

        public Role Role { get; private set; }

        public string AccessToken { get; private set; }

        public string RefreshToken { get; private set; }

        internal SuccessfulLogin(TId userId, Role role, string accessToken, string refreshToken)
        {
            UserId = userId;
            Role = role;
            AccessToken = accessToken;
            RefreshToken = refreshToken;
        }
    }

    public static class SuccessfulLogin
    {
        public static SuccessfulLogin<TId> Create<TId>(
            StronglyTypedId<TId> aggregateId,
            Role role,
            string accessToken,
            string refreshToken)
        {
            return new(aggregateId.Value, role, accessToken, refreshToken);
        }
    }
}
