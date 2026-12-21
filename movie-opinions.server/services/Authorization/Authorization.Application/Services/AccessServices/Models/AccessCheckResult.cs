using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Application.Services.AccessServices.Models.Interfaces;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Results;

namespace Authorization.Application.Services.AccessServices.Models
{
    /// <summary>
    /// Містить результат перевірки доступу та її додаткові деталі.
    ///
    /// (Contains the access-check result and its additional details.)
    /// </summary>
    /// <typeparam name="TId">
    /// Тип скалярного значення ідентифікатора.
    ///
    /// (The scalar identifier value type.)
    /// </typeparam>
    public sealed class AccessCheckResult<TId>
    {
        /// <summary>
        /// Результат дозволу або відмови з діагностичними помилками.
        ///
        /// (Permission or denial result with diagnostic errors.)
        /// </summary>
        public Result OperationResult { get; }

        /// <summary>
        /// Деталі перевірки або модель їх відсутності.
        ///
        /// (Access-check details or the no-details model.)
        /// </summary>
        public IAccessDetails<TId> Details { get; }

        /// <summary>
        /// Створює результат із обов’язковими моделями.
        ///
        /// (Creates a result with the required models.)
        /// </summary>
        /// <param name="operationResult">
        /// Результат операції перевірки.
        ///
        /// (The access-check operation result.)
        /// </param>
        /// <param name="details">
        /// Деталі або модель їх відсутності.
        ///
        /// (Details or the no-details model.)
        /// </param>
        /// <exception cref="ApplicationDataInconsistencyException">
        /// Не передано обов’язкові дані.
        ///
        /// (Required data was not supplied.)
        /// </exception>
        private AccessCheckResult(Result operationResult, IAccessDetails<TId> details)
        {
            if (operationResult is null)
            {
                throw ApplicationDataInconsistencyException.Empty<AccessCheckResult<TId>>(
                    nameof(operationResult),
                    OperationType.Create
                );
            }

            if (details is null)
            {
                throw ApplicationDataInconsistencyException.Empty<AccessCheckResult<TId>>(
                    nameof(details),
                    OperationType.Create
                );
            }

            OperationResult = operationResult;
            Details = details;
        }

        /// <summary>
        /// Формує дозвіл без додаткових деталей.
        ///
        /// (Creates permission without additional details.)
        /// </summary>
        /// <returns>
        /// Успішний результат перевірки.
        ///
        /// (A successful access-check result.)
        /// </returns>
        public static AccessCheckResult<TId> Allowed()
            => new(Result.Success(), NoAccessDetails<TId>.Instance);

        /// <summary>
        /// Формує відмову з однією помилкою без деталей.
        ///
        /// (Creates a denial with one error and no details.)
        /// </summary>
        /// <param name="error">
        /// Діагностична помилка відмови.
        ///
        /// (The diagnostic rejection error.)
        /// </param>
        /// <returns>
        /// Результат відмови в доступі.
        ///
        /// (The access-denial result.)
        /// </returns>
        public static AccessCheckResult<TId> Denied(Error error)
            => new(Result.Failure(error), NoAccessDetails<TId>.Instance);

        /// <summary>
        /// Формує відмову з однією помилкою та деталями.
        ///
        /// (Creates a denial with one error and details.)
        /// </summary>
        /// <param name="error">
        /// Діагностична помилка відмови.
        ///
        /// (The diagnostic rejection error.)
        /// </param>
        /// <param name="details">
        /// Додаткові дані відмови в доступі.
        ///
        /// (Additional access-denial details.)
        /// </param>
        /// <returns>
        /// Результат відмови в доступі.
        ///
        /// (The access-denial result.)
        /// </returns>
        public static AccessCheckResult<TId> Denied(Error error, IAccessDetails<TId> details)
            => new(Result.Failure(error), details);

        /// <summary>
        /// Формує відмову з колекцією помилок без деталей.
        ///
        /// (Creates a denial with a collection of errors and no details.)
        /// </summary>
        /// <param name="errors">
        /// Колекція діагностичних помилок.
        ///
        /// (The collection of diagnostic errors.)
        /// </param>
        /// <returns>
        /// Результат відмови в доступі.
        ///
        /// (The access-denial result.)
        /// </returns>
        public static AccessCheckResult<TId> Denied(IEnumerable<Error> errors)
            => new(Result.Failure(errors), NoAccessDetails<TId>.Instance);

        /// <summary>
        /// Формує відмову з колекцією помилок та деталями.
        ///
        /// (Creates a denial with a collection of errors and details.)
        /// </summary>
        /// <param name="errors">
        /// Колекція діагностичних помилок.
        ///
        /// (The collection of diagnostic errors.)
        /// </param>
        /// <param name="details">
        /// Додаткові дані відмови в доступі.
        ///
        /// (Additional access-denial details.)
        /// </param>
        /// <returns>
        /// Результат відмови в доступі.
        ///
        /// (The access-denial result.)
        /// </returns>
        public static AccessCheckResult<TId> Denied(IEnumerable<Error> errors, IAccessDetails<TId> details)
            => new(Result.Failure(errors), details);
    }
}
