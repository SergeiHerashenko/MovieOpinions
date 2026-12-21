using Authorization.Application.Services.AccessServices.Models;
using Authorization.Domain.Users.Aggregate;

namespace Authorization.Application.Abstractions.Services.AccessService
{
    /// <summary>
    /// Визначає перевірку доступу користувача для прикладного сценарію.
    ///
    /// (Defines user access checking for an application workflow.)
    /// </summary>
    /// <typeparam name="TMarker">
    /// Маркер сценарію, що визначає набір кроків.
    ///
    /// (The workflow marker selecting the step set.)
    /// </typeparam>
    public interface IAccessService<TMarker>
    {
        /// <summary>
        /// Перевіряє доступ і повертає результат із деталями відмови.
        ///
        /// (Checks access and returns a result with denial details.)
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
        /// Перевірка може записати зміни агрегату; збереження належить
        /// викликачу.
        ///
        /// (The check may record aggregate changes; persistence belongs to the
        /// caller.)
        /// </remarks>
        AccessCheckResult<Guid> CheckUserAccess(User user, DateTimeOffset now);
    }
}
