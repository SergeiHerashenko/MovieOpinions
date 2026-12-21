using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Common.AggregateChanges;
using Authorization.Domain.Users.AggregateChanges.Restriction;
using MediatR;

namespace Authorization.Application.AggregateChanges.UserRestriction
{
    /// <summary>
    /// Обробляє зміну агрегату для створення запису обмеження.
    ///
    /// (Handles the aggregate change for creating a restriction record.)
    /// </summary>
    /// <remarks>
    /// Виконується в транзакції прикладного сценарію.
    ///
    /// (Runs within the application workflow transaction.)
    /// </remarks>
    public sealed class CreateUserRestrictionHandler
        : IRequestHandler<AggregateChangeRequest<UserRestrictionCreated>>
    {
        private readonly IUserRestrictionWriteRepository _userRestrictionWriteRepository;

        /// <summary>
        /// Приймає репозиторій для збереження зміни.
        ///
        /// (Accepts the repository used to persist the change.)
        /// </summary>
        /// <param name="userRestrictionWriteRepository">
        /// Репозиторій запису відповідної сутності.
        ///
        /// (The write repository for the corresponding entity.)
        /// </param>
        public CreateUserRestrictionHandler(IUserRestrictionWriteRepository userRestrictionWriteRepository)
        {
            _userRestrictionWriteRepository = userRestrictionWriteRepository;
        }

        /// <summary>
        /// Передає зафіксовану зміну до репозиторію.
        ///
        /// (Passes the recorded change to the repository.)
        /// </summary>
        /// <param name="change">
        /// Створене обмеження з переданої зміни.
        ///
        /// (The created restriction from the supplied change.)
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
