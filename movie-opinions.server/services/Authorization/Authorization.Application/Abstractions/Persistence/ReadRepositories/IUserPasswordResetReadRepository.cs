using Authorization.Domain.Users.Entities.UsersPasswordReset;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.UserPasswordResetIds;

namespace Authorization.Application.Abstractions.Persistence.ReadRepositories
{
    public interface IUserPasswordResetReadRepository
    {
        Task<UserPasswordReset?> GetActiveByIdAsync(
            UserPasswordResetId userPasswordResetId,
            CancellationToken cancellationToken = default);
    }
}
