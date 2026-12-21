using Authorization.Domain.Users.Entities.UsersRestriction;

namespace Authorization.Application.Abstractions.Persistence.WriteRepositories
{
    /// <summary>
    /// Визначає контракт запису обмежень користувача.
    ///
    /// (Defines the user-restriction write contract.)
    /// </summary>
    /// <remarks>
    /// Операція зі сховищем належить транзакції викликача.
    ///
    /// (The storage operation belongs to the caller's transaction.)
    /// </remarks>
    public interface IUserRestrictionWriteRepository
    {
        /// <summary>
        /// Зберігає нове обмеження користувача.
        ///
        /// (Persists a new user restriction.)
        /// </summary>
        /// <param name="entity">
        /// Створена сутність обмеження.
        ///
        /// (The created restriction entity.)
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
        Task CreateRestrictionAsync(UserRestriction entity, CancellationToken cancellationToken = default);

        /// <summary>
        /// Зберігає змінений стан обмеження.
        ///
        /// (Persists the changed restriction state.)
        /// </summary>
        /// <param name="entity">
        /// Сутність обмеження зі змінами.
        ///
        /// (The restriction entity containing changes.)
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
        Task UpdateRestrictionAsync(UserRestriction entity, CancellationToken cancellationToken = default);
    }
}
