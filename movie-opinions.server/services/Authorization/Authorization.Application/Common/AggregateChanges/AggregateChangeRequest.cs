using Authorization.Domain.Common.Models.Interfaces;
using MediatR;

namespace Authorization.Application.Common.AggregateChanges
{
    /// <summary>
    /// Обгортає типізовану зміну агрегату в MediatR-запит без значення відповіді.
    ///
    /// (Wraps a typed aggregate change in a MediatR request without a response value.)
    /// </summary>
    /// <typeparam name="TChange">
    /// Тип зміни агрегату.
    ///
    /// (The aggregate change type.)
    /// </typeparam>
    public sealed class AggregateChangeRequest<TChange> : IRequest
        where TChange : IAggregateChange
    {
        /// <summary>
        /// Доменна зміна, яку потрібно передати обробнику збереження.
        ///
        /// (The domain change to pass to the persistence handler.)
        /// </summary>
        public TChange AggregateChange { get; }

        /// <summary>
        /// Створює обгортку для переданої зміни агрегату.
        ///
        /// (Creates a wrapper for the supplied aggregate change.)
        /// </summary>
        /// <param name="aggregateChange">
        /// Доменна зміна агрегату.
        ///
        /// (The domain aggregate change.)
        /// </param>
        public AggregateChangeRequest(TChange aggregateChange)
        {
            AggregateChange = aggregateChange;
        }
    }
}
