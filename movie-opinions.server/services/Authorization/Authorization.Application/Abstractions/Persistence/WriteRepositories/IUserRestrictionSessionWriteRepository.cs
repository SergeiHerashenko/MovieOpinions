using Authorization.Domain.Users.Entities.UsersRestrictionSession;
using Authorization.Domain.Users.Entities.UsersRestrictionSession.ValueObjects;

namespace Authorization.Application.Abstractions.Persistence.WriteRepositories
{
    public interface IUserRestrictionSessionWriteRepository
    {
        Task CreateRestrictionSessionAsync(
            UserRestrictionSession entity,
            CancellationToken cancellationToken = default);

        Task DeleteRestrictionSessionAsync(
            UserRestrictionSessionId userRestrictionSessionId,
            CancellationToken cancellationToken = default);
    }
}
