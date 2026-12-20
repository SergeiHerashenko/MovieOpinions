using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Common.AggregateChanges;
using Authorization.Domain.UsersPendingRegistration.AggregateChanges;
using MediatR;

namespace Authorization.Application.Features.Registration.AggregateChanges
{
    /// <summary>
    /// Обробляє зміну створення запису незавершеної реєстрації.
    ///
    /// (Handles a pending-registration record creation change.)
    /// </summary>
    /// <remarks>
    /// Обробник не відкриває власну транзакцію і не змінює доменний стан; використовує транзакцію викликача.
    ///
    /// (The handler does not open its own transaction or mutate domain state; it uses the caller’s transaction.)
    /// </remarks>
    internal sealed class CreateUserPendingRegistrationHandler
        : IRequestHandler<AggregateChangeRequest<UserPendingRegistrationCreated>>
    {
        private readonly IUserPendingRegistrationWriteRepository _userPendingRegistrationWriteRepository;

        /// <summary>
        /// Приймає репозиторій запису незавершеної реєстрації.
        ///
        /// (Accepts the pending-registration write repository.)
        /// </summary>
        /// <param name="userPendingRegistrationWriteRepository">
        /// Репозиторій транзакційного запису незавершеної реєстрації.
        ///
        /// (The pending-registration transactional write repository.)
        /// </param>
        public CreateUserPendingRegistrationHandler(
            IUserPendingRegistrationWriteRepository userPendingRegistrationWriteRepository)
        {
            _userPendingRegistrationWriteRepository = userPendingRegistrationWriteRepository;
        }

        /// <summary>
        /// Передає до репозиторію створений агрегат для операції створення.
        ///
        /// (Passes the created aggregate to the repository for creation.)
        /// </summary>
        /// <param name="change">
        /// Запит із доменною зміною агрегату.
        ///
        /// (The request carrying the domain aggregate change.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The cancellation token.)
        /// </param>
        /// <returns>
        /// Завдання збереження зміни.
        ///
        /// (The change persistence task.)
        /// </returns>
        public async Task Handle(
            AggregateChangeRequest<UserPendingRegistrationCreated> change,
            CancellationToken cancellationToken = default)
        {
            await _userPendingRegistrationWriteRepository.CreateAsync(
                change.AggregateChange.UserPendingRegistration,
                cancellationToken
            );
        }
    }
}
