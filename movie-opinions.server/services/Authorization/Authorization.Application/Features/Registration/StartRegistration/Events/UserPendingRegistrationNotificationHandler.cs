using Authorization.Application.Abstractions.Communication;
using Authorization.Application.Common.Events;
using Authorization.Application.Contracts.Common;
using Authorization.Application.Contracts.Notifications;
using Authorization.Domain.Common.Enums;
using Authorization.Domain.UsersPendingRegistration.DomainEvents;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Registration.StartRegistration.Events
{
    /// <summary>
    /// Запитує надсилання підтвердження після початку або поновлення реєстрації.
    ///
    /// (Requests confirmation delivery after registration starts or is renewed.)
    /// </summary>
    /// <remarks>
    /// Обробник журналює повернений відправником Result.Failure
    /// і не змінює через нього результат початку реєстрації.
    /// Винятки відправника поширюються до викликача.
    ///
    /// (The handler logs a Result.Failure returned by the sender
    /// without changing the registration-start outcome.
    /// Sender exceptions propagate to the caller.)
    /// </remarks>
    public sealed class UserPendingRegistrationNotificationHandler
        : INotificationHandler<DomainEventNotification<UserRegistrationRequestedEvent>>
    {
        private readonly INotificationSender _notificationSender;
        private readonly ILogger<UserPendingRegistrationNotificationHandler> _logger;

        /// <summary>
        /// Приймає відправника запитів на повідомлення підтвердження реєстрації.
        ///
        /// (Accepts the sender of registration confirmation notification requests.)
        /// </summary>
        public UserPendingRegistrationNotificationHandler(
            INotificationSender notificationSender,
            ILogger<UserPendingRegistrationNotificationHandler> logger)
        {
            _notificationSender = notificationSender;
            _logger = logger;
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
