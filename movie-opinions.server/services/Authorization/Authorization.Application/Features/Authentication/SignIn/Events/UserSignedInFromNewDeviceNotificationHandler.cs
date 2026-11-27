using Authorization.Application.Abstractions.Communication;
using Authorization.Application.Common.Events;
using Authorization.Application.Contracts.Common;
using Authorization.Application.Contracts.Notifications;
using Authorization.Application.Features.Authentication.SignIn.Events.Models;
using Authorization.Domain.Common.Enums;
using Authorization.Domain.Users.DomainEvents;
using MediatR;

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
        public UserSignedInFromNewDeviceNotificationHandler(INotificationSender notificationSender)
        {
            _notificationSender = notificationSender;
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

            await _notificationSender.SendCreateNotificationAsync(
                notificationCommand,
                cancellationToken
            );
        }
    }
}
