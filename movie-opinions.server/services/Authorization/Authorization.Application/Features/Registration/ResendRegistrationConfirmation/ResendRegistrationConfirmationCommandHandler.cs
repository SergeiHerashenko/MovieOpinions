using Authorization.Application.Abstractions.Clock;
using Authorization.Application.Abstractions.Communication;
using Authorization.Application.Abstractions.Persistence.ReadRepositories;
using Authorization.Application.Abstractions.Services;
using Authorization.Application.Common.RateLimiting;
using Authorization.Application.Contracts.Common;
using Authorization.Application.Contracts.Notifications;
using Authorization.Application.Features.Registration.ResendRegistrationConfirmation.Errors;
using Authorization.Domain.Common.Enums;
using Authorization.Domain.Common.Results;
using Authorization.Domain.UsersPendingRegistration.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Text;

namespace Authorization.Application.Features.Registration.ResendRegistrationConfirmation
{
    /// <summary>
    /// Координує повторне надсилання коду підтвердження незавершеної реєстрації.
    ///
    /// (Coordinates resending a pending-registration confirmation code.)
    /// </summary>
    /// <remarks>
    /// Запит не змінює стан агрегату. Реєстрація повинна мати статус Active та не бути простроченою; отримувач
    /// визначається з серверного запису.
    ///
    /// (The request does not mutate aggregate state. Registration must be Active and unexpired; the recipient is
    /// derived from the server record.)
    /// </remarks>
    internal class ResendRegistrationConfirmationCommandHandler
        : IRequestHandler<ResendRegistrationConfirmationCommand, Result<ResendRegistrationConfirmationResponse>>
    {
        private readonly IRequestRateLimitService _requestRateLimitService;
        private readonly IUserPendingRegistrationReadRepository _userPendingRegistrationReadRepository;
        private readonly IClock _clock;
        private readonly INotificationSender _notificationSender;
        private readonly ILogger<ResendRegistrationConfirmationCommandHandler> _logger;

        /// <summary>
        /// Приймає залежності перевірки запиту, читання реєстрації, часу та надсилання сповіщення.
        ///
        /// (Accepts request-check, registration-read, time, and notification dependencies.)
        /// </summary>
        /// <param name="requestRateLimitService">
        /// Прикладний сервіс перевірки обмежень частоти.
        ///
        /// (The application rate-limit check service.)
        /// </param>
        /// <param name="userPendingRegistrationReadRepository">
        /// Репозиторій читання активних незавершених реєстрацій.
        ///
        /// (The active pending-registration read repository.)
        /// </param>
        /// <param name="clock">
        /// Джерело поточного часу.
        ///
        /// (The current-time source.)
        /// </param>
        /// <param name="notificationSender">
        /// Порт надсилання запитів на створення сповіщень.
        ///
        /// (The notification-creation request port.)
        /// </param>
        /// <param name="logger">
        /// Журнал діагностичної інформації операції.
        ///
        /// (The operation diagnostics logger.)
        /// </param>
        public ResendRegistrationConfirmationCommandHandler(
            IRequestRateLimitService requestRateLimitService,
            IUserPendingRegistrationReadRepository userPendingRegistrationReadRepository,
            IClock clock,
            INotificationSender notificationSender,
            ILogger<ResendRegistrationConfirmationCommandHandler> logger)
        {
            _requestRateLimitService = requestRateLimitService;
            _userPendingRegistrationReadRepository = userPendingRegistrationReadRepository;
            _clock = clock;
            _notificationSender = notificationSender;
            _logger = logger;
        }

        /// <summary>
        /// Перевіряє токен, обмеження частоти й строк дії реєстрації та надсилає запит сповіщення.
        ///
        /// (Checks the token, rate limit, and registration expiration before submitting a notification request.)
        /// </summary>
        /// <param name="command">
        /// Команда прикладного сценарію.
        ///
        /// (The application workflow command.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Успішна відповідь із вікном повторного запиту або очікувані помилки.
        ///
        /// (A successful response with the retry window or expected errors.)
        /// </returns>
        /// <remarks>
        /// Відсутня або прострочена реєстрація не змінюється у цьому сценарії. Помилка надсилання повертається
        /// викликачу.
        ///
        /// (Missing or expired registration is not modified by this workflow. Notification submission failures are
        /// returned to the caller.)
        /// </remarks>
        public async Task<Result<ResendRegistrationConfirmationResponse>> Handle(
            ResendRegistrationConfirmationCommand command,
            CancellationToken cancellationToken = default)
        {
            var registrationFlowTokenResult = RegistrationFlowToken.Parse(command.RegistrationFlowToken);

            if (registrationFlowTokenResult.IsFailure)
            {
                return Result<ResendRegistrationConfirmationResponse>.Failure(registrationFlowTokenResult.Errors);
            }

            var registrationFlowToken = registrationFlowTokenResult.Value;

            // Для обмеження частоти використовуємо детермінований хеш, а не секретне значення токена.
            // (Use a deterministic digest for rate limiting, rather than the secret token value.)
            var rateLimitIdentifier = Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(registrationFlowToken.Value))
            );

            var rateLimitResult = await _requestRateLimitService.EnsureAllowedAsync(
                RateLimitAction.ResendRegistrationConfirmation,
                rateLimitIdentifier,
                cancellationToken
            );

            if (rateLimitResult.IsFailure)
            {
                return Result<ResendRegistrationConfirmationResponse>.Failure(rateLimitResult.Errors);
            }

            cancellationToken.ThrowIfCancellationRequested();

            var pendingRegistration = await _userPendingRegistrationReadRepository.GetActiveByFlowTokenAsync(
                registrationFlowToken,
                cancellationToken
            );

            if (pendingRegistration is null)
            {
                _logger.LogInformation(
                    "Registration confirmation resend rejected. Reason: PendingRegistrationNotFound."
                );

                return Result<ResendRegistrationConfirmationResponse>
                    .Failure(ResendRegistrationConfirmationErrors
                        .RegistrationNotFound<ResendRegistrationConfirmationCommandHandler>()
                    );
            }

            if (pendingRegistration.IsExpired(_clock.UtcNow))
            {
                _logger.LogInformation(
                    "Registration confirmation resend rejected. Reason: PendingRegistrationExpired, " +
                    "PendingRegistrationId: {PendingRegistrationId}.",
                    pendingRegistration.Id.Value
                );

                return Result<ResendRegistrationConfirmationResponse>
                    .Failure(ResendRegistrationConfirmationErrors
                        .RegistrationIsExpired<ResendRegistrationConfirmationCommandHandler>()
                    );
            }

            cancellationToken.ThrowIfCancellationRequested();

            var channel = pendingRegistration.Login.Type == LoginType.Email
                ? CommunicationChannel.Email
                : CommunicationChannel.Phone;

            var notificationRequest = NotificationRequest.Create(
                pendingRegistration.Id,
                pendingRegistration.Login,
                NotificationType.StartRegistration,
                channel
            );

            var notificationResult = await _notificationSender.SendCreateNotificationAsync(
                notificationRequest,
                cancellationToken
            );

            if (notificationResult.IsFailure)
            {
                _logger.LogWarning(
                    "Registration confirmation resend request failed. " +
                    "PendingRegistrationId: {PendingRegistrationId}, " +
                    "Channel: {Channel}, ErrorCodes: {ErrorCodes}.",
                    pendingRegistration.Id.Value,
                    channel,
                    string.Join(", ", notificationResult.Errors.Select(error => error.Code).Distinct())
                );

                return Result<ResendRegistrationConfirmationResponse>.Failure(notificationResult.Errors);
            }
            else
            {
                _logger.LogInformation(
                    "Registration confirmation resend request accepted. " +
                    "PendingRegistrationId: {PendingRegistrationId}, " +
                    "Channel: {Channel}.",
                    pendingRegistration.Id.Value,
                    channel
                );
            }

            var window = _requestRateLimitService.GetWindow(RateLimitAction.ResendRegistrationConfirmation);

            var retryAfterSeconds = (int)Math.Ceiling(window.TotalSeconds);

            return Result<ResendRegistrationConfirmationResponse>.Success(
                ResendRegistrationConfirmationResponse.Create(retryAfterSeconds)
            );
        }
    }
}
