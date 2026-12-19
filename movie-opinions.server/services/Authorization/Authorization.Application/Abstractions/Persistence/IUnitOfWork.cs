namespace Authorization.Application.Abstractions.Persistence
{
    /// <summary>
    /// Визначає межу транзакційної роботи із даними одного сервісу.
    ///
    /// (Defines the transactional boundary for a single service’s data operations.)
    /// </summary>
    /// <remarks>
    /// Повернений прикладним делегатом Result.Failure сам по собі
    /// не визначає політику rollback. Реалізація відповідає
    /// за завершення транзакції.
    ///
    /// (A Result.Failure returned by the application delegate does not itself define rollback policy. The
    /// implementation owns transaction completion.)
    /// </remarks>
    public interface IUnitOfWork
    {
        /// <summary>
        /// Виконує делегат у межах транзакції без повернення значення.
        ///
        /// (Executes a delegate within a transaction without returning a value.)
        /// </summary>
        /// <param name="action">
        /// Делегат, який виконується в межах транзакції.
        ///
        /// (The delegate executed within the transaction.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The cancellation token.)
        /// </param>
        /// <returns>
        /// Завдання виконання та завершення транзакції.
        ///
        /// (The transaction execution and completion task.)
        /// </returns>
        Task ExecuteAsync(Func<CancellationToken, Task> action, CancellationToken cancellationToken = default);

        /// <summary>
        /// Виконує делегат у межах транзакції та повертає його результат.
        ///
        /// (Executes a delegate within a transaction and returns its result.)
        /// </summary>
        /// <typeparam name="TResult">
        /// Тип результату делегата.
        ///
        /// (The type of the delegate result.)
        /// </typeparam>
        /// <param name="action">
        /// Делегат, який виконується в межах транзакції.
        ///
        /// (The delegate executed within the transaction.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The cancellation token.)
        /// </param>
        /// <returns>
        /// Результат делегата після успішного завершення транзакції.
        ///
        /// (The delegate result after successful transaction completion.)
        /// </returns>
        Task<TResult> ExecuteAsync<TResult>(
            Func<CancellationToken, Task<TResult>> action,
            CancellationToken cancellationToken = default);
    }
}
