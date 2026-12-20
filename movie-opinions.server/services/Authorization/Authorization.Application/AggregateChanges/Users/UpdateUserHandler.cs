using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Common.AggregateChanges;
using Authorization.Domain.Users.AggregateChanges.Users;
using MediatR;

namespace Authorization.Application.AggregateChanges.Users
{
    /// <summary>
    /// Застосовує зміну основного запису агрегату користувача.
    ///
    /// (Applies a change to the primary user aggregate record.)
    /// </summary>
    /// <remarks>
    /// Не виконує повторної доменної зміни; зберігає вже сформований UserUpdated.
    ///
    /// (Does not repeat a domain mutation; it persists the recorded UserUpdated.)
    /// </remarks>
    internal sealed class UpdateUserHandler
        : IRequestHandler<AggregateChangeRequest<UserUpdated>>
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
        /// </param>і
        public UpdateUserHandler(IUserWriteRepository userWriteRepository)
        {
            _userWriteRepository = userWriteRepository;
        }

        /// <summary>
        /// Передає зафіксовані поля зміни користувача репозиторію.
        ///
        /// (Passes the recorded user change fields to the repository.)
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
            AggregateChangeRequest<UserUpdated> change,
            CancellationToken cancellationToken = default)
        {
            await _userWriteRepository.UpdateUserAsync(change.AggregateChange, cancellationToken);
        }
    }
}
