using Authorization.Domain.Users.Entities.UsersRestriction;

namespace Authorization.Application.Abstractions.Persistence.WriteRepositories
{
    public interface IUserRestrictionWriteRepository
    {
        Task CreateRestrictionAsync(UserRestriction entity, CancellationToken cancellationToken = default);

        Task UpdateRestrictionAsync(UserRestriction entity, CancellationToken cancellationToken = default);
    }
}
