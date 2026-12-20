using Authorization.Domain.Users.AggregateChanges.RefreshTokens;
using Authorization.Domain.Users.Entities.UsersRefreshToken;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.RefreshTokens;

namespace Authorization.Application.Abstractions.Persistence.WriteRepositories
{
    public interface IUserRefreshTokenWriteRepository
    {
        Task CreateRefreshTokenAsync(
            UserRefreshToken userRefreshToken,
            CancellationToken cancellationToken = default);

        Task UpdateRefreshTokenAsync(
            UserRefreshTokenUpdated entity,
            CancellationToken cancellationToken = default);

        Task<UserRefreshToken?> GetByTokenForUpdateAsync(
            RefreshToken refreshToken,
            CancellationToken cancellationToken = default);
    }
}
