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
    /// <summary>
    /// Обробляє доменну подію про завершення сесії обмежень, формуючи запит на сповіщення.
    ///
    /// (Handles the domain event for restriction-session completion by building a notification request.)
    /// </summary>
    /// <remarks>
    /// Сценарій передає подію після commit. Невдалий Result надсилання не змінює результат сценарію; винятки
    /// поширюються до викликача.
    ///
    /// (The workflow dispatches the event after commit. A failed submission Result does not change the workflow
    /// result; exceptions propagate to the caller.)
    /// </remarks>
    public sealed class UserRestrictionSessionCompletedNotificationHandler
        : INotificationHandler<DomainEventNotification<UserRestrictionSessionCompletedEvent>>
    {
        private readonly INotificationSender _notificationSender;
        private readonly ILogger<UserRestrictionSessionCompletedNotificationHandler> _logger;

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
        /// Журнал завершення сесії обмежень і відмов запиту на сповіщення.
        ///
        /// (The logger for restriction-session completion and notification-request failures.)
        /// </param>
        public UserRestrictionSessionCompletedNotificationHandler(
            INotificationSender notificationSender,
            ILogger<UserRestrictionSessionCompletedNotificationHandler> logger)
        {
            _notificationSender = notificationSender;
            _logger = logger;
        }

        /// <summary>
        /// Передає запит про завершення сесії з її ідентифікатором і типом обмеження.
        ///
        /// (Submits a session-completion request containing its identifier and restriction type.)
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
