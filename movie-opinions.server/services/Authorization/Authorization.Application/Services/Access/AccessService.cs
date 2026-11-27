using Authorization.Application.Abstractions.Clock;
using Authorization.Application.Abstractions.Services.AccessService;
using Authorization.Application.Services.Access.Models;
using Authorization.Domain.Users.Aggregate;

namespace Authorization.Application.Services.Access
{
    /// <summary>
    /// Послідовно виконує перевірки доступу та накопичує ознаку змін користувача.
    ///
    /// (Runs access checks in sequence and accumulates the user-change flag.)
    /// </summary>
    /// <remarks>
    /// Усі кроки отримують один екземпляр User і спільний час перевірки. Після першої відмови наступні кроки не
    /// виконуються.
    ///
    /// (All steps receive the same User instance and a shared check timestamp. Processing stops at the first
    /// failure.)
    /// </remarks>
    /// <typeparam name="TMarker">
    /// Маркер сценарію, що визначає набір перевірок доступу.
    ///
    /// (The workflow marker selecting the access-check steps.)
    /// </typeparam>
    public class AccessService<TMarker> : IAccessService<TMarker>
    {
        private readonly IEnumerable<IAccessStep<TMarker>> _accessSteps;
        private readonly IClock _clock;

        /// <summary>
        /// Приймає набір кроків доступу й джерело часу та впорядковує кроки за Priority.
        ///
        /// (Accepts the access steps and clock, and orders the steps by Priority.)
        /// </summary>
        /// <param name="accessSteps">
        /// Кроки перевірки, які впорядковуються за Priority.
        ///
        /// (The check steps, which are ordered by Priority.)
        /// </param>
        /// <param name="clock">
        /// Джерело часу прикладних операцій.
        ///
        /// (The clock used by application operations.)
        /// </param>
        public AccessService(
            IEnumerable<IAccessStep<TMarker>> accessSteps,
            IClock clock)
        {
            _accessSteps = accessSteps.OrderBy(c => c.Priority);
            _clock = clock;
        }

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
        public async Task<AccessCheckResult> CheckUserAccessAsync(
            User user,
            CancellationToken cancellationToken = default)
        {
            var userChanged = false;
            var now = _clock.UtcNow;

            foreach (var step in _accessSteps)
            {
                var result = await step.ExecuteAsync(
                    user,
                    now,
                    cancellationToken
                );

                userChanged |= result.Operation.UserChanged;

                if (result.Operation.OperationResult.IsFailure)
                {
                    return userChanged
                        ? result.WithUserChanges()
                        : result;
                }
            }

            return userChanged
                ? AccessCheckResult.AllowedWithChanges()
                : AccessCheckResult.Allowed();
        }
    }
}
