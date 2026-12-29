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
    /// <summary>
    /// Обробляє доменний факт успішного відновлення пароля та ініціює сповіщення користувача.
    ///
    /// (Handles the domain fact of successful password reset and initiates a user notification.)
    /// </summary>
    /// <remarks>
    /// Використовує ідентифікатор конкретного запиту на відновлення пароля як ReferenceId.
    /// Канал надсилання визначається за типом логіна користувача.
    ///
    /// (Uses the specific password reset request identifier as ReferenceId.
    /// Selects the delivery channel according to the user's login type.)
    /// </remarks>
    public sealed class UserResetPasswordConfirmedNotificationHandler
        : INotificationHandler<DomainEventNotification<UserResetPasswordConfirmedEvent>>
    {
        private readonly INotificationSender _notificationSender;
        private readonly ILogger<UserResetPasswordConfirmedNotificationHandler> _logger;

        /// <summary>
        /// Ініціалізує обробник сповіщення про успішне відновлення пароля.
        ///
        /// (Initializes the successful password reset notification handler.)
        /// </summary>
        /// <param name="notificationSender">
        /// Порт надсилання запитів на створення сповіщень.
        ///
        /// (The port for sending notification creation requests.)
        /// </param>
        /// <param name="logger">
        /// Журнал діагностичної інформації сповіщення.
        ///
        /// (The notification diagnostics logger.)
        /// </param>
        public UserResetPasswordConfirmedNotificationHandler(
            INotificationSender notificationSender,
            ILogger<UserResetPasswordConfirmedNotificationHandler> logger)
        {
            _notificationSender = notificationSender;
            _logger = logger;
        }

        /// <summary>
        /// Формує та надсилає запит на сповіщення про завершення відновлення пароля.
        ///
        /// (Creates and sends a notification request for password reset completion.)
        /// </summary>
        /// <remarks>
        /// Виконується після успішного збереження змін агрегату. Якщо порт повертає очікувану
        /// помилку, записує попередження без зміни стану завершеного відновлення пароля.
        ///
        /// (Runs after successful persistence of aggregate changes. If the port returns an expected
        /// failure, logs a warning without changing the state of the completed password reset.)
        /// </remarks>
        /// <param name="notification">
        /// Повідомлення з доменною подією UserResetPasswordConfirmedEvent.
        ///
        /// (The message containing the UserResetPasswordConfirmedEvent domain event.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Завдання виконання обробки доменної події.
        ///
        /// (The domain event handling task.)
        /// </returns>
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
