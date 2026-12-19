using Authorization.Domain.Common.Models.Interfaces;

namespace Authorization.Application.Abstractions.Events
{
    /// <summary>
    /// Визначає передавання доменних подій відповідним прикладним обробникам.
    ///
    /// (Defines dispatch of domain events to the corresponding application handlers.)
    /// </summary>
    /// <remarks>
    /// Для збережених змін сценарій викликає диспетчер після успішного завершення транзакції.
    ///
    /// (For persisted changes, the workflow invokes the dispatcher after successful transaction completion.)
    /// </remarks>
    public interface IDomainEventDispatcher
    {
        /// <summary>
        /// Передає одну доменну подію її обробникам.
        ///
        /// (Dispatches one domain event to its handlers.)
        /// </summary>
        /// <param name="domainEvent">
        /// Доменна подія для публікації.
        ///
        /// (The domain event to publish.)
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
        Task DispatchAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default);

        /// <summary>
        /// Передає колекцію доменних подій їхнім обробникам.
        ///
        /// (Dispatches a collection of domain events to their handlers.)
        /// </summary>
        /// <param name="domainEvents">
        /// Події для публікації.
        ///
        /// (The events to publish.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The cancellation token.)
        /// </param>
        /// <returns>
        /// Завдання диспетчеризації колекції.
        ///
        /// (The collection dispatch task.)
        /// </returns>
        Task DispatchAsync(
            IReadOnlyCollection<IDomainEvent> domainEvents,
            CancellationToken cancellationToken = default);
    }
}
