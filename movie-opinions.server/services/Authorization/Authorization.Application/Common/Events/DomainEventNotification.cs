using Authorization.Domain.Common.Models.Interfaces;
using MediatR;

namespace Authorization.Application.Common.Events
{
    /// <summary>
    /// Обгортає доменну подію в MediatR-сповіщення для передавання прикладним обробникам.
    ///
    /// (Wraps a domain event in a MediatR notification for application handlers.)
    /// </summary>
    /// <typeparam name="TEvent">
    /// Тип доменної події.
    ///
    /// (The domain event type.)
    /// </typeparam>
    public class DomainEventNotification<TEvent> : INotification
        where TEvent : IDomainEvent
    {
        /// <summary>
        /// Початкова доменна подія.
        ///
        /// (The original domain event.)
        /// </summary>
        public TEvent DomainEvent { get; }

        /// <summary>
        /// Створює обгортку переданої доменної події.
        ///
        /// (Creates a wrapper for the supplied domain event.)
        /// </summary>
        /// <param name="domainEvent">
        /// Доменна подія для публікації.
        ///
        /// (The domain event to publish.)
        /// </param>
        public DomainEventNotification(TEvent domainEvent)
        {
            DomainEvent = domainEvent;
        }
    }
}
