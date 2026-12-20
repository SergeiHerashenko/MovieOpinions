using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Common.AggregateChanges;
using Authorization.Domain.Users.AggregateChanges.Users;
using MediatR;

namespace Authorization.Application.Features.Registration.ConfirmRegistration.AggregateChanges
{
    /// <summary>
    /// Зберігає основний запис створеного користувача за зміною агрегату.
    ///
    /// (Persists the primary record of a created user from an aggregate change.)
    /// </summary>
    /// <remarks>
    /// Дочірні сутності зберігаються їхніми окремими обробниками змін.
    ///
    /// (Child entities are persisted by their separate change handlers.)
    /// </remarks>
    internal sealed class CreateUserHandler
        : IRequestHandler<AggregateChangeRequest<UserCreated>>
    {
        private readonly IUserWriteRepository _userWriteRepository;

        /// <summary>
        /// Приймає репозиторій збереження відповідної зміни агрегату.
        ///
        /// (Accepts the repository for persisting the corresponding aggregate change.)
        /// </summary>
        /// <param name="userWriteRepository">
        /// Репозиторій запису користувачів.
        ///
        /// (The user write repository.)
        /// </param>
        public CreateUserHandler(IUserWriteRepository userWriteRepository)
        {
            _userWriteRepository = userWriteRepository;
        }

        /// <summary>
        /// Передає створений агрегат репозиторію запису.
        ///
        /// (Passes the created aggregate to the write repository.)
        /// </summary>
        /// <param name="change">
        /// Обгортка доменної зміни агрегату.
        ///
        /// (The domain aggregate change wrapper.)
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
        /// <remarks>
        /// Виконується у транзакції, відкритій прикладним сценарієм; самостійно транзакцію не відкриває.
        ///
        /// (Runs in the transaction opened by the application workflow; does not open its own transaction.)
        /// </remarks>
        public async Task Handle(
            AggregateChangeRequest<UserCreated> change,
            CancellationToken cancellationToken = default)
        {
            await _userWriteRepository.CreateUserAsync(change.AggregateChange.User, cancellationToken);
        }
    }
}
