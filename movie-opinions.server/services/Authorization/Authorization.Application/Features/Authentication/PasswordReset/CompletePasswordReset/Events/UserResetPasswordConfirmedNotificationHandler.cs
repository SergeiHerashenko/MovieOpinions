using Authorization.Application.Abstractions.Communication;
using Authorization.Application.Common.Events;
using Authorization.Application.Contracts.Common;
using Authorization.Application.Contracts.Notifications;
using Authorization.Domain.Common.Enums;
using Authorization.Domain.Users.DomainEvents.ResetPassword;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Authentication.PasswordReset.CompletePasswordReset.Events
{
    public sealed class UserResetPasswordConfirmedNotificationHandler
        : INotificationHandler<DomainEventNotification<UserResetPasswordConfirmedEvent>>
    {
        private readonly INotificationSender _notificationSender;
        private readonly ILogger<UserResetPasswordConfirmedNotificationHandler> _logger;

        public UserResetPasswordConfirmedNotificationHandler(
            INotificationSender notificationSender,
            ILogger<UserResetPasswordConfirmedNotificationHandler> logger)
        {
            _notificationSender = notificationSender;
            _logger = logger;
        }

        public async Task Handle(
            DomainEventNotification<UserResetPasswordConfirmedEvent> notification,
            CancellationToken cancellationToken = default)
        {
            var domainEvent = notification.DomainEvent;

            var channel = domainEvent.Login.Type == LoginType.Email
                ? CommunicationChannel.Email
                : CommunicationChannel.Phone;

            var notificationCommand = NotificationRequest.Create(
                domainEvent.UserPasswordResetId,
                domainEvent.Login,
                NotificationType.CompletePasswordReset,
                channel
            );

            _logger.LogInformation(
                "Password reset confirmation recorded. " +
                "UserId: {UserId}, ResetPasswordId: {ResetPasswordId}, OccurredOn: {OccurredOn}.",
                domainEvent.UserId.Value,
                domainEvent.UserPasswordResetId.Value,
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
