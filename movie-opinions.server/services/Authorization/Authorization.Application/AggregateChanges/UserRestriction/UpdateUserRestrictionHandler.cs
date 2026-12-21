using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Common.AggregateChanges;
using Authorization.Domain.Users.AggregateChanges.Restriction;
using MediatR;

namespace Authorization.Application.AggregateChanges.UserRestriction
{
    /// <summary>
    /// Обробляє зміну агрегату для оновлення стану обмеження.
    ///
    /// (Handles the aggregate change for updating restriction state.)
    /// </summary>
    /// <remarks>
    /// Виконується в транзакції прикладного сценарію.
    ///
    /// (Runs within the application workflow transaction.)
    /// </remarks>
    public sealed class UpdateUserRestrictionHandler
        : IRequestHandler<AggregateChangeRequest<UserRestrictionUpdated>>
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
        public UpdateUserRestrictionHandler(IUserRestrictionWriteRepository userRestrictionWriteRepository)
        {
            _userRestrictionWriteRepository = userRestrictionWriteRepository;
        }

        /// <summary>
        /// Передає зафіксовану зміну до репозиторію.
        ///
        /// (Passes the recorded change to the repository.)
        /// </summary>
        /// <param name="change">
        /// Оновлене обмеження з переданої зміни.
        ///
        /// (The updated restriction from the supplied change.)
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
