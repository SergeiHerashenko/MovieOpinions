using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Common.AggregateChanges;
using Authorization.Domain.Users.AggregateChanges.Deletion;
using MediatR;

namespace Authorization.Application.AggregateChanges.UserDeletion
{
    /// <summary>
    /// Передає оновлений стан видалення користувача до write-репозиторію за відповідною зміною агрегату.
    ///
    /// (Passes the updated user deletion state to the write repository in response to the aggregate change.)
    /// </summary>
    /// <remarks>
    /// Працює в транзакції викликача; винятки persistence поширюються до UnitOfWork.
    ///
    /// (Runs in the caller’s transaction; persistence exceptions propagate to the UnitOfWork.)
    /// </remarks>
    public sealed class UpdateUserDeletionHandler
        : IRequestHandler<AggregateChangeRequest<UserDeletionUpdated>>
    {
        private readonly IUserDeletionWriteRepository _userDeletedWriteRepository;

        /// <summary>
        /// Приймає write-репозиторій відповідної сутності агрегату.
        ///
        /// (Accepts the write repository for the corresponding aggregate entity.)
        /// </summary>
        /// <param name="userDeletedWriteRepository">
        /// Write-репозиторій стану видалення користувача.
        ///
        /// (The write repository for user deletion state.)
        /// </param>
        public UpdateUserDeletionHandler(IUserDeletionWriteRepository userDeletedWriteRepository)
        {
            _userDeletedWriteRepository = userDeletedWriteRepository;
        }

        /// <summary>
        /// Передає оновлену сутність видалення до write-репозиторію.
        ///
        /// (Passes the updated deletion entity to the write repository.)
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
