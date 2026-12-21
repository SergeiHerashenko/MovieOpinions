using Authorization.Application.Abstractions.Services.AccessService;
using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Application.Services.AccessServices.Models;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Users.Aggregate;

namespace Authorization.Application.Services.AccessServices
{
    /// <summary>
    /// Виконує послідовність перевірок доступу для заданого сценарію.
    ///
    /// (Runs a sequence of access checks for the specified workflow.)
    /// </summary>
    /// <typeparam name="TMarker">
    /// Маркер сценарію, що визначає набір кроків.
    ///
    /// (The workflow marker selecting the step set.)
    /// </typeparam>
    /// <remarks>
    /// Зупиняється на першій відмові. Не зберігає зміни агрегату.
    ///
    /// (Stops at the first denial. Does not persist aggregate changes.)
    /// </remarks>
    internal sealed class AccessService<TMarker> : IAccessService<TMarker>
    {
        private readonly IReadOnlyList<IAccessStep<TMarker>> _steps;

        /// <summary>
        /// Матеріалізує впорядкований набір кроків.
        ///
        /// (Materializes the ordered step set.)
        /// </summary>
        /// <param name="steps">
        /// Кроки, зареєстровані для маркера сценарію.
        ///
        /// (The steps registered for the workflow marker.)
        /// </param>
        /// <exception cref="ApplicationDataInconsistencyException">
        /// Не зареєстровано жодного кроку.
        ///
        /// (No steps are registered.)
        /// </exception>
        public AccessService(IEnumerable<IAccessStep<TMarker>> steps)
        {
            _steps = steps.OrderBy(step => step.Priority).ToArray();

            if (_steps.Count == 0)
            {
                throw ApplicationDataInconsistencyException.Empty<AccessService<TMarker>>(
                    nameof(_steps),
                    OperationType.Create,
                    $"No access steps registered for '{typeof(TMarker).Name}'."
                );
            }
        }

        /// <summary>
        /// Виконує кроки за зростанням пріоритету.
        ///
        /// (Runs the steps in ascending priority order.)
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
        /// Перша відмова або дозвіл після всіх перевірок.
        ///
        /// (The first denial or permission after all checks.)
        /// </returns>
        public AccessCheckResult<Guid> CheckUserAccess(User user, DateTimeOffset now)
        {
            foreach (var step in _steps)
            {
                var result = step.Execute(user, now);

                if (result.OperationResult.IsFailure)
                {
                    return result;
                }
            }

            return AccessCheckResult<Guid>.Allowed();
        }
    }
}
