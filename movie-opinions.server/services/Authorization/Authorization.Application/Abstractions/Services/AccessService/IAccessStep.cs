using Authorization.Application.Services.AccessServices.Models;
using Authorization.Domain.Users.Aggregate;

namespace Authorization.Application.Abstractions.Services.AccessService
{
    /// <summary>
    /// Визначає окремий крок перевірки доступу.
    ///
    /// (Defines an individual access-check step.)
    /// </summary>
    /// <typeparam name="TMarker">
    /// Маркер сценарію, що визначає набір кроків.
    ///
    /// (The workflow marker selecting the step set.)
    /// </typeparam>
    public interface IAccessStep<TMarker>
    {
        /// <summary>
        /// Пріоритет виконання; менше значення виконується раніше.
        ///
        /// (Execution priority; smaller values run first.)
        /// </summary>
        int Priority { get; }

        /// <summary>
        /// Виконує перевірку за одним правилом доступу.
        ///
        /// (Evaluates one access rule.)
        /// </summary>
        /// <param name="user">
        /// Агрегат користувача.
        ///
        /// (The user aggregate.)
        /// </param>
        /// <param name="now">
        /// Час поточної операції.
        ///
        /// (The current operation time.)
        /// </param>
        /// <returns>
        /// Дозвіл або відмова з деталями.
        ///
        /// (Permission or denial with details.)
        /// </returns>
        /// <remarks>
        /// Доменні зміни записуються в агрегаті, без звернення до сховища.
        ///
        /// (Domain changes are recorded on the aggregate without storage
        /// access.)
        /// </remarks>
        AccessCheckResult<Guid> Execute(User user, DateTimeOffset now);
    }
}
