using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.UsersPendingRegistration;

namespace Authorization.Application.Features.Registration.StartRegistration.Interfaces
{
    internal interface IStartRegistrationFlowCoordinator
    {
        Task<Result<UserPendingRegistration>> ProcessAsync(
            Login login,
            string rawPassword,
            CancellationToken cancellationToken = default);
    }
}
