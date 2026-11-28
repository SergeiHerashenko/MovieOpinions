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
    /// <summary>
    /// Обробляє доменну подію про вхід із нового пристрою, формуючи запит на сповіщення.
    ///
    /// (Handles the domain event for a new-device sign-in by building a notification request.)
    /// </summary>
    /// <remarks>
    /// Сценарій передає подію після commit. Невдалий Result надсилання не змінює результат сценарію; винятки
    /// поширюються до викликача.
    ///
    /// (The workflow dispatches the event after commit. A failed submission Result does not change the workflow
    /// result; exceptions propagate to the caller.)
    /// </remarks>
    public sealed class UserSignedInFromNewDeviceNotificationHandler
        : INotificationHandler<DomainEventNotification<UserSignedInFromNewDeviceEvent>>
    {
        private readonly INotificationSender _notificationSender;
        private readonly ILogger<UserSignedInFromNewDeviceNotificationHandler> _logger;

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
        /// <param name="logger">
        /// Журнал входу з нового пристрою та відмов запиту на сповіщення.
        ///
        /// (The logger for new-device sign-in and notification-request failures.)
        /// </param>
        public UserSignedInFromNewDeviceNotificationHandler(
            INotificationSender notificationSender,
            ILogger<UserSignedInFromNewDeviceNotificationHandler> logger)
        {
            _notificationSender = notificationSender;
            _logger = logger;
        }

        /// <summary>
        /// Передає запит про новий пристрій із даними клієнта та початковим часом події.
        ///
        /// (Submits a new-device request containing client details and the original event timestamp.)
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
