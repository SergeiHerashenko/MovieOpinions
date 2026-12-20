using Authorization.Application.Common.Security;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.UsersPendingRegistration;

namespace Authorization.Application.Features.Registration.ConfirmRegistration.Preparation
{
    internal sealed class ConfirmRegistrationPreparationResult
    {
        public UserPendingRegistration Pending { get; }

        public User User { get; }

        public TokenResponse TokenResponse { get; }

        public ConfirmRegistrationPreparationResult(
            UserPendingRegistration pending,
            User user,
            TokenResponse tokenResponse)
        {
            Pending = pending;
            User = user;
            TokenResponse = tokenResponse;
        }
    }
}
