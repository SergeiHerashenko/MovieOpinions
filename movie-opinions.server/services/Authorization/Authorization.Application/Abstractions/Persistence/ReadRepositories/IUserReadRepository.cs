using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Users.Aggregate;

namespace Authorization.Application.Abstractions.Persistence.ReadRepositories
{
    public interface IUserReadRepository
    {
        Task<User?> GetUserByLoginAsync(Login login, CancellationToken cancellationToken = default);

        Task<bool> ExistsByLoginAsync(Login login, CancellationToken cancellationToken = default);
    }
}
