using Authorization.Application.Abstractions.Communication;
using Authorization.Application.Common.Events;
using Authorization.Application.Contracts.Common;
using Authorization.Application.Contracts.Notifications;
using Authorization.Domain.Common.Enums;
using Authorization.Domain.UsersPendingRegistration.DomainEvents;
using MediatR;

namespace Authorization.Application.Features.Registration.StartRegistration.Events
{
    /// <summary>
    /// Запитує надсилання підтвердження після початку або поновлення реєстрації.
    ///
    /// (Requests confirmation delivery after registration starts or is renewed.)
    /// </summary>
    /// <remarks>
    /// Відправник логує очікувані відмови. Повернений Result.Failure не перериває початок реєстрації.
    ///
    /// (The sender logs expected failures. A returned Result.Failure does not interrupt registration start.)
    /// </remarks>
    public sealed class UserPendingRegistrationNotificationHandler
        : INotificationHandler<DomainEventNotification<UserRegistrationRequestedEvent>>
    {
        private readonly INotificationSender _notificationSender;

        /// <summary>
        /// Приймає відправника запитів на повідомлення підтвердження реєстрації.
        ///
        /// (Accepts the sender of registration confirmation notification requests.)
        /// </summary>
        public UserPendingRegistrationNotificationHandler(INotificationSender notificationSender)
        {
            _notificationSender = notificationSender;
        }

        /// <summary>
        /// Визначає канал і передає запит на повідомлення для незавершеної реєстрації.
        ///
        /// (Selects the channel and submits a notification request for the pending registration.)
        /// </summary>
        public async Task Handle(
            DomainEventNotification<UserRegistrationRequestedEvent> notification,
            CancellationToken cancellationToken = default)
        {
            var domainEvent = notification.DomainEvent;

            var channel = domainEvent.Login.Type == LoginType.Email
                ? CommunicationChannel.Email
                : CommunicationChannel.Phone;

            var notificationCommand = NotificationRequest.Create(
                domainEvent.PendingRegistrationId,
                domainEvent.Login,
                NotificationType.StartRegistration,
                channel
            );

            // Очікуємо завершення звернення; повернений Result.Failure свідомо не передаємо координатору.
            // Await the call; deliberately do not propagate a returned Result.Failure to the coordinator.
            await _notificationSender.SendCreateNotificationAsync(
                notificationCommand,
                cancellationToken
            );
        }
    }
}
