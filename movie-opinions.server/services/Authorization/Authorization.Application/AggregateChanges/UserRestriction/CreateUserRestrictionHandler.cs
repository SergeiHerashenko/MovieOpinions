using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Common.AggregateChanges;
using Authorization.Domain.Users.AggregateChanges.Restriction;
using MediatR;

namespace Authorization.Application.AggregateChanges.UserRestriction
{
    /// <summary>
    /// Передає нове обмеження користувача до write-репозиторію за відповідною зміною агрегату.
    ///
    /// (Passes a new user restriction to the write repository in response to the aggregate change.)
    /// </summary>
    /// <remarks>
    /// Працює в транзакції викликача; винятки persistence поширюються до UnitOfWork.
    ///
    /// (Runs in the caller’s transaction; persistence exceptions propagate to the UnitOfWork.)
    /// </remarks>
    public sealed class CreateUserRestrictionHandler
        : IRequestHandler<AggregateChangeRequest<UserRestrictionCreated>>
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
        public CreateUserRestrictionHandler(IUserRestrictionWriteRepository userRestrictionWriteRepository)
        {
            _userRestrictionWriteRepository = userRestrictionWriteRepository;
        }

        /// <summary>
        /// Передає створене доменне обмеження до write-репозиторію.
        ///
        /// (Passes the newly created domain restriction to the write repository.)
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
            AggregateChangeRequest<UserRestrictionCreated> change,
            CancellationToken cancellationToken = default)
        {
            await _userRestrictionWriteRepository.CreateRestrictionAsync(
                change.AggregateChange.Restriction,
                cancellationToken
            );
        }
    }
}
