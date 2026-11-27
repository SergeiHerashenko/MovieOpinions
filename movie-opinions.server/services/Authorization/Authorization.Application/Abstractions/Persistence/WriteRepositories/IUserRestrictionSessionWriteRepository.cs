using Authorization.Domain.Users.Entities.UsersRestrictionSession;
using Authorization.Domain.Users.Entities.UsersRestrictionSession.ValueObjects;

namespace Authorization.Application.Abstractions.Persistence.WriteRepositories
{
    /// <summary>
    /// Визначає створення та видалення сесій обмежень користувача.
    ///
    /// (Defines creation and deletion of user restriction sessions.)
    /// </summary>
    public interface IUserRestrictionSessionWriteRepository
    {
        /// <summary>
        /// Зберігає нову сесію обмежень у поточній транзакції.
        ///
        /// (Persists a new restriction session in the current transaction.)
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
        Task CreateRestrictionSessionAsync(
            UserRestrictionSession entity,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Видаляє сесію обмежень за її ідентифікатором у поточній транзакції.
        ///
        /// (Deletes a restriction session by its identifier in the current transaction.)
        /// </summary>
        /// <param name="userRestrictionSessionId">
        /// Ідентифікатор сесії обмежень для видалення.
        ///
        /// (The identifier of the restriction session to delete.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        Task DeleteRestrictionSessionAsync(
            UserRestrictionSessionId userRestrictionSessionId,
            CancellationToken cancellationToken = default);
    }
}
