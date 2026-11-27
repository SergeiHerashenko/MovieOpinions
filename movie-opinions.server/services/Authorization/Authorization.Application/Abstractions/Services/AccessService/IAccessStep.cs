using Authorization.Application.Services.Access.Models;
using Authorization.Domain.Users.Aggregate;

namespace Authorization.Application.Abstractions.Services.AccessService
{
    /// <summary>
    /// Визначає окремий крок перевірки доступу в позначеному сценарії.
    ///
    /// (Defines an individual access-check step in the marked workflow.)
    /// </summary>
    /// <typeparam name="TMarker">
    /// Маркер сценарію, що визначає набір перевірок доступу.
    ///
    /// (The workflow marker selecting the access-check steps.)
    /// </typeparam>
    public interface IAccessStep<TMarker>
    {
        /// <summary>
        /// Порядок виконання кроку; менше значення виконується раніше.
        ///
        /// (The step execution order; lower values run first.)
        /// </summary>
        int Priority { get; }

        /// <summary>
        /// Виконує перевірку доступу для переданого агрегату та часу.
        ///
        /// (Runs an access check for the supplied aggregate and timestamp.)
        /// </summary>
        /// <param name="user">
        /// Завантажений агрегат користувача.
        ///
        /// (The loaded user aggregate.)
        /// </param>
        /// <param name="now">
        /// Спільний для кроків час перевірки доступу.
        ///
        /// (The access-check timestamp shared by the steps.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Результат кроку, додаткові деталі та ознака змін користувача.
        ///
        /// (The step result, additional details, and user-change flag.)
        /// </returns>
        Task<AccessCheckResult> ExecuteAsync(
            User user,
            DateTimeOffset now,
            CancellationToken cancellationToken = default);
    }
}
