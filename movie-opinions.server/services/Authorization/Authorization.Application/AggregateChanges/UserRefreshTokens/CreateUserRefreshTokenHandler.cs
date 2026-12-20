using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Common.AggregateChanges;
using Authorization.Domain.Users.AggregateChanges.RefreshTokens;
using MediatR;

namespace Authorization.Application.AggregateChanges.UserRefreshTokens
{
    /// <summary>
    /// Зберігає створений refresh-токен за зміною агрегату користувача.
    ///
    /// (Persists a created refresh token from a user aggregate change.)
    /// </summary>
    /// <remarks>
    /// Створення основного запису користувача відбувається окремою зміною перед створенням токена.
    ///
    /// (The primary user record is created by a separate change before token creation.)
    /// </remarks>
    internal sealed class CreateUserRefreshTokenHandler
        : IRequestHandler<AggregateChangeRequest<UserRefreshTokenCreated>>
    {
        private readonly IUserRefreshTokenWriteRepository _userRefreshTokenWriteRepository;

        /// <summary>
        /// Приймає репозиторій збереження відповідної зміни агрегату.
        ///
        /// (Accepts the repository for persisting the corresponding aggregate change.)
        /// </summary>
        /// <param name="userRefreshTokenWriteRepository">
        /// Репозиторій запису refresh-токенів.
        ///
        /// (The refresh-token write repository.)
        /// </param>
        public CreateUserRefreshTokenHandler(IUserRefreshTokenWriteRepository userRefreshTokenWriteRepository)
        {
            _userRefreshTokenWriteRepository = userRefreshTokenWriteRepository;
        }

        /// <summary>
        /// Передає створену дочірню сутність репозиторію запису.
        ///
        /// (Passes the created child entity to the write repository.)
        /// </summary>
        /// <param name="change">
        /// Обгортка доменної зміни агрегату.
        ///
        /// (The domain aggregate change wrapper.)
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
        /// <remarks>
        /// Виконується у транзакції, відкритій прикладним сценарієм; самостійно транзакцію не відкриває.
        ///
        /// (Runs in the transaction opened by the application workflow; does not open its own transaction.)
        /// </remarks>
        public async Task Handle(
            AggregateChangeRequest<UserRefreshTokenCreated> change,
            CancellationToken cancellationToken = default)
        {
            await _userRefreshTokenWriteRepository.CreateRefreshTokenAsync(
                change.AggregateChange.UserRefreshToken,
                cancellationToken
            );
        }
    }
}
