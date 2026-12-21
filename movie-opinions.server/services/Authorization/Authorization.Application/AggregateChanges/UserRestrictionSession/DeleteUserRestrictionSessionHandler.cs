using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Common.AggregateChanges;
using Authorization.Domain.Users.AggregateChanges.SessionRestriction;
using MediatR;

namespace Authorization.Application.AggregateChanges.UserRestrictionSession
{
    /// <summary>
    /// Обробляє зміну агрегату для видалення запису сесії обмежень.
    ///
    /// (Handles the aggregate change for deleting the restriction-session
    /// record.)
    /// </summary>
    /// <remarks>
    /// Виконується в транзакції прикладного сценарію.
    ///
    /// (Runs within the application workflow transaction.)
    /// </remarks>
    public sealed class DeleteUserRestrictionSessionHandler
        : IRequestHandler<AggregateChangeRequest<UserRestrictionSessionDeleted>>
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
        public DeleteUserRestrictionSessionHandler(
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
        /// Ідентифікатор видаленої сесії з переданої зміни.
        ///
        /// (The deleted session identifier from the supplied change.)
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
            AggregateChangeRequest<UserRestrictionSessionDeleted> change,
            CancellationToken cancellationToken = default)
        {
            await _userRestrictionSessionWriteRepository.DeleteRestrictionSessionAsync(
                change.AggregateChange.UserRestrictionSessionId,
                cancellationToken
            );
        }
    }
}
