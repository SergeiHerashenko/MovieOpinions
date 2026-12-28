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
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.UserPasswordResetIds;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Authentication.PasswordReset.ResendPasswordResetConfirmation
{
    /// <summary>
    /// Ініціює повторне надсилання сповіщення для чинного запиту на відновлення пароля.
    ///
    /// (Initiates a notification resend for an active password reset request.)
    /// </summary>
    /// <remarks>
    /// Перевіряє ідентифікатор, обмеження частоти та чинність запиту. Створює запит до сервісу сповіщень за
    /// поточним логіном користувача без зміни агрегату або створення нового сценарію.
    ///
    /// (Validates the identifier, rate limit, and request activity. Requests a notification using the
    /// current user login without changing the aggregate or creating a new flow.)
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
        /// Приймає сервіси, необхідні для повторного надсилання сповіщення.
        ///
        /// (Accepts the services required to resend the notification.)
        /// </summary>
        /// <param name="requestRateLimitService">
        /// Сервіс обмеження частоти прикладних запитів.
        ///
        /// (The application request rate limiting service.)
        /// </param>
        /// <param name="userPasswordResetReadRepository">
        /// Репозиторій читання запитів на відновлення пароля.
        ///
        /// (The password reset request read repository.)
        /// </param>
        /// <param name="userReadRepository">
        /// Репозиторій читання користувачів.
        ///
        /// (The user read repository.)
        /// </param>
        /// <param name="logger">
        /// Журнал діагностики сценарію.
        ///
        /// (The workflow diagnostic logger.)
        /// </param>
        /// <param name="clock">
        /// Джерело поточного часу UTC.
        ///
        /// (The current UTC time source.)
        /// </param>
        /// <param name="notificationSender">
        /// Порт надсилання запитів до сервісу сповіщень.
        ///
        /// (The notification service request port.)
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
        /// Перевіряє наявний запит і надсилає запит на повторне сповіщення.
        ///
        /// (Validates the existing request and submits a notification resend request.)
        /// </summary>
        /// <remarks>
        /// Позитивний результат означає прийняття запиту сервісом сповіщень, а не підтверджену доставку
        /// повідомлення.
        ///
        /// (A successful result indicates acceptance by the notification service, not confirmed delivery.)
        /// </remarks>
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
        /// Інтервал до наступної повторної спроби або очікувані помилки.
        ///
        /// (The retry interval before another resend, or expected errors.)
        /// </returns>
        public async Task<Result<ResendPasswordResetConfirmationResponse>> Handle(
            ResendPasswordResetConfirmationCommand command,
            CancellationToken cancellationToken = default)
        {
            var passwordResetIdResult = UserPasswordResetId.Parse(command.ResetPasswordId);

            if (passwordResetIdResult.IsFailure)
            {
                return Result<ResendPasswordResetConfirmationResponse>.Failure(passwordResetIdResult.Errors);
            }

            var passwordResetId = passwordResetIdResult.Value;

            var rateLimitResult = await _requestRateLimitService.EnsureAllowedAsync(
                RateLimitAction.ResendRequestResetPassword,
                passwordResetId.Value.ToString(),
                cancellationToken
            );

            if (rateLimitResult.IsFailure)
            {
                return Result<ResendPasswordResetConfirmationResponse>.Failure(rateLimitResult.Errors);
            }

            var resetPassword = await _userPasswordResetReadRepository.GetActiveByIdAsync(
                passwordResetId,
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
