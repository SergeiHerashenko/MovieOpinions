using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.Users.AggregateChanges.Users;
using Authorization.Domain.Users.ValueObjects;

namespace Authorization.Application.Abstractions.Persistence.WriteRepositories
{
    /// <summary>
    /// Визначає контракт доступу до даних користувачів для сценаріїв запису.
    ///
    /// (Defines the user data access contract for write workflows.)
    /// </summary>
    public interface IUserWriteRepository
    {
        /// <summary>
        /// Перевіряє наявність користувача із заданим доменним логіном.
        ///
        /// (Checks whether a user with the supplied domain login exists.)
        /// </summary>
        /// <param name="login">
        /// Доменний логін користувача.
        ///
        /// (The domain user login.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The cancellation token.)
        /// </param>
        /// <returns>
        /// true, якщо запис існує; інакше false.
        ///
        /// (true if the record exists; otherwise false.)
        /// </returns>
        /// <remarks>
        /// Попередня перевірка не замінює остаточного забезпечення унікальності під час запису.
        ///
        /// (This preliminary check does not replace final uniqueness enforcement at persistence time.)
        /// </remarks>
        Task<bool> ExistsByLoginAsync(Login login, CancellationToken cancellationToken = default);

        /// <summary>
        /// Завантажує користувача за логіном із блокуванням для запису.
        ///
        /// (Loads a user by login with a lock for writing.)
        /// </summary>
        /// <param name="login">
        /// Доменний логін користувача.
        ///
        /// (The domain user login.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Знайдений агрегат або null за відсутності запису.
        ///
        /// (The loaded aggregate or null if no record exists.)
        /// </returns>
        /// <remarks>
        /// Завантажує потрібний стан дочірніх сутностей, не виключаючи
        /// видалення чи бан. Блокування діє в транзакції викликача.
        ///
        /// (Loads the required child state without excluding deletion or bans.
        /// The lock remains within the caller's transaction.)
        /// </remarks>
        Task<User?> GetByLoginForUpdateAsync(Login login, CancellationToken cancellationToken = default);

        /// <summary>
        /// Завантажує користувача за ідентифікатором із блокуванням для запису.
        ///
        /// (Loads a user by identifier with a lock for writing.)
        /// </summary>
        /// <param name="userId">
        /// Доменний ідентифікатор користувача.
        ///
        /// (The domain user identifier.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Знайдений агрегат або null за відсутності запису.
        ///
        /// (The loaded aggregate or null if no record exists.)
        /// </returns>
        /// <remarks>
        /// Блокування діє в транзакції викликача. Агрегат має містити
        /// необхідний поточний стан дочірніх сутностей. Для завершення
        /// сесій до колекції поточних токенів входять також токени зі
        /// збереженим статусом Active, строк дії яких уже сплив.
        /// Бан чи статус видалення не є фільтром завантаження користувача.
        ///
        /// (The lock remains within the caller's transaction. The aggregate
        /// must include the required current child state. For session
        /// termination, the current token collection also includes tokens
        /// whose stored status is Active but whose lifetime has elapsed.
        /// A ban or deletion status does not filter user loading.)
        /// </remarks>
        Task<User?> GetByIdForUpdateAsync(UserId userId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Зберігає основний запис створеного користувача.
        ///
        /// (Persists the primary record of a created user.)
        /// </summary>
        /// <param name="entity">
        /// Агрегат користувача.
        ///
        /// (The user aggregate.)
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
        /// Дочірні refresh-токени зберігаються окремо через їхні зміни агрегату.
        ///
        /// (Child refresh tokens are persisted separately through their aggregate changes.)
        /// </remarks>
        Task CreateUserAsync(User entity, CancellationToken cancellationToken = default);

        /// <summary>
        /// Застосовує записану зміну основного запису користувача.
        ///
        /// (Applies the recorded change to the primary user record.)
        /// </summary>
        /// <param name="entity">
        /// Зміна агрегату користувача.
        ///
        /// (The user aggregate change.)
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
        Task UpdateUserAsync(UserUpdated entity, CancellationToken cancellationToken = default);
    }
}
