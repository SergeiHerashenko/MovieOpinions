using Authorization.Application.Contracts.Notifications;
using Authorization.Domain.Common.Results;

namespace Authorization.Application.Abstractions.Communication
{
    /// <summary>
    /// Визначає контракт надсилання запитів на створення сповіщень.
    ///
    /// (Defines the contract for sending notification-creation requests.)
    /// </summary>
    /// <remarks>
    /// Рішення про вплив очікуваної відмови надсилання на сценарій приймає викликач.
    ///
    /// (The caller decides how an expected notification failure affects the workflow.)
    /// </remarks>
    public interface INotificationSender
    {
        /// <summary>
        /// Надсилає запит на створення сповіщення без додаткових даних.
        ///
        /// (Sends a notification-creation request without additional data.)
        /// </summary>
        /// <typeparam name="TId">
        /// Тип ідентифікатора пов’язаного запису.
        ///
        /// (The associated record identifier type.)
        /// </typeparam>
        /// <param name="notificationCommand">
        /// Контракт запиту сповіщення.
        ///
        /// (The notification request contract.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The cancellation token.)
        /// </param>
        /// <returns>
        /// Результат надсилання запиту або очікувані помилки.
        ///
        /// (The request submission result or expected errors.)
        /// </returns>
        Task<Result> SendCreateNotificationAsync<TId>(
            NotificationRequest<TId> notificationCommand,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Надсилає запит на створення сповіщення з додатковими даними.
        ///
        /// (Sends a notification-creation request with additional data.)
        /// </summary>
        /// <typeparam name="TId">
        /// Тип ідентифікатора пов’язаного запису.
        ///
        /// (The associated record identifier type.)
        /// </typeparam>
        /// <typeparam name="TData">
        /// Тип додаткових даних.
        ///
        /// (The additional payload type.)
        /// </typeparam>
        /// <param name="notificationCommand">
        /// Контракт запиту сповіщення.
        ///
        /// (The notification request contract.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The cancellation token.)
        /// </param>
        /// <returns>
        /// Результат надсилання запиту або очікувані помилки.
        ///
        /// (The request submission result or expected errors.)
        /// </returns>
        Task<Result> SendCreateNotificationAsync<TId, TData>(
            NotificationRequest<TId, TData> notificationCommand,
            CancellationToken cancellationToken = default);
    }
}
