using Authorization.Application.Abstractions.Communication;
using Authorization.Application.Common.Events;
using Authorization.Application.Contracts.Common;
using Authorization.Application.Contracts.Notifications;
using Authorization.Application.DomainEvents.Restrictions.Models;
using Authorization.Domain.Common.Enums;
using Authorization.Domain.Users.DomainEvents.SessionRestriction;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.DomainEvents.Restrictions
{
    public sealed class UserRestrictionSessionCreatedNotificationHandler
        : INotificationHandler<DomainEventNotification<UserRestrictionSessionCreatedEvent>>
    {
        private readonly INotificationSender _notificationSender;
        private readonly ILogger<UserRestrictionSessionCreatedNotificationHandler> _logger;

        public UserRestrictionSessionCreatedNotificationHandler(
            INotificationSender notificationSender,
            ILogger<UserRestrictionSessionCreatedNotificationHandler> logger)
        {
            _notificationSender = notificationSender;
            _logger = logger;
        }

        public async Task Handle(
            DomainEventNotification<UserRestrictionSessionCreatedEvent> notification,
            CancellationToken cancellationToken = default)
        {
            var domainEvent = notification.DomainEvent;

            var channel = domainEvent.Login.Type == LoginType.Email
                ? CommunicationChannel.Email
                : CommunicationChannel.Phone;

            var restrictionItems = domainEvent.RestrictionDescriptions
                .Select(x => new RestrictionDetails(
                    x.Rule.Name,
                    x.Rule.DurationMinutes,
                    x.Reason))
                .ToList();

            var sessionData = new SessionRestrictionNotificationData(
                restrictionItems,
                domainEvent.TotalBlockedMinutes,
                domainEvent.RestrictionType.ToString()
            );

            var notificationCommand = NotificationRequest.Create(
                domainEvent.UserRestrictionSessionId,
                domainEvent.Login,
                NotificationType.RestrictionSessionCreated,
                channel,
                sessionData
            );

            _logger.LogInformation(
                "Restriction session created. RestrictionSessionId: {RestrictionSessionId}, " +
                "RestrictionType: {RestrictionType}, " +
                "TotalBlockedMinutes: {TotalBlockedMinutes}, " +
                "OccurredOn: {OccurredOn}.",
                domainEvent.UserRestrictionSessionId.Value,
                domainEvent.RestrictionType,
                domainEvent.TotalBlockedMinutes,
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
