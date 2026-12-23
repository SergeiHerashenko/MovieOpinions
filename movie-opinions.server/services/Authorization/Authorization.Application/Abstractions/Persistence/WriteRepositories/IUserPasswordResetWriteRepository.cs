using Authorization.Domain.Users.AggregateChanges.ResetPassword;
using Authorization.Domain.Users.Entities.UsersPasswordReset;

namespace Authorization.Application.Abstractions.Persistence.WriteRepositories
{
    public interface IUserPasswordResetWriteRepository
    {
        Task CreateAsync(UserPasswordReset entity, CancellationToken cancellationToken = default);

        Task UpdateAsync(UserPasswordResetUpdated entity, CancellationToken cancellationToken = default);
    }
}
