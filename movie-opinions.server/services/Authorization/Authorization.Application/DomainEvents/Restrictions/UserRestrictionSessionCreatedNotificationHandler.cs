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
    /// <summary>
    /// Обробляє доменну подію про створення сесії обмежень.
    ///
    /// (Handles the domain event for restriction-session creation.)
    /// </summary>
    /// <remarks>
    /// Надсилає сповіщення після завершення транзакції викликача.
    ///
    /// (Sends the notification after the caller's transaction completes.)
    /// </remarks>
    public sealed class UserRestrictionSessionCreatedNotificationHandler
        : INotificationHandler<DomainEventNotification<UserRestrictionSessionCreatedEvent>>
    {
        private readonly INotificationSender _notificationSender;
        private readonly ILogger<UserRestrictionSessionCreatedNotificationHandler> _logger;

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
        public UserRestrictionSessionCreatedNotificationHandler(
            INotificationSender notificationSender,
            ILogger<UserRestrictionSessionCreatedNotificationHandler> logger)
        {
            _notificationSender = notificationSender;
            _logger = logger;
        }

        /// <summary>
        /// Формує сповіщення за ID сесії з описами обмежень, типом і сумарною
        /// тривалістю.
        ///
        /// (Builds a notification using the session ID, restriction
        /// descriptions, type, and total duration.)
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
