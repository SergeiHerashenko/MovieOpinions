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
    /// <summary>
    /// Обробляє доменну подію про остаточне видалення акаунту.
    ///
    /// (Handles the domain event for permanent account deletion.)
    /// </summary>
    /// <remarks>
    /// Надсилає сповіщення після завершення транзакції викликача.
    ///
    /// (Sends the notification after the caller's transaction completes.)
    /// </remarks>
    public sealed class UserAccountDeletionFinalizedNotificationHandler
        : INotificationHandler<DomainEventNotification<UserAccountDeletionFinalizedEvent>>
    {
        private readonly INotificationSender _notificationSender;
        private readonly ILogger<UserAccountDeletionFinalizedNotificationHandler> _logger;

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
        public UserAccountDeletionFinalizedNotificationHandler(
            INotificationSender notificationSender,
            ILogger<UserAccountDeletionFinalizedNotificationHandler> logger)
        {
            _notificationSender = notificationSender;
            _logger = logger;
        }

        /// <summary>
        /// Формує сповіщення за UserId і логіном із доменної події.
        ///
        /// (Builds a notification using the UserId and login from the domain
        /// event.)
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
