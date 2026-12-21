using Authorization.Application.Common.Models;
using Authorization.Application.Features.Authentication.SignIn.Response;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects.LoginUser;

namespace Authorization.Application.Features.Authentication.SignIn.Interfaces
{
    internal interface ISignInFlowCoordinator
    {
        Task<Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>>> ProcessAsync(
            Login login,
            string rawPassword,
            CancellationToken cancellationToken = default);
    }
}
