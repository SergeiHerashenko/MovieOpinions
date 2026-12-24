using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.Users.ValueObjects;

namespace Authorization.Application.Abstractions.Persistence.ReadRepositories
{
    /// <summary>
    /// Визначає контракт читання даних користувачів без блокування для запису.
    ///
    /// (Defines the user data read contract without acquiring a write lock.)
    /// </summary>
    public interface IUserReadRepository
    {
        /// <summary>
        /// Завантажує користувача за доменним логіном без блокування для запису.
        ///
        /// (Loads a user by domain login without acquiring a write lock.)
        /// </summary>
        /// <param name="login">
        /// Перевірений доменний логін користувача.
        ///
        /// (The validated domain user login.)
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
        /// Отриманий стан не призначений для виконання змін, що потребують блокування.
        ///
        /// (The loaded state is not intended for changes requiring a lock.)
        /// </remarks>
        Task<User?> GetUserByLoginAsync(Login login, CancellationToken cancellationToken = default);

        /// <summary>
        /// Завантажує користувача за доменним ідентифікатором без блокування для запису.
        ///
        /// (Loads a user by domain identifier without acquiring a write lock.)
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
        /// Бан або статус видалення не є фільтром завантаження. Отриманий стан не призначений для змін, що
        /// потребують блокування.
        ///
        /// (A ban or deletion status does not filter user loading. The loaded state is not intended for changes
        /// requiring a lock.)
        /// </remarks>
        Task<User?> GetUserByIdAsync(UserId userId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Перевіряє наявність запису користувача з указаним логіном.
        ///
        /// (Checks whether a user record with the specified login exists.)
        /// </summary>
        /// <param name="login">
        /// Перевірений доменний логін користувача.
        ///
        /// (The validated domain user login.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// true, якщо запис існує; інакше false.
        ///
        /// (true if the record exists; otherwise false.)
        /// </returns>
        /// <remarks>
        /// Попередня перевірка не гарантує унікальність логіна під час подальшого створення користувача.
        ///
        /// (A preliminary check does not guarantee login uniqueness during subsequent user creation.)
        /// </remarks>
        Task<bool> ExistsByLoginAsync(Login login, CancellationToken cancellationToken = default);
    }
}
