using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Common.AggregateChanges;
using Authorization.Domain.Users.AggregateChanges.Restriction;
using MediatR;

namespace Authorization.Application.AggregateChanges.UserRestriction
{
    /// <summary>
    /// Передає оновлений стан обмеження користувача до write-репозиторію за відповідною зміною агрегату.
    ///
    /// (Passes the updated user restriction state to the write repository in response to the aggregate change.)
    /// </summary>
    /// <remarks>
    /// Працює в транзакції викликача; винятки persistence поширюються до UnitOfWork.
    ///
    /// (Runs in the caller’s transaction; persistence exceptions propagate to the UnitOfWork.)
    /// </remarks>
    public sealed class UpdateUserRestrictionHandler
        : IRequestHandler<AggregateChangeRequest<UserRestrictionUpdated>>
    {
        private readonly IUserRestrictionWriteRepository _userRestrictionWriteRepository;

        /// <summary>
        /// Приймає write-репозиторій відповідної сутності агрегату.
        ///
        /// (Accepts the write repository for the corresponding aggregate entity.)
        /// </summary>
        /// <param name="userRestrictionWriteRepository">
        /// Write-репозиторій обмежень користувача.
        ///
        /// (The user-restriction write repository.)
        /// </param>
        public UpdateUserRestrictionHandler(IUserRestrictionWriteRepository userRestrictionWriteRepository)
        {
            _userRestrictionWriteRepository = userRestrictionWriteRepository;
        }

        /// <summary>
        /// Передає оновлений стан доменного обмеження до write-репозиторію.
        ///
        /// (Passes the updated domain restriction state to the write repository.)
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
            AggregateChangeRequest<UserRestrictionUpdated> change,
            CancellationToken cancellationToken = default)
        {
            await _userRestrictionWriteRepository.UpdateRestrictionAsync(
                change.AggregateChange.UserRestriction,
                cancellationToken
            );
        }
    }
}
