using Authorization.Domain.Common.Models.Interfaces;

namespace Authorization.Application.Abstractions.Events
{
    /// <summary>
    /// Визначає передавання доменних подій їхнім обробникам.
    ///
    /// (Defines dispatching domain events to their handlers.)
    /// </summary>
    public interface IDomainEventDispatcher
    {
        /// <summary>
        /// Передає одну доменну подію її обробникам.
        ///
        /// (Dispatches a single domain event to its handlers.)
        /// </summary>
        Task DispatchAsync(
            IDomainEvent domainEvent,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Передає колекцію доменних подій їхнім обробникам.
        ///
        /// (Dispatches a collection of domain events to their handlers.)
        /// </summary>
        Task DispatchAsync(
            IReadOnlyCollection<IDomainEvent> domainEvents,
            CancellationToken cancellationToken = default);
    }
}
