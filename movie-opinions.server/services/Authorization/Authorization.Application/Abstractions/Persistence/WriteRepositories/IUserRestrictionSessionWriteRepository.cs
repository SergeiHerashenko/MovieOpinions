using Authorization.Domain.Users.Entities.UsersRestrictionSession;
using Authorization.Domain.Users.Entities.UsersRestrictionSession.ValueObjects;

namespace Authorization.Application.Abstractions.Persistence.WriteRepositories
{
    /// <summary>
    /// Визначає контракт запису сесій обмежень користувача.
    ///
    /// (Defines the user restriction-session write contract.)
    /// </summary>
    /// <remarks>
    /// Операція зі сховищем належить транзакції викликача.
    ///
    /// (The storage operation belongs to the caller's transaction.)
    /// </remarks>
    public interface IUserRestrictionSessionWriteRepository
    {
        /// <summary>
        /// Зберігає нову сесію обмежень.
        ///
        /// (Persists a new restriction session.)
        /// </summary>
        /// <param name="entity">
        /// Створена сесія обмежень.
        ///
        /// (The created restriction session.)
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
        Task CreateRestrictionSessionAsync(
            UserRestrictionSession entity,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Видаляє запис сесії обмежень за ідентифікатором.
        ///
        /// (Deletes a restriction-session record by identifier.)
        /// </summary>
        /// <param name="userRestrictionSessionId">
        /// Ідентифікатор сесії обмежень.
        ///
        /// (The restriction-session identifier.)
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
        /// Стан пов’язаних обмежень зберігається окремими змінами агрегату.
        ///
        /// (Related restriction state is persisted by separate aggregate
        /// changes.)
        /// </remarks>
        Task DeleteRestrictionSessionAsync(
            UserRestrictionSessionId userRestrictionSessionId,
            CancellationToken cancellationToken = default);
    }
}
