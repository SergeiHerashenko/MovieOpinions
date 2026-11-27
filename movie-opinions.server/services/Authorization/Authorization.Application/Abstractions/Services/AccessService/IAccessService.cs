using Authorization.Application.Services.Access.Models;
using Authorization.Domain.Users.Aggregate;

namespace Authorization.Application.Abstractions.Services.AccessService
{
    /// <summary>
    /// Координує перевірки доступу для сценарію, вибраного типом маркера.
    ///
    /// (Coordinates access checks for the workflow selected by the marker type.)
    /// </summary>
    /// <remarks>
    /// Кроки працюють з одним агрегатом у пам’яті; викликаючий сценарій відповідає за збереження змін.
    ///
    /// (Steps operate on the same in-memory aggregate; the calling workflow is responsible for persistence.)
    /// </remarks>
    /// <typeparam name="TMarker">
    /// Маркер сценарію, що визначає набір перевірок доступу.
    ///
    /// (The workflow marker selecting the access-check steps.)
    /// </typeparam>
    public interface IAccessService<TMarker>
    {
        /// <summary>
        /// Виконує кроки доступу за пріоритетом і зберігає ознаку змін попередніх кроків.
        ///
        /// (Runs access steps by priority and preserves the change flag from earlier steps.)
        /// </summary>
        /// <remarks>
        /// При першій відмові повертає її помилки й деталі, доповнивши ознакою раніших змін. Сам сервіс не зберігає
        /// агрегат.
        ///
        /// (At the first failure, returns its errors and details while retaining any earlier change flag. The service
        /// does not persist the aggregate.)
        /// </remarks>
        /// <param name="user">
        /// Завантажений агрегат користувача.
        ///
        /// (The loaded user aggregate.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Дозвіл або відмова в доступі з ознакою змін користувача.
        ///
        /// (An access approval or denial with the user-change flag.)
        /// </returns>
        Task<AccessCheckResult> CheckUserAccessAsync(
            User user,
            CancellationToken cancellationToken = default);
    }
}
