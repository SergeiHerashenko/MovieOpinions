using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Application.Services.OperationResult;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Exceptions.Enums;

namespace Authorization.Application.Services.Access.Models
{
    /// <summary>
    /// Поєднує результат перевірки доступу з конкретними деталями або NoAccessDetails.
    /// </summary>
    public sealed class AccessCheckResult
    {
        /// <summary>
        /// Результат перевірки та ознака того, чи були зміни користувача.
        ///
        /// (The check result and the flag indicating whether the user changed.)
        /// </summary>
        public UserOperationResult Operation { get; }

        /// <summary>
        /// Конкретні деталі відмови або NoAccessDetails.Instance; значення не дорівнює null.
        ///
        /// (Concrete denial details or NoAccessDetails.Instance; the value is never null.)
        /// </summary>
        public IAccessDetails Details { get; }

        /// <summary>
        /// Поєднує ненульовий результат операції з ненульовою моделлю деталей.
        ///
        /// (Combines a non-null operation result with a non-null details model.)
        /// </summary>
        /// <param name="operation">
        /// Результат операції з ознакою змін користувача.
        ///
        /// (The operation result and its user-change flag.)
        /// </param>
        /// <param name="details">
        /// Конкретні дані відмови у доступі.
        ///
        /// (The concrete access-denial details.)
        /// </param>
        /// <exception cref="ApplicationDataInconsistencyException">
        /// Результат операції або деталі дорівнюють null.
        ///
        /// (The operation result or details are null.)
        /// </exception>
        private AccessCheckResult(
            UserOperationResult operation,
            IAccessDetails details)
        {
            if (operation is null)
            {
                throw ApplicationDataInconsistencyException.Empty<AccessCheckResult>(
                    nameof(operation),
                    OperationType.Create
                );
            }

            if (details is null)
            {
                throw ApplicationDataInconsistencyException.Empty<AccessCheckResult>(
                    nameof(details),
                    OperationType.Create
                );
            }

            Operation = operation;
            Details = details;
        }

        /// <summary>
        /// Створює результат дозволу доступу без ознаки змін користувача.
        ///
        /// (Creates an access-approval result reporting no user changes.)
        /// </summary>
        public static AccessCheckResult Allowed()
            => new(
                UserOperationResult.Success(),
                details: NoAccessDetails.Instance
            );

        /// <summary>
        /// Створює результат дозволу доступу з ознакою змін користувача.
        ///
        /// (Creates an access-approval result reporting user changes.)
        /// </summary>
        public static AccessCheckResult AllowedWithChanges()
            => new(
                UserOperationResult.SuccessWithChanges(),
                details: NoAccessDetails.Instance
            );

        /// <summary>
        /// Створює невдалий результат перевірки без додаткових деталей без ознаки змін користувача.
        ///
        /// (Creates a failed access-check result without additional details reporting no user changes.)
        /// </summary>
        /// <param name="error">
        /// Очікувана помилка операції.
        ///
        /// (The expected operation error.)
        /// </param>
        public static AccessCheckResult Failure(Error error)
            => new(
                UserOperationResult.Failure(error),
                details: NoAccessDetails.Instance
            );

        /// <summary>
        /// Створює невдалий результат перевірки без додаткових деталей без ознаки змін користувача.
        ///
        /// (Creates a failed access-check result without additional details reporting no user changes.)
        /// </summary>
        /// <param name="errors">
        /// Колекція очікуваних помилок операції.
        ///
        /// (The collection of expected operation errors.)
        /// </param>
        public static AccessCheckResult Failure(IEnumerable<Error> errors)
            => new(
                UserOperationResult.Failure(errors),
                details: NoAccessDetails.Instance
            );

        /// <summary>
        /// Створює невдалий результат перевірки без додаткових деталей з ознакою змін користувача.
        ///
        /// (Creates a failed access-check result without additional details reporting user changes.)
        /// </summary>
        /// <param name="error">
        /// Очікувана помилка операції.
        ///
        /// (The expected operation error.)
        /// </param>
        public static AccessCheckResult FailureWithChanges(Error error)
            => new(
                UserOperationResult.FailureWithChanges(error),
                details: NoAccessDetails.Instance
            );

        /// <summary>
        /// Створює невдалий результат перевірки без додаткових деталей з ознакою змін користувача.
        ///
        /// (Creates a failed access-check result without additional details reporting user changes.)
        /// </summary>
        /// <param name="errors">
        /// Колекція очікуваних помилок операції.
        ///
        /// (The collection of expected operation errors.)
        /// </param>
        public static AccessCheckResult FailureWithChanges(IEnumerable<Error> errors)
            => new(
                UserOperationResult.FailureWithChanges(errors),
                details: NoAccessDetails.Instance
            );

        /// <summary>
        /// Створює відмову доступу з конкретними деталями без ознаки змін користувача.
        ///
        /// (Creates an access denial with concrete details reporting no user changes.)
        /// </summary>
        /// <param name="error">
        /// Очікувана помилка операції.
        ///
        /// (The expected operation error.)
        /// </param>
        /// <param name="details">
        /// Конкретні дані відмови у доступі.
        ///
        /// (The concrete access-denial details.)
        /// </param>
        /// <exception cref="ApplicationDataInconsistencyException">
        /// Деталі дорівнюють null.
        ///
        /// (The details are null.)
        /// </exception>
        /// <exception cref="ApplicationInvalidOperationException">
        /// Замість конкретних деталей передано NoAccessDetails.
        ///
        /// (NoAccessDetails was supplied instead of concrete details.)
        /// </exception>
        public static AccessCheckResult Denied(
            Error error,
            IAccessDetails details)
            => CreateDenied(
                UserOperationResult.Failure(error),
                details
            );

        /// <summary>
        /// Створює відмову доступу з конкретними деталями з ознакою змін користувача.
        ///
        /// (Creates an access denial with concrete details reporting user changes.)
        /// </summary>
        /// <param name="error">
        /// Очікувана помилка операції.
        ///
        /// (The expected operation error.)
        /// </param>
        /// <param name="details">
        /// Конкретні дані відмови у доступі.
        ///
        /// (The concrete access-denial details.)
        /// </param>
        /// <exception cref="ApplicationDataInconsistencyException">
        /// Деталі дорівнюють null.
        ///
        /// (The details are null.)
        /// </exception>
        /// <exception cref="ApplicationInvalidOperationException">
        /// Замість конкретних деталей передано NoAccessDetails.
        ///
        /// (NoAccessDetails was supplied instead of concrete details.)
        /// </exception>
        public static AccessCheckResult DeniedWithChanges(
            Error error,
            IAccessDetails details)
            => CreateDenied(
                UserOperationResult.FailureWithChanges(error),
                details
            );

        /// <summary>
        /// Повертає результат із встановленою ознакою змін, зберігаючи його помилки та деталі.
        ///
        /// (Returns a result with the change flag set while preserving its errors and details.)
        /// </summary>
        /// <returns>
        /// Поточний екземпляр, якщо ознака вже встановлена; інакше новий результат з тими самими даними.
        ///
        /// (The current instance when the flag is already set; otherwise a new result containing the same data.)
        /// </returns>
        public AccessCheckResult WithUserChanges()
        {
            if (Operation.UserChanged)
            {
                return this;
            }

            var operation = Operation.OperationResult.IsSuccess
                ? UserOperationResult.SuccessWithChanges()
                : UserOperationResult.FailureWithChanges(
                    Operation.OperationResult.Errors
                );

            return new AccessCheckResult(
                operation,
                Details
            );
        }

        /// <summary>
        /// Формує відмову з конкретними деталями, відхиляючи NoAccessDetails.
        ///
        /// (Builds a denial with concrete details, rejecting NoAccessDetails.)
        /// </summary>
        /// <param name="operation">
        /// Результат операції з ознакою змін користувача.
        ///
        /// (The operation result and its user-change flag.)
        /// </param>
        /// <param name="details">
        /// Конкретні дані відмови у доступі.
        ///
        /// (The concrete access-denial details.)
        /// </param>
        /// <exception cref="ApplicationDataInconsistencyException">
        /// Деталі дорівнюють null.
        ///
        /// (The details are null.)
        /// </exception>
        /// <exception cref="ApplicationInvalidOperationException">
        /// Передано NoAccessDetails.
        ///
        /// (NoAccessDetails was supplied.)
        /// </exception>
        private static AccessCheckResult CreateDenied(
            UserOperationResult operation,
            IAccessDetails details)
        {
            if (details is NoAccessDetails)
            {
                throw ApplicationInvalidOperationException.UnsupportedValue<AccessCheckResult>(
                    nameof(details),
                    OperationType.Create,
                    message: "An access denial with details requires a specific details model."
                );
            }

            return new AccessCheckResult(
                operation,
                details
            );
        }
    }
}
