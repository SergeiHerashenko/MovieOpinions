using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Common.AggregateChanges;
using Authorization.Domain.Users.AggregateChanges.Tokens;
using MediatR;

namespace Authorization.Application.AggregateChanges.UserRefreshToken
{
    /// <summary>
    /// Передає знімок оновленого стану refresh-токена до write-репозиторію за відповідною зміною агрегату.
    ///
    /// (Passes the updated refresh-token state snapshot to the write repository in response to the aggregate
    /// change.)
    /// </summary>
    /// <remarks>
    /// Працює в транзакції викликача; винятки persistence поширюються до UnitOfWork.
    ///
    /// (Runs in the caller’s transaction; persistence exceptions propagate to the UnitOfWork.)
    /// </remarks>
    public sealed class UpdateUserRefreshTokenHandler
        : IRequestHandler<AggregateChangeRequest<UserRefreshTokenUpdated>>
    {
        private readonly IUserRefreshTokenWriteRepository _userRefreshTokenWriteRepository;

        /// <summary>
        /// Приймає write-репозиторій відповідної сутності агрегату.
        ///
        /// (Accepts the write repository for the corresponding aggregate entity.)
        /// </summary>
        /// <param name="userRefreshTokenWriteRepository">
        /// Write-репозиторій refresh-токенів.
        ///
        /// (The refresh-token write repository.)
        /// </param>
        public UpdateUserRefreshTokenHandler(IUserRefreshTokenWriteRepository userRefreshTokenWriteRepository)
        {
            _userRefreshTokenWriteRepository = userRefreshTokenWriteRepository;
        }

        /// <summary>
        /// Передає ідентифікатори, статус і nullable-часи зі знімка зміни refresh-токена.
        ///
        /// (Passes the identifiers, status, and nullable timestamps from the refresh-token change snapshot.)
        /// </summary>
        /// <param name="change">
        /// Запит із доменною зміною агрегату для збереження.
        ///
        /// (The request containing the domain aggregate change to persist.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        public async Task Handle(
            AggregateChangeRequest<UserRefreshTokenUpdated> change,
            CancellationToken cancellationToken = default)
        {
            await _userRefreshTokenWriteRepository.UpdateRefreshTokenAsync(
                change.AggregateChange.RefreshTokenId,
                change.AggregateChange.UserId,
                change.AggregateChange.TokenStatus,
                change.AggregateChange.ConsumedAt,
                change.AggregateChange.RevokedAt,
                cancellationToken
            );
        }
    }
}
