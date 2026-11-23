using Authorization.Application.Contracts.Notifications;
using Authorization.Domain.Results;

namespace Authorization.Application.Abstractions.Communication
{
    /// <summary>
    /// Визначає контракт передавання запитів до сервісу сповіщень.
    ///
    /// (Defines the contract for submitting requests to the notification service.)
    /// </summary>
    /// <remarks>
    /// Рішення, чи впливає невдалий Result на сценарій, приймає викликаючий код.
    ///
    /// (The caller decides whether a failed Result affects its workflow.)
    /// </remarks>
    public interface INotificationSender
    {
        /// <summary>
        /// Передає запит на створення сповіщення без додаткових даних.
        ///
        /// (Submits a request to create a notification without extra data.)
        /// </summary>
        /// <typeparam name="TId">
        /// Тип значення ідентифікатора пов’язаного об’єкта.
        ///
        /// (The reference ID value type.)
        /// </typeparam>
        /// <param name="notificationCommand">
        /// Дані запиту на сповіщення.
        /// 
        /// (The notification request data.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Результат передавання запиту; успіх не гарантує фактичної доставки адресату.
        ///
        /// (The request submission result; success does not guarantee delivery to the recipient.)
        /// </returns>
        Task<Result> SendCreateNotificationAsync<TId>(
            NotificationRequest<TId> notificationCommand,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Передає запит на створення сповіщення з додатковими даними.
        ///
        /// (Submits a request to create a notification with extra data.)
        /// </summary>
        /// <typeparam name="TId">
        /// Тип значення ідентифікатора пов’язаного об’єкта.
        ///
        /// (The reference ID value type.)
        /// </typeparam>
        /// <typeparam name="TData">
        /// Тип додаткових даних сповіщення.
        ///
        /// (The extra notification data type.)
        /// </typeparam>
        /// <param name="notificationCommand">
        /// Дані запиту на сповіщення.
        ///
        /// (The notification request data.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Результат передавання запиту; успіх не гарантує фактичної доставки адресату.
        ///
        /// (The request submission result; success does not guarantee delivery to the recipient.)
        /// </returns>
        Task<Result> SendCreateNotificationAsync<TId, TData>(
            NotificationRequest<TId, TData> notificationCommand,
            CancellationToken cancellationToken = default);
    }
}
