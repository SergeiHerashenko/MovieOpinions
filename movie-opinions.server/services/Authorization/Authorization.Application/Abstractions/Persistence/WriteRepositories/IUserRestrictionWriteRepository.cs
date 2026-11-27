using Authorization.Domain.Users.Entities.UsersRestriction;

namespace Authorization.Application.Abstractions.Persistence.WriteRepositories
{
    /// <summary>
    /// Визначає створення й оновлення записів обмежень користувача.
    ///
    /// (Defines creation and updates of user restriction records.)
    /// </summary>
    public interface IUserRestrictionWriteRepository
    {
        /// <summary>
        /// Зберігає новий запис доменного обмеження користувача в поточній транзакції.
        ///
        /// (Persists a new domain user restriction in the current transaction.)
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
        Task CreateRestrictionAsync(
            UserRestriction entity,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Зберігає оновлений стан наявного обмеження користувача в поточній транзакції.
        ///
        /// (Persists an existing user restriction’s updated state in the current transaction.)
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
        Task UpdateRestrictionAsync(
            UserRestriction entity,
            CancellationToken cancellationToken = default);
    }
}
