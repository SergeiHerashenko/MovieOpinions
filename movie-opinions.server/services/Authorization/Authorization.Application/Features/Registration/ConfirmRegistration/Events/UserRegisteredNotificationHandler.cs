using Authorization.Application.Abstractions.Communication;
using Authorization.Application.Common.Events;
using Authorization.Application.Contracts.Common;
using Authorization.Application.Contracts.Notifications;
using Authorization.Domain.Common.Enums;
using Authorization.Domain.Users.DomainEvents;
using MediatR;

namespace Authorization.Application.Features.Registration.ConfirmRegistration.Events
{
    /// <summary>
    /// Запитує надсилання вітання після успішного створення користувача.
    ///
    /// (Requests welcome delivery after the user has been successfully created.)
    /// </summary>
    /// <remarks>
    /// Викликається після commit реєстрації. Повернений Result.Failure відправника свідомо не змінює результат
    /// підтвердження.
    ///
    /// (Runs after the registration commit. A returned sender Result.Failure deliberately does not change the
    /// confirmation outcome.)
    /// </remarks>
    public sealed class UserRegisteredNotificationHandler
        : INotificationHandler<DomainEventNotification<UserRegisteredEvent>>
    {
        private readonly INotificationSender _notificationSender;

        /// <summary>
        /// Приймає відправника запитів на вітальні повідомлення.
        ///
        /// (Accepts the sender of welcome notification requests.)
        /// </summary>
        public UserRegisteredNotificationHandler(INotificationSender notificationSender)
        {
            _notificationSender = notificationSender;
        }

        /// <summary>
        /// Визначає канал і передає запит на вітальне повідомлення за UserId створеного користувача.
        ///
        /// (Selects the channel and submits a welcome notification associated with the created user’s UserId.)
        /// </summary>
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

            await _notificationSender.SendCreateNotificationAsync(
                notificationCommand,
                cancellationToken
            );
        }
    }
}
