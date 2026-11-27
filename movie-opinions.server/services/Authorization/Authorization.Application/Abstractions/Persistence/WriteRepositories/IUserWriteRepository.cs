using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Users.Aggregate;

namespace Authorization.Application.Abstractions.Persistence.WriteRepositories
{
    /// <summary>
    /// Надає доступ до облікових записів для сценаріїв зміни стану.
    ///
    /// (Provides access to user accounts for state-changing use cases.)
    /// </summary>
    public interface IUserWriteRepository
    {
        /// <summary>
        /// Перевіряє наявність облікового запису із заданим доменним логіном.
        ///
        /// (Checks whether an account exists for the supplied domain login.)
        /// </summary>
        Task<bool> ExistsByLoginAsync(
            Login login,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Завантажує агрегат користувача за логіном із блокуванням для зміни стану.
        ///
        /// (Loads a user aggregate by login with a lock for state changes.)
        /// </summary>
        /// <remarks>
        /// Викликається всередині UnitOfWork. Блокування та подальші записи мають належати одній транзакції.
        ///
        /// (Called within a UnitOfWork. The lock and subsequent writes must belong to the same transaction.)
        /// </remarks>
        /// <param name="login">
        /// Доменний логін користувача.
        ///
        /// (The user domain login.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Завантажений агрегат або null, якщо користувача немає.
        ///
        /// (The loaded aggregate, or null when the user does not exist.)
        /// </returns>
        Task<User?> GetByLoginForUpdateAsync(
            Login login,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Зберігає новий обліковий запис користувача в поточній транзакції.
        ///
        /// (Persists a new user account in the current transaction.)
        /// </summary>
        /// <remarks>
        /// Пов’язані зміни агрегату зберігаються окремими обробниками в тій самій транзакції.
        ///
        /// (Related aggregate changes are persisted by separate handlers in the same transaction.)
        /// </remarks>
        Task CreateUserAsync(
            User entity,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Зберігає оновлені поля кореня агрегату користувача в поточній транзакції.
        ///
        /// (Persists the updated user aggregate-root fields within the current transaction.)
        /// </summary>
        /// <remarks>
        /// Зміни вкладених сутностей передаються окремим обробникам AggregateChanges у тій самій транзакції.
        ///
        /// (Child-entity changes are sent to separate AggregateChanges handlers within the same transaction.)
        /// </remarks>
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
        Task UpdateUserAsync(
            User entity,
            CancellationToken cancellationToken = default);
    }
}
