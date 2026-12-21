using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Common.AggregateChanges;
using Authorization.Domain.Users.AggregateChanges.RefreshTokens;
using MediatR;

namespace Authorization.Application.AggregateChanges.UserRefreshTokens
{
    /// <summary>
    /// Обробляє зміну агрегату для оновлення стану refresh-токена.
    ///
    /// (Handles the aggregate change for updating refresh-token state.)
    /// </summary>
    /// <remarks>
    /// Виконується в транзакції прикладного сценарію.
    ///
    /// (Runs within the application workflow transaction.)
    /// </remarks>
    public sealed class UpdateUserRefreshTokenHandler
        : IRequestHandler<AggregateChangeRequest<UserRefreshTokenUpdated>>
    {
        private readonly IUserRefreshTokenWriteRepository _userRefreshTokenWriteRepository;

        /// <summary>
        /// Приймає репозиторій для збереження зміни.
        ///
        /// (Accepts the repository used to persist the change.)
        /// </summary>
        /// <param name="userRefreshTokenWriteRepository">
        /// Репозиторій запису відповідної сутності.
        ///
        /// (The write repository for the corresponding entity.)
        /// </param>
        public UpdateUserRefreshTokenHandler(IUserRefreshTokenWriteRepository userRefreshTokenWriteRepository)
        {
            _userRefreshTokenWriteRepository = userRefreshTokenWriteRepository;
        }

        /// <summary>
        /// Передає зафіксовану зміну до репозиторію.
        ///
        /// (Passes the recorded change to the repository.)
        /// </summary>
        /// <param name="change">
        /// Зміна статусу та часових полів refresh-токена.
        ///
        /// (The refresh-token status and timestamp change.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Завдання виконання операції.
        ///
        /// (The operation task.)
        /// </returns>
        public async Task Handle(
            AggregateChangeRequest<UserRefreshTokenUpdated> change,
            CancellationToken cancellationToken = default)
        {
            await _userRefreshTokenWriteRepository.UpdateRefreshTokenAsync(change.AggregateChange, cancellationToken);
        }
    }
}
