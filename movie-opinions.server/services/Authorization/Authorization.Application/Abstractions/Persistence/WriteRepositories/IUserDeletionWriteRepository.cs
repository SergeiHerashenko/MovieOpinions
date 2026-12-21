using Authorization.Domain.Users.Entities.UsersDeletion;

namespace Authorization.Application.Abstractions.Persistence.WriteRepositories
{
    /// <summary>
    /// Визначає контракт запису стану видалення користувача.
    ///
    /// (Defines the user-deletion state write contract.)
    /// </summary>
    /// <remarks>
    /// Операція зі сховищем належить транзакції викликача.
    ///
    /// (The storage operation belongs to the caller's transaction.)
    /// </remarks>
    public interface IUserDeletionWriteRepository
    {
        /// <summary>
        /// Зберігає змінений стан сутності видалення.
        ///
        /// (Persists the changed deletion entity state.)
        /// </summary>
        /// <param name="entity">
        /// Сутність видалення зі станом для збереження.
        ///
        /// (The deletion entity containing the state to persist.)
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
        Task UpdateUserDeletionAsync(UserDeletion entity, CancellationToken cancellationToken = default);
    }
}
