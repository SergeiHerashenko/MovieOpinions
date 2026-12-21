using Authorization.Application.Abstractions.Communication;
using Authorization.Application.Common.Events;
using Authorization.Application.Contracts.Common;
using Authorization.Application.Contracts.Notifications;
using Authorization.Domain.Common.Enums;
using Authorization.Domain.Users.DomainEvents.SessionRestriction;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.DomainEvents.Restrictions
{
    public sealed class UserRestrictionSessionCompletedNotificationHandler
        : INotificationHandler<DomainEventNotification<UserRestrictionSessionCompletedEvent>>
    {
        private readonly INotificationSender _notificationSender;
        private readonly ILogger<UserRestrictionSessionCompletedNotificationHandler> _logger;

        public UserRestrictionSessionCompletedNotificationHandler(
            INotificationSender notificationSender,
            ILogger<UserRestrictionSessionCompletedNotificationHandler> logger)
        {
            _notificationSender = notificationSender;
            _logger = logger;
        }

        public async Task Handle(
            DomainEventNotification<UserRestrictionSessionCompletedEvent> notification,
            CancellationToken cancellationToken = default)
        {
            var domainEvent = notification.DomainEvent;

            var channel = domainEvent.Login.Type == LoginType.Email
                ? CommunicationChannel.Email
                : CommunicationChannel.Phone;

            var notificationCommand = NotificationRequest.Create(
                domainEvent.UserRestrictionSessionId,
                domainEvent.Login,
                NotificationType.RestrictionSessionCompleted,
                channel,
                domainEvent.RestrictionType
            );

            _logger.LogInformation(
                "Restriction session completed. RestrictionSessionId: {RestrictionSessionId}, " +
                "RestrictionType: {RestrictionType}, OccurredOn: {OccurredOn}.",
                domainEvent.UserRestrictionSessionId.Value,
                domainEvent.RestrictionType,
                domainEvent.OccurredOn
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
