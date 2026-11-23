namespace Authorization.Application.Abstractions.Persistence
{
    /// <summary>
    /// Об’єднує операції збереження в межах однієї транзакції.
    ///
    /// (Groups persistence operations within a single transaction.)
    /// </summary>
    /// <remarks>
    /// Репозиторії всередині операції мають використовувати спільні з’єднання і транзакцію.
    ///
    /// (Repositories within the operation must share its connection and transaction.)
    /// </remarks>
    public interface IUnitOfWork
    {
        /// <summary>
        /// Виконує передану асинхронну операцію в межах транзакції.
        ///
        /// (Executes the supplied asynchronous operation within a transaction.)
        /// </summary>
        Task ExecuteAsync(
            Func<CancellationToken, Task> action,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Виконує операцію в межах транзакції та повертає її результат.
        ///
        /// (Executes the operation within a transaction and returns its result.)
        /// </summary>
        /// <typeparam name="TResult">
        /// Тип значення, яке повертає операція.
        ///
        /// (The type of value returned by the operation.)
        /// </typeparam>
        Task<TResult> ExecuteAsync<TResult>(
            Func<CancellationToken, Task<TResult>> action,
            CancellationToken cancellationToken = default);
    }
}
