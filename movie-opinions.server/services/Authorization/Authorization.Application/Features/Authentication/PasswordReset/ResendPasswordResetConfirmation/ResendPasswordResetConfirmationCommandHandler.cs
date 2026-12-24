using Authorization.Application.Abstractions.Clock;
using Authorization.Application.Abstractions.Communication;
using Authorization.Application.Abstractions.Persistence.ReadRepositories;
using Authorization.Application.Abstractions.Services;
using Authorization.Application.Common.Errors;
using Authorization.Application.Common.RateLimiting;
using Authorization.Application.Contracts.Common;
using Authorization.Application.Contracts.Notifications;
using Authorization.Application.Features.Authentication.PasswordReset.ResendPasswordResetConfirmation.Errors;
using Authorization.Domain.Common.Enums;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.PasswordResetFlowTokens;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Text;

namespace Authorization.Application.Features.Authentication.PasswordReset.ResendPasswordResetConfirmation
{
    /// <summary>
    /// Координує повторне надсилання сповіщення для наявного запиту на відновлення пароля.
    ///
    /// (Coordinates resending a notification for an existing password reset request.)
    /// </summary>
    /// <remarks>
    /// Сценарій не створює нового запиту і не змінює стан агрегату. Достатньо чинного запиту та наявного
    /// користувача. Бан або видалення після створення запиту не забороняють повторне надсилання. Остаточну
    /// перевірку доступу виконує сценарій підтвердження відновлення пароля.
    ///
    /// (The workflow neither creates a new request nor mutates aggregate state. It requires a valid request
    /// and an existing user. A ban or deletion after request creation does not prevent a resend. The
    /// password reset confirmation workflow performs final access validation.)
    /// </remarks>
    internal class ResendPasswordResetConfirmationCommandHandler
        : IRequestHandler<ResendPasswordResetConfirmationCommand, Result<ResendPasswordResetConfirmationResponse>>
    {
        private readonly IRequestRateLimitService _requestRateLimitService;
        private readonly IUserPasswordResetReadRepository _userPasswordResetReadRepository;
        private readonly IUserReadRepository _userReadRepository;
        private readonly ILogger<ResendPasswordResetConfirmationCommandHandler> _logger;
        private readonly IClock _clock;
        private readonly INotificationSender _notificationSender;

        /// <summary>
        /// Ініціалізує залежності сценарію повторного надсилання сповіщення.
        ///
        /// (Initializes the notification resend workflow dependencies.)
        /// </summary>
        /// <param name="requestRateLimitService">
        /// Сервіс перевірки обмежень частоти запитів.
        ///
        /// (The request rate-limit check service.)
        /// </param>
        /// <param name="userPasswordResetReadRepository">
        /// Репозиторій читання запитів на відновлення пароля.
        ///
        /// (The password reset request read repository.)
        /// </param>
        /// <param name="userReadRepository">
        /// Репозиторій читання користувачів для визначення отримувача.
        ///
        /// (The user read repository used to determine the recipient.)
        /// </param>
        /// <param name="logger">
        /// Журнал діагностичної інформації операції.
        ///
        /// (The operation diagnostics logger.)
        /// </param>
        /// <param name="clock">
        /// Джерело поточного часу UTC.
        ///
        /// (The current UTC time source.)
        /// </param>
        /// <param name="notificationSender">
        /// Порт надсилання запитів на створення сповіщень.
        ///
        /// (The notification creation request port.)
        /// </param>
        public ResendPasswordResetConfirmationCommandHandler(
            IRequestRateLimitService requestRateLimitService,
            IUserPasswordResetReadRepository userPasswordResetReadRepository,
            IUserReadRepository userReadRepository,
            ILogger<ResendPasswordResetConfirmationCommandHandler> logger,
            IClock clock,
            INotificationSender notificationSender)
        {
            _requestRateLimitService = requestRateLimitService;
            _userPasswordResetReadRepository = userPasswordResetReadRepository;
            _userReadRepository = userReadRepository;
            _logger = logger;
            _clock = clock;
            _notificationSender = notificationSender;
        }

        /// <summary>
        /// Перевіряє токен, обмеження частоти та чинність запиту, після чого надсилає інтеграційний запит на
        /// повторне сповіщення.
        ///
        /// (Validates the token, rate limit, and request activity before submitting an integration request to
        /// resend the notification.)
        /// </summary>
        /// <param name="command">
        /// Команда повторного надсилання сповіщення.
        ///
        /// (The notification resend command.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Відповідь із налаштованим вікном повторного запиту або очікувані помилки.
        ///
        /// (A response containing the configured retry window or expected errors.)
        /// </returns>
        /// <remarks>
        /// Канал та отримувач визначаються з поточного логіна користувача. ReferenceId відповідає
        /// ідентифікатору наявного запиту на відновлення пароля. Успішна відповідь означає прийняття
        /// інтеграційного запиту, а не фактичну доставку сповіщення.
        ///
        /// (The channel and recipient come from the user's current login. ReferenceId identifies the existing
        /// password reset request. A successful response means the integration request was accepted, not that
        /// the notification was delivered.)
        /// </remarks>
        public async Task<Result<ResendPasswordResetConfirmationResponse>> Handle(
            ResendPasswordResetConfirmationCommand command,
            CancellationToken cancellationToken = default)
        {
            var passwordResetFlowTokenResult = PasswordResetFlowToken.Parse(command.PasswordResetFlowToken);

            if (passwordResetFlowTokenResult.IsFailure)
            {
                return Result<ResendPasswordResetConfirmationResponse>.Failure(passwordResetFlowTokenResult.Errors);
            }

            var passwordResetFlowToken = passwordResetFlowTokenResult.Value;

            // Для обмеження частоти використовуємо детермінований хеш, а не секретне значення токена.
            // (Use a deterministic digest for rate limiting, rather than the secret token value.)
            var rateLimitIdentifier = Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(passwordResetFlowToken.Value))
            );

            var rateLimitResult = await _requestRateLimitService.EnsureAllowedAsync(
                RateLimitAction.ResendRequestResetPassword,
                rateLimitIdentifier,
                cancellationToken
            );

            if (rateLimitResult.IsFailure)
            {
                return Result<ResendPasswordResetConfirmationResponse>.Failure(rateLimitResult.Errors);
            }

            var resetPassword = await _userPasswordResetReadRepository.GetActiveByFlowTokenAsync(
                passwordResetFlowToken,
                cancellationToken
            );

            if (resetPassword is null)
            {
                _logger.LogInformation(
                    "Reset password confirmation resend rejected. Reason: ResetPasswordNotFound."
                );

                return Result<ResendPasswordResetConfirmationResponse>.Failure(
                    ResendPasswordResetConfirmationErrors
                        .PasswordResetNotFound<ResendPasswordResetConfirmationCommandHandler>()
                );
            }

            if (!resetPassword.IsActive(_clock.UtcNow))
            {
                _logger.LogInformation(
                    "Reset password confirmation resend rejected. Reason: ResetPasswordExpired, " +
                    "UserPasswordResetId: {UserPasswordResetId}.",
                    resetPassword.Id.Value
                );

                return Result<ResendPasswordResetConfirmationResponse>.Failure(
                    ResendPasswordResetConfirmationErrors
                        .PasswordResetIsExpired<ResendPasswordResetConfirmationCommandHandler>()
                );
            }

            cancellationToken.ThrowIfCancellationRequested();

            var user = await _userReadRepository.GetUserByIdAsync(resetPassword.UserId, cancellationToken);

            if (user is null)
            {
                return Result<ResendPasswordResetConfirmationResponse>.Failure(
                    ApplicationUserErrors.UserNotFound<ResendPasswordResetConfirmationCommandHandler>()
                );
            }

            var channel = user.Login.Type == LoginType.Email
                ? CommunicationChannel.Email
                : CommunicationChannel.Phone;

            var notificationRequest = NotificationRequest.Create(
                resetPassword.Id,
                user.Login,
                NotificationType.ResendRequestResetPassword,
                channel
            );

            var notificationResult = await _notificationSender.SendCreateNotificationAsync(
                notificationRequest,
                cancellationToken
            );

            if (notificationResult.IsFailure)
            {
                _logger.LogWarning(
                    "Reset password confirmation resend request failed. " +
                    "UserPasswordResetId: {UserPasswordResetId}, " +
                    "Channel: {Channel}, ErrorCodes: {ErrorCodes}.",
                    resetPassword.Id.Value,
                    channel,
                    string.Join(", ", notificationResult.Errors.Select(error => error.Code).Distinct())
                );

                return Result<ResendPasswordResetConfirmationResponse>.Failure(notificationResult.Errors);
            }
            else
            {
                _logger.LogInformation(
                    "Reset password confirmation resend request accepted. " +
                    "UserPasswordResetId: {UserPasswordResetId}, " +
                    "Channel: {Channel}.",
                    resetPassword.Id.Value,
                    channel
                );
            }

            var window = _requestRateLimitService.GetWindow(RateLimitAction.ResendRequestResetPassword);

            var retryAfterSeconds = (int)Math.Ceiling(window.TotalSeconds);

            return Result<ResendPasswordResetConfirmationResponse>.Success(
                ResendPasswordResetConfirmationResponse.Create(retryAfterSeconds)
            );
        }
    }
}
