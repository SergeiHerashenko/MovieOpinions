using Authorization.Application.Abstractions.Communication;
using Authorization.Application.Common.Events;
using Authorization.Application.Contracts.Common;
using Authorization.Application.Contracts.Notifications;
using Authorization.Domain.Common.Enums;
using Authorization.Domain.Users.DomainEvents;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Registration.ConfirmRegistration.Events
{
    /// <summary>
    /// Обробляє доменну подію успішної реєстрації та передає запит на сповіщення користувача.
    ///
    /// (Handles the successful registration domain event and submits a user notification request.)
    /// </summary>
    /// <remarks>
    /// Очікуваний Result.Failure надсилання логується та не змінює збережений стан користувача.
    /// Неочікувані винятки не перетворюються цим обробником на успіх.
    ///
    /// (An expected notification Result.Failure is logged and does not change the persisted user state.
    /// Unexpected exceptions are not converted into success by this handler.)
    /// </remarks>
    internal sealed class UserRegisteredNotificationHandler
        : INotificationHandler<DomainEventNotification<UserRegisteredEvent>>
    {
        private readonly INotificationSender _notificationSender;
        private readonly ILogger<UserRegisteredNotificationHandler> _logger;

        /// <summary>
        /// Приймає порт надсилання сповіщень і журнал діагностики.
        ///
        /// (Accepts the notification port and diagnostics logger.)
        /// </summary>
        /// <param name="notificationSender">
        /// Порт надсилання запитів на створення сповіщень.
        ///
        /// (The notification-creation request port.)
        /// </param>
        /// <param name="logger">
        /// Журнал діагностичної інформації операції.
        ///
        /// (The operation diagnostics logger.)
        /// </param>
        public UserRegisteredNotificationHandler(
           INotificationSender notificationSender,
           ILogger<UserRegisteredNotificationHandler> logger)
        {
            _notificationSender = notificationSender;
            _logger = logger;
        }

        /// <summary>
        /// Формує сповіщення про завершення реєстрації за логіном та ідентифікатором користувача.
        ///
        /// (Builds the registration-completion notification from the user login and identifier.)
        /// </summary>
        /// <param name="notification">
        /// Обгортка доменної події.
        ///
        /// (The domain event wrapper.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Завдання виконання операції.
        ///
        /// (The operation task.)
        /// </returns>
        /// <remarks>
        /// Канал визначається за типом доменного логіна; очікувану відмову надсилання журналюємо.
        ///
        /// (The channel is derived from the domain login type; expected submission failures are logged.)
        /// </remarks>
        public async Task Handle(
            DomainEventNotification<UserRegisteredEvent> notification,
            CancellationToken cancellationToken = default)
        {
            var domainEvent = notification.DomainEvent;

            var channel = domainEvent.Login.Type == LoginType.Email
                ? CommunicationChannel.Email
                : CommunicationChannel.Phone;

            var notificationCommand = NotificationRequest.Create(
                domainEvent.UserId,
                domainEvent.Login,
                NotificationType.ConfirmRegistration,
                channel
            );

            var notificationResult = await _notificationSender.SendCreateNotificationAsync(
                notificationCommand,
                cancellationToken
            );

            if (notificationResult.IsFailure)
            {
                _logger.LogWarning(
                    "Notification request failed. NotificationType: {NotificationType}, Channel: {Channel}, " +
                    "ReferenceId: {ReferenceId}, ErrorCodes: {ErrorCodes}.",
                    notificationCommand.NotificationType,
                    notificationCommand.Channel,
                    notificationCommand.ReferenceId,
                    string.Join(", ", notificationResult.Errors.Select(error => error.Code).Distinct())
                );
            }
        }
    }
}
