using Authorization.Domain.UsersPendingRegistration;
using Authorization.Domain.UsersPendingRegistration.ValueObjects;

namespace Authorization.Application.Abstractions.Persistence.ReadRepositories
{
    public interface IUserPendingRegistrationReadRepository
    {
        Task<UserPendingRegistration?> GetActiveByFlowTokenAsync(
            RegistrationFlowToken registrationFlowToken,
            CancellationToken cancellationToken = default);
    }
}
