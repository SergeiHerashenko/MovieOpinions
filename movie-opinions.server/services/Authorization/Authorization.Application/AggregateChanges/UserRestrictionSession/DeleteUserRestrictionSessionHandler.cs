using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Common.AggregateChanges;
using Authorization.Domain.Users.AggregateChanges.SessionRestriction;
using MediatR;

namespace Authorization.Application.AggregateChanges.UserRestrictionSession
{
    /// <summary>
    /// Передає видалення сесії обмежень до write-репозиторію за відповідною зміною агрегату.
    ///
    /// (Passes the deletion of a restriction session to the write repository in response to the aggregate change.)
    /// </summary>
    /// <remarks>
    /// Працює в транзакції викликача; винятки persistence поширюються до UnitOfWork.
    ///
    /// (Runs in the caller’s transaction; persistence exceptions propagate to the UnitOfWork.)
    /// </remarks>
    public sealed class DeleteUserRestrictionSessionHandler
        : IRequestHandler<AggregateChangeRequest<UserRestrictionSessionDeleted>>
    {
        private readonly IUserRestrictionSessionWriteRepository _userRestrictionSessionWriteRepository;

        /// <summary>
        /// Приймає write-репозиторій відповідної сутності агрегату.
        ///
        /// (Accepts the write repository for the corresponding aggregate entity.)
        /// </summary>
        /// <param name="userRestrictionSessionWriteRepository">
        /// Write-репозиторій сесій обмежень.
        ///
        /// (The restriction-session write repository.)
        /// </param>
        public DeleteUserRestrictionSessionHandler(
            IUserRestrictionSessionWriteRepository userRestrictionSessionWriteRepository)
        {
            _userRestrictionSessionWriteRepository = userRestrictionSessionWriteRepository;
        }

        /// <summary>
        /// Передає ідентифікатор сесії обмежень для видалення.
        ///
        /// (Passes the restriction-session identifier for deletion.)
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
