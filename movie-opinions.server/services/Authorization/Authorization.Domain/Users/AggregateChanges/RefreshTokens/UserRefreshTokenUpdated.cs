using Authorization.Domain.Common.Models;
using Authorization.Domain.Users.Entities.UsersRefreshToken.Enums;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects;
using Authorization.Domain.Users.ValueObjects;

namespace Authorization.Domain.Users.AggregateChanges.RefreshTokens
{
    /// <summary>
    /// Фіксує оновлений стан refresh-токена користувача
    /// як зміну агрегату, яку потрібно зберегти.
    ///
    /// (Records the updated user refresh token state
    /// as an aggregate change to be persisted.)
    /// </summary>
    public sealed class UserRefreshTokenUpdated : AggregateChange
    {
        /// <summary>
        /// Ідентифікатор refresh-токена, стан якого змінено.
        ///
        /// (The identifier of the refresh token whose state changed.)
        /// </summary>
        public UserRefreshTokenId RefreshTokenId { get; }

        /// <summary>
        /// Ідентифікатор користувача, до якого належать дані.
        ///
        /// (The identifier of the user to whom the data belongs.)
        /// </summary>
        public UserId UserId { get; }

        /// <summary>
        /// Оновлений статус refresh-токена в момент формування зміни.
        ///
        /// (The updated refresh-token status when the change was recorded.)
        /// </summary>
        public TokenStatus TokenStatus { get; }

        /// <summary>
        /// Час одноразового використання refresh-токена або null.
        ///
        /// (The refresh-token consumption time, or null.)
        /// </summary>
        public DateTimeOffset? ConsumedAt { get; }

        /// <summary>
        /// Час відкликання refresh-токена або null.
        ///
        /// (The refresh-token revocation time, or null.)
        /// </summary>
        public DateTimeOffset? RevokedAt { get; }

        /// <summary>
        /// Час доменної операції, зафіксований у зміні агрегату.
        ///
        /// (The domain-operation time recorded in the aggregate change.)
        /// </summary>
        public DateTimeOffset Now { get; }

        /// <summary>
        /// Створює зміну агрегату з оновленим станом refresh-токена.
        ///
        /// (Creates an aggregate change containing the updated refresh token state.)
        /// </summary>
        /// <param name="refreshTokenId">
        /// Ідентифікатор оновленого токена.
        ///
        /// (The updated token identifier.)
        /// </param>
        /// <param name="userId">
        /// Ідентифікатор власника токена.
        ///
        /// (Identifier of the token owner.)
        /// </param>
        /// <param name="tokenStatus">
        /// Оновлений статус токена.
        ///
        /// (The updated token status.)
        /// </param>
        /// <param name="consumedAt">
        /// Час одноразового використання токена або null.
        ///
        /// (The token consumption time, or null.)
        /// </param>
        /// <param name="revokedAt">
        /// Час відкликання токена або null.
        ///
        /// (The token revocation time, or null.)
        /// </param>
        /// <param name="now">
        /// Час зміни стану токена.
        ///
        /// (The time when the token state changed.)
        /// </param>
        public UserRefreshTokenUpdated(
            UserRefreshTokenId refreshTokenId,
            UserId userId,
            TokenStatus tokenStatus,
            DateTimeOffset? consumedAt,
            DateTimeOffset? revokedAt,
            DateTimeOffset now)
            : base(now)
        {
            RefreshTokenId = refreshTokenId;
            UserId = userId;
            TokenStatus = tokenStatus;
            ConsumedAt = consumedAt;
            RevokedAt = revokedAt;
            Now = now;
        }
    }
}
