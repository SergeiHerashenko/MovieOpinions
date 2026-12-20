using Authorization.Domain.Common.Models;
using Authorization.Domain.Users.Enums;

namespace Authorization.Application.Features.Registration.ConfirmRegistration
{
    public class ConfirmRegistrationResponse<TId>
    {
        public bool IsSuccess { get; private set; }

        public TId UserId { get; private set; }

        public Role Role { get; private set; }

        public string AccessToken { get; private set; }

        public string RefreshToken { get; private set; }

        internal ConfirmRegistrationResponse(
            bool isSuccess,
            TId userid,
            Role role,
            string accessToken,
            string refreshToken)
        {
            IsSuccess = isSuccess;
            UserId = userid;
            Role = role;
            AccessToken = accessToken;
            RefreshToken = refreshToken;
        }
    }

    public static class ConfirmRegistrationResponse
    {
        public static ConfirmRegistrationResponse<TId> Success<TId>(
            StronglyTypedId<TId> stronglyTypedId,
            Role role,
            string accessToken,
            string refreshToken)
        {
            return new(true, stronglyTypedId.Value, role, accessToken, refreshToken);
        }
    }
}
