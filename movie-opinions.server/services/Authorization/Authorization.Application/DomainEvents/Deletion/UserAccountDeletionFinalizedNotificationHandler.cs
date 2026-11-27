using Authorization.Application.Abstractions.Communication;
using Authorization.Application.Common.Events;
using Authorization.Application.Contracts.Common;
using Authorization.Application.Contracts.Notifications;
using Authorization.Domain.Common.Enums;
using Authorization.Domain.Users.DomainEvents.Deletion;
using MediatR;

namespace Authorization.Application.DomainEvents.Deletion
{
    /// <summary>
    /// Обробляє доменну подію про остаточне видалення облікового запису, формуючи запит на сповіщення.
    ///
    /// (Handles the domain event for permanent account deletion by building a notification request.)
    /// </summary>
    /// <remarks>
    /// Сценарій передає подію після commit. Невдалий Result надсилання не змінює результат сценарію; винятки
    /// поширюються до викликача.
    ///
    /// (The workflow dispatches the event after commit. A failed submission Result does not change the workflow
    /// result; exceptions propagate to the caller.)
    /// </remarks>
    public sealed class UserAccountDeletionFinalizedNotificationHandler
        : INotificationHandler<DomainEventNotification<UserAccountDeletionFinalizedEvent>>
    {
        private readonly INotificationSender _notificationSender;

        /// <summary>
        /// Приймає сервіс передавання запитів до сервісу сповіщень.
        ///
        /// (Accepts the service used to submit notification requests.)
        /// </summary>
        /// <param name="notificationSender">
        /// Сервіс передавання запитів на сповіщення.
        ///
        /// (The service used to submit notification requests.)
        /// </param>
        public UserAccountDeletionFinalizedNotificationHandler(INotificationSender notificationSender)
        {
            _notificationSender = notificationSender;
        }

        /// <summary>
        /// Формує запит про остаточне видалення та передає його у канал доменного логіна.
        ///
        /// (Builds an account-deletion-finalized request and submits it through the domain login channel.)
        /// </summary>
        /// <param name="notification">
        /// Сповіщення MediatR із початковою доменною подією.
        ///
        /// (The MediatR notification containing the original domain event.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        public async Task Handle(
            DomainEventNotification<UserAccountDeletionFinalizedEvent> notification,
            CancellationToken cancellationToken = default)
        {
            var domainEvent = notification.DomainEvent;

            var channel = domainEvent.Login.Type == LoginType.Email
                ? CommunicationChannel.Email
                : CommunicationChannel.Phone;

            var notificationCommand = NotificationRequest.Create(
                domainEvent.UserId,
                domainEvent.Login,
                NotificationType.AccountDeletionFinalized,
                channel
            );

            await _notificationSender.SendCreateNotificationAsync(
                notificationCommand,
                cancellationToken
            );
        }
    }
}
