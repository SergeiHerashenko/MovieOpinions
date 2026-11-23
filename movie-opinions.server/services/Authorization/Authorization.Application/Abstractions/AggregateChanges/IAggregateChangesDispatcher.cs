using Authorization.Domain.Common.Models.Interfaces;

namespace Authorization.Application.Abstractions.AggregateChanges
{
    /// <summary>
    /// Передає зміни агрегату прикладним обробникам, які зберігають їх у поточній транзакції.
    ///
    /// (Dispatches aggregate changes to application handlers that persist them in the current transaction.)
    /// </summary>
    /// <remarks>
    /// Обробники використовують з’єднання та транзакцію викликача; помилка збереження має перервати операцію.
    ///
    /// (Handlers use the caller’s connection and transaction; a persistence failure must interrupt the
    /// operation.)
    /// </remarks>
    public interface IAggregateChangesDispatcher
    {
        /// <summary>
        /// Передає одну зміну агрегату відповідному обробнику та очікує завершення її збереження.
        ///
        /// (Dispatches one aggregate change to its handler and awaits persistence.)
        /// </summary>
        Task DispatchAsync(
            IAggregateChange aggregateChange,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Передає колекцію змін агрегату їхнім обробникам у межах поточної транзакції.
        ///
        /// (Dispatches a collection of aggregate changes to their handlers within the current transaction.)
        /// </summary>
        Task DispatchAsync(
            IReadOnlyCollection<IAggregateChange> aggregateChanges,
            CancellationToken cancellationToken = default);
    }
}
