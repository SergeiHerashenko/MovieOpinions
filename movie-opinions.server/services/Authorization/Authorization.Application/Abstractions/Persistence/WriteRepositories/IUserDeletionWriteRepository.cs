using Authorization.Domain.Users.Entities.UsersDeletion;

namespace Authorization.Application.Abstractions.Persistence.WriteRepositories
{
    public interface IUserDeletionWriteRepository
    {
        Task UpdateUserDeletionAsync(UserDeletion entity, CancellationToken cancellationToken = default);
    }
}
