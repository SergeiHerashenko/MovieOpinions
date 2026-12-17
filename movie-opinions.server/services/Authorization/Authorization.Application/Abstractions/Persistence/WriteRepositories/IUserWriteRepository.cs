using Authorization.Domain.Common.ValueObjects.LoginUser;

namespace Authorization.Application.Abstractions.Persistence.WriteRepositories
{
    public interface IUserWriteRepository
    {
        Task<bool> ExistsByLoginAsync(Login login, CancellationToken cancellationToken = default);
    }
}
