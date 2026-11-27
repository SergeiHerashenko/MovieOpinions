using Authorization.Domain.Users.Entities.UsersDeletion;

namespace Authorization.Application.Abstractions.Persistence.WriteRepositories
{
    /// <summary>
    /// Визначає збереження змін стану видалення користувача.
    ///
    /// (Defines persistence of changes to a user deletion record.)
    /// </summary>
    public interface IUserDeletionWriteRepository
    {
        /// <summary>
        /// Зберігає оновлений стан запису видалення користувача.
        ///
        /// (Persists the updated state of a user deletion record.)
        /// </summary>
        /// <param name="entity">
        /// Доменна сутність із даними для збереження.
        ///
        /// (The domain entity containing the data to persist.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        Task UpdateUserDeletionAsync(
            UserDeletion entity,
            CancellationToken cancellationToken = default);
    }
}
