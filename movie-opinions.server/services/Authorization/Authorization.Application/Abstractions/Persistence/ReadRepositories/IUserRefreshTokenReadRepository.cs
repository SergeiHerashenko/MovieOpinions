using Authorization.Domain.Users.Entities.UsersRefreshToken;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects;

namespace Authorization.Application.Abstractions.Persistence.ReadRepositories
{
    public interface IUserRefreshTokenReadRepository
    {
        Task<UserRefreshToken?> GetByTokenAsync(
            RefreshToken refreshToken,
            CancellationToken cancellationToken = default);
    }
}
