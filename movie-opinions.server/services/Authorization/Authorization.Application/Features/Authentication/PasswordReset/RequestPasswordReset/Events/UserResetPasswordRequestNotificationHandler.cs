using Authorization.Application.Abstractions.Communication;
using Authorization.Application.Common.Events;
using Authorization.Application.Contracts.Common;
using Authorization.Application.Contracts.Notifications;
using Authorization.Domain.Common.Enums;
using Authorization.Domain.Users.DomainEvents.ResetPassword;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset.Events
{
    /// <summary>
    /// Формує інтеграційний запит на перше сповіщення про створений запит на відновлення пароля.
    ///
    /// (Builds an integration request for the initial notification of a created password reset request.)
    /// </summary>
    /// <remarks>
    /// Обробляє доменний факт після збереження запиту. Ідентифікатором пов'язаного запису є
    /// UserPasswordResetId, а не UserId. Секретний токен у сповіщення не передається.
    ///
    /// (Handles the domain fact after the request is persisted. The associated record identifier is
    /// UserPasswordResetId, not UserId. The secret token is not included in the notification.)
    /// </remarks>
    public sealed class UserResetPasswordRequestNotificationHandler
        : INotificationHandler<DomainEventNotification<UserResetPasswordRequestEvent>>
    {
        private readonly INotificationSender _notificationSender;
        private readonly ILogger<UserResetPasswordRequestNotificationHandler> _logger;

        /// <summary>
        /// Ініціалізує обробник сповіщення.
        ///
        /// (Initializes the notification handler.)
        /// </summary>
        /// <param name="notificationSender">
        /// Сервіс надсилання інтеграційних запитів на створення сповіщень.
        ///
        /// (The service that sends integration requests to create notifications.)
        /// </param>
        /// <param name="logger">
        /// Логер діагностики сценарію.
        ///
        /// (The workflow diagnostics logger.)
        /// </param>
        public UserResetPasswordRequestNotificationHandler(
            INotificationSender notificationSender,
            ILogger<UserResetPasswordRequestNotificationHandler> logger)
        {
            _notificationSender = notificationSender;
            _logger = logger;
        }

        /// <summary>
        /// Визначає канал за типом логіна та запитує створення сповіщення для конкретного запиту на
        /// відновлення.
        ///
        /// (Determines the channel from the login type and requests a notification for the specific password
        /// reset request.)
        /// </summary>
        /// <param name="notification">
        /// Повідомлення з доменною подією прийнятого запиту.
        ///
        /// (The notification containing the accepted request domain event.)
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
        /// Очікувану помилку надсилання реєструє в журналі, не змінюючи вже збережений запит. Винятки та
        /// скасування не перехоплюються.
        ///
        /// (Logs an expected sending failure without changing the persisted request. Exceptions and
        /// cancellation are not caught.)
        /// </remarks>
        public async Task Handle(
            DomainEventNotification<UserResetPasswordRequestEvent> notification,
            CancellationToken cancellationToken = default)
        {
            var domainEvent = notification.DomainEvent;

            var channel = domainEvent.Login.Type == LoginType.Email
                ? CommunicationChannel.Email
                : CommunicationChannel.Phone;

            var notificationCommand = NotificationRequest.Create(
                domainEvent.UserPasswordResetId,
                domainEvent.Login,
                NotificationType.RequestResetPassword,
                channel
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
