using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Common.AggregateChanges;
using Authorization.Domain.Users.AggregateChanges.SessionRestriction;
using MediatR;

namespace Authorization.Application.AggregateChanges.UserRestrictionSession
{
    /// <summary>
    /// Обробляє зміну агрегату для створення сесії обмежень.
    ///
    /// (Handles the aggregate change for creating a restriction session.)
    /// </summary>
    /// <remarks>
    /// Виконується в транзакції прикладного сценарію.
    ///
    /// (Runs within the application workflow transaction.)
    /// </remarks>
    public sealed class CreateUserRestrictionSessionHandler
        : IRequestHandler<AggregateChangeRequest<UserRestrictionSessionCreated>>
    {
        private readonly IUserRestrictionSessionWriteRepository _userRestrictionSessionWriteRepository;

        /// <summary>
        /// Приймає репозиторій для збереження зміни.
        ///
        /// (Accepts the repository used to persist the change.)
        /// </summary>
        /// <param name="userRestrictionSessionWriteRepository">
        /// Репозиторій запису відповідної сутності.
        ///
        /// (The write repository for the corresponding entity.)
        /// </param>
        public CreateUserRestrictionSessionHandler(
            IUserRestrictionSessionWriteRepository userRestrictionSessionWriteRepository)
        {
            _userRestrictionSessionWriteRepository = userRestrictionSessionWriteRepository;
        }

        /// <summary>
        /// Передає зафіксовану зміну до репозиторію.
        ///
        /// (Passes the recorded change to the repository.)
        /// </summary>
        /// <param name="change">
        /// Створена сесія обмежень з переданої зміни.
        ///
        /// (The created restriction session from the supplied change.)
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
            AggregateChangeRequest<UserRestrictionSessionCreated> change,
            CancellationToken cancellationToken = default)
        {
            await _userRestrictionSessionWriteRepository.CreateRestrictionSessionAsync(
                change.AggregateChange.UserRestrictionSession,
                cancellationToken
            );
        }
    }
}
