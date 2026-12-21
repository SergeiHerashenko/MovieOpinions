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
    /// Обробляє доменну подію про вхід із нового пристрою.
    ///
    /// (Handles the domain event for sign-in from a new device.)
    /// </summary>
    /// <remarks>
    /// Надсилає сповіщення після завершення транзакції викликача.
    ///
    /// (Sends the notification after the caller's transaction completes.)
    /// </remarks>
    public sealed class UserSignedInFromNewDeviceNotificationHandler
        : INotificationHandler<DomainEventNotification<UserSignedInFromNewDeviceEvent>>
    {
        private readonly INotificationSender _notificationSender;
        private readonly ILogger<UserSignedInFromNewDeviceNotificationHandler> _logger;

        /// <summary>
        /// Приймає відправника сповіщень та логер.
        ///
        /// (Accepts the notification sender and logger.)
        /// </summary>
        /// <param name="notificationSender">
        /// Порт надсилання запитів сповіщень.
        ///
        /// (The notification request sender port.)
        /// </param>
        /// <param name="logger">
        /// Журнал діагностики обробника.
        ///
        /// (The handler diagnostics logger.)
        /// </param>
        public UserSignedInFromNewDeviceNotificationHandler(
            INotificationSender notificationSender,
            ILogger<UserSignedInFromNewDeviceNotificationHandler> logger)
        {
            _notificationSender = notificationSender;
            _logger = logger;
        }

        /// <summary>
        /// Формує сповіщення за UserId із даними пристрою, IP-адресою та часом
        /// події.
        ///
        /// (Builds a notification using the UserId, device details, IP address,
        /// and event time.)
        /// </summary>
        /// <param name="notification">
        /// Обгортка відповідної доменної події.
        ///
        /// (The corresponding domain event wrapper.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Завдання виконання операції.
        ///
        /// (The operation task.)
        /// </returns>
        /// <remarks>
        /// Канал обирається за типом логіна. Очікуваний Failure надсилання
        /// логується; винятки не перехоплюються.
        ///
        /// (The channel is selected from the login type. Expected sending
        /// failures are logged; exceptions are not intercepted.)
        /// </remarks>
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
