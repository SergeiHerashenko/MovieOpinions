using Authorization.Domain.Common.Models.Interfaces;
using MediatR;

namespace Authorization.Application.Common.AggregateChanges
{
    /// <summary>
    /// Адаптує зміну агрегату до запиту MediatR для її збереження.
    ///
    /// (Adapts an aggregate change to a MediatR request for persistence.)
    /// </summary>
    /// <remarks>
    /// На відміну від доменного сповіщення, передається через Send конкретному обробнику зміни.
    ///
    /// (Unlike a domain notification, it is sent through Send to the specific change handler.)
    /// </remarks>
    public sealed class AggregateChangeRequest<TChange> : IRequest
        where TChange : IAggregateChange
    {
        /// <summary>
        /// Початкова зміна агрегату, яку має обробити запит.
        ///
        /// (The original aggregate change to be handled by the request.)
        /// </summary>
        public TChange AggregateChange { get; }

        /// <summary>
        /// Зберігає початкову зміну агрегату для передавання обробнику MediatR.
        ///
        /// (Stores the original aggregate change for dispatch to its MediatR handler.)
        /// </summary>
        public AggregateChangeRequest(TChange aggregateChange)
        {
            AggregateChange = aggregateChange;
        }
    }
}
