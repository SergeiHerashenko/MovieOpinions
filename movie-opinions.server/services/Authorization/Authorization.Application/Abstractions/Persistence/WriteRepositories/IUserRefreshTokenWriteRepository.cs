using Authorization.Domain.Users.Entities.UsersRefreshToken;

namespace Authorization.Application.Abstractions.Persistence.WriteRepositories
{
    /// <summary>
    /// Визначає збереження refresh-токенів користувача.
    ///
    /// (Defines persistence of user refresh tokens.)
    /// </summary>
    public interface IUserRefreshTokenWriteRepository
    {
        /// <summary>
        /// Зберігає новий доменний refresh-токен у поточній транзакції.
        ///
        /// (Persists a new domain refresh token in the current transaction.)
        /// </summary>
        Task CreateRefreshTokenAsync(
            UserRefreshToken userRefreshToken,
            CancellationToken cancellationToken = default);
    }
}
