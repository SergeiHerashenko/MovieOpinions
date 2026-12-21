using Authorization.Application.Abstractions.Communication;
using Authorization.Application.Common.Events;
using Authorization.Application.Contracts.Common;
using Authorization.Application.Contracts.Notifications;
using Authorization.Domain.Common.Enums;
using Authorization.Domain.Users.DomainEvents.Deletion;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.DomainEvents.Deletion
{
    public sealed class UserAccountDeletionFinalizedNotificationHandler
        : INotificationHandler<DomainEventNotification<UserAccountDeletionFinalizedEvent>>
    {
        private readonly INotificationSender _notificationSender;
        private readonly ILogger<UserAccountDeletionFinalizedNotificationHandler> _logger;

        public UserAccountDeletionFinalizedNotificationHandler(
            INotificationSender notificationSender,
            ILogger<UserAccountDeletionFinalizedNotificationHandler> logger)
        {
            _notificationSender = notificationSender;
            _logger = logger;
        }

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

            _logger.LogInformation(
                "Account deletion finalized. " +
                "UserId: {UserId}, UserDeletionId: {UserDeletionId}, OccurredOn: {OccurredOn}.",
                domainEvent.UserId.Value,
                domainEvent.UserDeletionId.Value,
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
