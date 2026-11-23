using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Common.AggregateChanges;
using Authorization.Domain.Users.AggregateChanges.Tokens;
using MediatR;

namespace Authorization.Application.AggregateChanges.UserRefreshToken
{
    /// <summary>
    /// Зберігає refresh-токен за зміною агрегату про його створення.
    ///
    /// (Persists a refresh token in response to its aggregate creation change.)
    /// </summary>
    /// <remarks>
    /// Працює всередині транзакції сценарію. Помилка збереження поширюється до UnitOfWork.
    ///
    /// (Runs inside the use case transaction. Persistence exceptions propagate to the UnitOfWork.)
    /// </remarks>
    public sealed class CreateUserRefreshTokenHandler
        : IRequestHandler<AggregateChangeRequest<UserRefreshTokenCreated>>
    {
        private readonly IUserRefreshTokenWriteRepository _userRefreshTokenWriteRepository;

        /// <summary>
        /// Приймає write-репозиторій для збереження нових refresh-токенів.
        ///
        /// (Accepts the write repository used to persist new refresh tokens.)
        /// </summary>
        public CreateUserRefreshTokenHandler(IUserRefreshTokenWriteRepository userRefreshTokenWriteRepository)
        {
            _userRefreshTokenWriteRepository = userRefreshTokenWriteRepository;
        }

        /// <summary>
        /// Передає створений доменний refresh-токен до write-репозиторію.
        ///
        /// (Passes the newly created domain refresh token to the write repository.)
        /// </summary>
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
