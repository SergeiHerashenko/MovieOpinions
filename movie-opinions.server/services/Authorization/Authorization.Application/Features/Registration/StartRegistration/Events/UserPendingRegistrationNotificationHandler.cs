using Authorization.Application.Abstractions.Communication;
using Authorization.Application.Common.Events;
using Authorization.Application.Contracts.Common;
using Authorization.Application.Contracts.Notifications;
using Authorization.Domain.Common.Enums;
using Authorization.Domain.UsersPendingRegistration.DomainEvents;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Registration.StartRegistration.Events
{
    /// <summary>
    /// Обробляє подію запиту реєстрації та ініціює надсилання підтвердження.
    ///
    /// (Handles a registration-requested event and initiates confirmation delivery.)
    /// </summary>
    /// <remarks>
    /// Очікувана відмова надсилання фіксується в журналі й не скасовує успішно збережену реєстрацію. Винятки та
    /// скасування не перехоплюються цим обробником.
    ///
    /// (An expected delivery failure is logged and does not undo a successfully persisted registration. Exceptions and
    /// cancellation are not caught by this handler.)
    /// </remarks>
    public sealed class UserPendingRegistrationNotificationHandler
        : INotificationHandler<DomainEventNotification<UserRegistrationRequestedEvent>>
    {
        private readonly INotificationSender _notificationSender;
        private readonly ILogger<UserPendingRegistrationNotificationHandler> _logger;

        /// <summary>
        /// Приймає відправника сповіщень та журнал діагностики.
        ///
        /// (Accepts the notification sender and diagnostics logger.)
        /// </summary>
        /// <param name="notificationSender">
        /// Провайдер надсилання запитів сповіщення.
        ///
        /// (The notification request sender.)
        /// </param>
        /// <param name="logger">
        /// Журнал діагностичної інформації операції.
        ///
        /// (The operation diagnostics logger.)
        /// </param>
        public UserPendingRegistrationNotificationHandler(
            INotificationSender notificationSender,
            ILogger<UserPendingRegistrationNotificationHandler> logger)
        {
            _notificationSender = notificationSender;
            _logger = logger;
        }

        /// <summary>
        /// Визначає канал за типом логіна та надсилає запит сповіщення з ідентифікатором незавершеної реєстрації.
        ///
        /// (Selects the channel from the login type and submits a notification request referencing the pending
        /// registration.)
        /// </summary>
        /// <param name="notification">
        /// Обгортка доменної події запиту реєстрації.
        ///
        /// (The registration-requested domain event wrapper.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The cancellation token.)
        /// </param>
        /// <returns>
        /// Завдання обробки події; очікувана відмова надсилання не передається як результат сценарію.
        ///
        /// (The event handling task; an expected delivery failure is not propagated as the workflow result.)
        /// </returns>
        public async Task Handle(
            DomainEventNotification<UserRegistrationRequestedEvent> notification,
            CancellationToken cancellationToken = default)
        {
            var domainEvent = notification.DomainEvent;

            var channel = domainEvent.Login.Type == LoginType.Email
                ? CommunicationChannel.Email
                : CommunicationChannel.Phone;

            var notificationCommand = NotificationRequest.Create(
                domainEvent.PendingRegistrationId,
                domainEvent.Login,
                NotificationType.StartRegistration,
                channel
            );

            // Очікуємо завершення звернення; повернений Result.Failure свідомо не передаємо координатору.
            // Await the call; deliberately do not propagate a returned Result.Failure to the coordinator.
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
