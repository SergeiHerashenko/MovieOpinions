using Authorization.Domain.Common.Models.Interfaces;
using MediatR;

namespace Authorization.Application.Common.Events
{
    /// <summary>
    /// Адаптує доменну подію до сповіщення MediatR.
    ///
    /// (Adapts a domain event to a MediatR notification.)
    /// </summary>
    /// <remarks>
    /// Обгортка дозволяє обробляти подію через MediatR без залежності Domain від MediatR.
    ///
    /// (The wrapper enables MediatR handlers without introducing a MediatR dependency into Domain.)
    /// </remarks>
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
        /// Зберігає подію для передавання обробникам MediatR.
        ///
        /// (Stores the event for delivery to MediatR handlers.)
        /// </summary>
        /// <param name="domainEvent">
        /// Доменна подія для обробки.
        /// 
        /// (The domain event to handle.)
        /// </param>
        public DomainEventNotification(TEvent domainEvent)
        {
            DomainEvent = domainEvent;
        }
    }
}
