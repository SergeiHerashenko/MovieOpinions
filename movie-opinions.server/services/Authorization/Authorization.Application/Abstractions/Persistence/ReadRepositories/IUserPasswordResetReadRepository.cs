using Authorization.Domain.Users.Entities.UsersPasswordReset;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.PasswordResetFlowTokens;

namespace Authorization.Application.Abstractions.Persistence.ReadRepositories
{
    public interface IUserPasswordResetReadRepository
    {
        Task<UserPasswordReset?> GetActiveByFlowTokenAsync(
            PasswordResetFlowToken passwordResetFlowToken,
            CancellationToken cancellationToken = default);
    }
}
