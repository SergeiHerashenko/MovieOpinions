using Authorization.Domain.Common.Models.Interfaces;

namespace Authorization.Application.Abstractions.AggregateChanges
{
    /// <summary>
    /// Визначає диспетчеризацію доменних змін агрегатів до обробників збереження.
    ///
    /// (Defines dispatch of domain aggregate changes to persistence handlers.)
    /// </summary>
    /// <remarks>
    /// Межу транзакції визначає викликач; пакет змін має оброблятися послідовно у переданому порядку.
    ///
    /// (The caller owns the transaction boundary;
    /// the change batch must be handled sequentially in the supplied order.)
    /// </remarks>
    public interface IAggregateChangesDispatcher
    {
        /// <summary>
        /// Передає одну зміну агрегату відповідному обробнику.
        ///
        /// (Dispatches one aggregate change to its handler.)
        /// </summary>
        /// <param name="aggregateChange">
        /// Зміна агрегату для збереження.
        ///
        /// (The aggregate change to persist.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The cancellation token.)
        /// </param>
        /// <returns>
        /// Завдання диспетчеризації.
        ///
        /// (The dispatch task.)
        /// </returns>
        Task DispatchAsync(IAggregateChange aggregateChange, CancellationToken cancellationToken = default);

        /// <summary>
        /// Послідовно передає пакет змін агрегату обробникам збереження.
        ///
        /// (Dispatches a batch of aggregate changes in sequence to persistence handlers.)
        /// </summary>
        /// <param name="aggregateChanges">
        /// Упорядковані зміни агрегату.
        ///
        /// (The ordered aggregate changes.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The cancellation token.)
        /// </param>
        /// <returns>
        /// Завдання обробки пакета.
        ///
        /// (The batch dispatch task.)
        /// </returns>
        Task DispatchAsync(
            IReadOnlyCollection<IAggregateChange> aggregateChanges,
            CancellationToken cancellationToken = default);
    }
}
