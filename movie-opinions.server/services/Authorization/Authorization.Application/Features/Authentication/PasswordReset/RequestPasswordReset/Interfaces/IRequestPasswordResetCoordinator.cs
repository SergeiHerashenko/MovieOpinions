using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Users.Entities.UsersPasswordReset;

namespace Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset.Interfaces
{
    internal interface IRequestPasswordResetCoordinator
    {
        Task<Result<UserPasswordReset>> ProcessAsync(Login login, CancellationToken cancellationToken = default);
    }
}
