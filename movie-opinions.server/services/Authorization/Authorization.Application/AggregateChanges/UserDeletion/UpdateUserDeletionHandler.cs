using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Common.AggregateChanges;
using Authorization.Domain.Users.AggregateChanges.Deletion;
using MediatR;

namespace Authorization.Application.AggregateChanges.UserDeletion
{
    /// <summary>
    /// Обробляє зміну агрегату для оновлення запису видалення.
    ///
    /// (Handles the aggregate change for updating the deletion record.)
    /// </summary>
    /// <remarks>
    /// Виконується в транзакції прикладного сценарію.
    ///
    /// (Runs within the application workflow transaction.)
    /// </remarks>
    public sealed class UpdateUserDeletionHandler
        : IRequestHandler<AggregateChangeRequest<UserDeletionUpdated>>
    {
        private readonly IUserDeletionWriteRepository _userDeletedWriteRepository;

        /// <summary>
        /// Приймає репозиторій для збереження зміни.
        ///
        /// (Accepts the repository used to persist the change.)
        /// </summary>
        /// <param name="userDeletedWriteRepository">
        /// Репозиторій запису відповідної сутності.
        ///
        /// (The write repository for the corresponding entity.)
        /// </param>
        public UpdateUserDeletionHandler(IUserDeletionWriteRepository userDeletedWriteRepository)
        {
            _userDeletedWriteRepository = userDeletedWriteRepository;
        }

        /// <summary>
        /// Передає зафіксовану зміну до репозиторію.
        ///
        /// (Passes the recorded change to the repository.)
        /// </summary>
        /// <param name="change">
        /// Сутність видалення з переданої зміни.
        ///
        /// (The deletion entity from the supplied change.)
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
            AggregateChangeRequest<UserDeletionUpdated> change,
            CancellationToken cancellationToken = default)
        {
            await _userDeletedWriteRepository.UpdateUserDeletionAsync(
                change.AggregateChange.UserDeletion,
                cancellationToken
            );
        }
    }
}
