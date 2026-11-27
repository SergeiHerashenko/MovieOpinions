using Authorization.Domain.Users.Entities.UsersRefreshToken;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects;
using Authorization.Domain.Users.Enums;
using Authorization.Domain.Users.ValueObjects;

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

        /// <summary>
        /// Зберігає знімок зміненого стану refresh-токена за його ідентифікатором і власником.
        ///
        /// (Persists the changed refresh-token state snapshot identified by token and owner.)
        /// </summary>
        /// <remarks>
        /// Значення статусу та nullable-часів беруться зі зміни агрегату й зберігаються в транзакції викликача.
        ///
        /// (The status and nullable timestamps come from the aggregate change and are persisted in the caller’s
        /// transaction.)
        /// </remarks>
        /// <param name="refreshTokenId">
        /// Ідентифікатор refresh-токена, стан якого оновлюється.
        ///
        /// (The identifier of the refresh token to update.)
        /// </param>
        /// <param name="userId">
        /// Ідентифікатор користувача.
        ///
        /// (The user identifier.)
        /// </param>
        /// <param name="tokenStatus">
        /// Оновлений збережений статус токена.
        ///
        /// (The updated persisted token status.)
        /// </param>
        /// <param name="consumedAt">
        /// Час використання токена або null відповідно до знімка зміни.
        ///
        /// (The token consumption time, or null as specified by the change snapshot.)
        /// </param>
        /// <param name="revokedAt">
        /// Час відкликання токена або null відповідно до знімка зміни.
        ///
        /// (The token revocation time, or null as specified by the change snapshot.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        Task UpdateRefreshTokenAsync(
            UserRefreshTokenId refreshTokenId,
            UserId userId,
            TokenStatus tokenStatus,
            DateTimeOffset? consumedAt,
            DateTimeOffset? revokedAt,
            CancellationToken cancellationToken = default);
    }
}
