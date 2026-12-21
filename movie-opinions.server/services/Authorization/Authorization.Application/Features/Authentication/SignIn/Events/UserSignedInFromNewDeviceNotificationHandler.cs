using Authorization.Application.Abstractions.Communication;
using Authorization.Application.Common.Events;
using Authorization.Application.Contracts.Common;
using Authorization.Application.Contracts.Notifications;
using Authorization.Application.Features.Authentication.SignIn.Events.Models;
using Authorization.Domain.Common.Enums;
using Authorization.Domain.Users.DomainEvents;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Authentication.SignIn.Events
{
    public sealed class UserSignedInFromNewDeviceNotificationHandler
        : INotificationHandler<DomainEventNotification<UserSignedInFromNewDeviceEvent>>
    {
        private readonly INotificationSender _notificationSender;
        private readonly ILogger<UserSignedInFromNewDeviceNotificationHandler> _logger;

        public UserSignedInFromNewDeviceNotificationHandler(
            INotificationSender notificationSender,
            ILogger<UserSignedInFromNewDeviceNotificationHandler> logger)
        {
            _notificationSender = notificationSender;
            _logger = logger;
        }

        public async Task Handle(
            DomainEventNotification<UserSignedInFromNewDeviceEvent> notification,
            CancellationToken cancellationToken = default)
        {
            var domainEvent = notification.DomainEvent;

            var channel = domainEvent.Login.Type == LoginType.Email
                ? CommunicationChannel.Email
                : CommunicationChannel.Phone;

            var newDeviceLoginNotificationData = new NewDeviceLoginNotificationData(
                domainEvent.IpAddress.Value,
                domainEvent.DeviceInfo.DeviceType.ToString(),
                domainEvent.DeviceInfo.OperatingSystem,
                domainEvent.DeviceInfo.Browser,
                domainEvent.DeviceInfo.DeviceModel,
                domainEvent.OccurredOn
            );

            var notificationCommand = NotificationRequest.Create(
                domainEvent.UserId,
                domainEvent.Login,
                NotificationType.NewDeviceSignIn,
                channel,
                newDeviceLoginNotificationData
            );

            _logger.LogInformation(
                "New-device sign-in recorded. UserId: {UserId}, OccurredOn: {OccurredOn}.",
                domainEvent.UserId.Value,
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
