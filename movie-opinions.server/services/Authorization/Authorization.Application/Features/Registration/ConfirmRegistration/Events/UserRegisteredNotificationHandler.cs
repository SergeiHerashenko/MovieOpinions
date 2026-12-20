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
    internal sealed class UserRegisteredNotificationHandler
        : INotificationHandler<DomainEventNotification<UserRegisteredEvent>>
    {
        private readonly INotificationSender _notificationSender;
        private readonly ILogger<UserRegisteredNotificationHandler> _logger;

        public UserRegisteredNotificationHandler(
           INotificationSender notificationSender,
           ILogger<UserRegisteredNotificationHandler> logger)
        {
            _notificationSender = notificationSender;
            _logger = logger;
        }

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
