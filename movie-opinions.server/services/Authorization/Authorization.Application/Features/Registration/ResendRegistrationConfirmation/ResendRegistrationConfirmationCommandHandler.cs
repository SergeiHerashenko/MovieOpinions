using Authorization.Application.Abstractions.Clock;
using Authorization.Application.Abstractions.Communication;
using Authorization.Application.Abstractions.Persistence.ReadRepositories;
using Authorization.Application.Abstractions.RateLimiting;
using Authorization.Application.Abstractions.UserContext;
using Authorization.Application.Common.RateLimiting;
using Authorization.Application.Contracts.Common;
using Authorization.Application.Contracts.Notifications;
using Authorization.Application.Features.Registration.ResendRegistrationConfirmation.Errors;
using Authorization.Domain.Common.Enums;
using Authorization.Domain.Results;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.IpAddresses;
using Authorization.Domain.UsersPendingRegistration.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Registration.ResendRegistrationConfirmation
{
    /// <summary>
    /// Координує повторне надсилання підтвердження без поновлення самої реєстрації.
    ///
    /// (Coordinates resending confirmation without renewing the registration itself.)
    /// </summary>
    public class ResendRegistrationConfirmationCommandHandler
        : IRequestHandler<ResendRegistrationConfirmationCommand, Result<ResendRegistrationConfirmationResponse>>
    {
        private readonly IUserPendingRegistrationReadRepository _userPendingRegistrationReadRepository;
        private readonly IClock _clock;
        private readonly IRateLimiter _rateLimiter;
        private readonly IUserContext _userContext;
        private readonly INotificationSender _notificationSender;
        private readonly ILogger<ResendRegistrationConfirmationCommandHandler> _logger;

        /// <summary>
        /// Приймає залежності читання реєстрації, перевірки ліміту й надсилання повідомлення.
        ///
        /// (Accepts dependencies for reading the registration, applying limits, and submitting notifications.)
        /// </summary>
        public ResendRegistrationConfirmationCommandHandler(
            IUserPendingRegistrationReadRepository userPendingRegistrationReadRepository,
            IClock clock,
            IRateLimiter rateLimiter,
            IUserContext userContext,
            INotificationSender notificationSender,
            ILogger<ResendRegistrationConfirmationCommandHandler> logger)
        {
            _userPendingRegistrationReadRepository = userPendingRegistrationReadRepository;
            _clock = clock;
            _rateLimiter = rateLimiter;
            _userContext = userContext;
            _notificationSender = notificationSender;
            _logger = logger;
        }

        /// <summary>
        /// Застосовує лімітер до читання, перевіряє наявність і строк дії реєстрації та передає запит на повторне
        /// повідомлення.
        ///
        /// (Applies the limiter before reading, checks registration existence and expiration, and submits a resend
        /// notification.)
        /// </summary>
        /// <remarks>
        /// Ідентифікатор лімітера — flow token. Помилка явного надсилання повертається викликачу; пароль, токен і
        /// строк дії реєстрації зберігаються.
        ///
        /// (The limiter identifier is the flow token. An explicit delivery failure is returned to the caller; the
        /// registration password, token, and expiration remain unchanged.)
        /// </remarks>
        /// <returns>
        /// Налаштований інтервал до наступної спроби в секундах або очікувані помилки сценарію.
        ///
        /// (The configured delay before another attempt in seconds, or expected use case errors.)
        /// </returns>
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

            var ipAddressResult = IpAddress.Create(_userContext.GetIpAddress());

            if (ipAddressResult.IsFailure)
            {
                return Result<ResendRegistrationConfirmationResponse>.Failure(ipAddressResult.Errors);
            }

            var rateLimitResult = await _rateLimiter.EnsureAllowedAsync(
                RateLimitAction.ResendRegistrationConfirmation,
                ipAddressResult.Value,
                registrationFlowToken.Value,
                cancellationToken
            );

            cancellationToken.ThrowIfCancellationRequested();

            if (rateLimitResult.IsFailure)
            {
                _logger.LogWarning(
                    "Request stopped by rate-limit check. Action: {RateLimitAction}, ErrorCodes: {ErrorCodes}.",
                    RateLimitAction.ResendRegistrationConfirmation,
                    string.Join(", ", rateLimitResult.Errors.Select(error => error.Code).Distinct())
                );

                return Result<ResendRegistrationConfirmationResponse>.Failure(rateLimitResult.Errors);
            }

            var pendingRegistration = await _userPendingRegistrationReadRepository.GetByFlowTokenAsync(
                registrationFlowTokenResult.Value,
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
                    "Registration confirmation resend request failed. PendingRegistrationId: {PendingRegistrationId}, " +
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
                    "Registration confirmation resend request accepted. PendingRegistrationId: {PendingRegistrationId}, " +
                    "Channel: {Channel}.",
                    pendingRegistration.Id.Value,
                    channel
                );
            }

            var window = _rateLimiter.GetWindow(RateLimitAction.ResendRegistrationConfirmation);

            var retryAfterSeconds = (int)Math.Ceiling(window.TotalSeconds);

            return Result<ResendRegistrationConfirmationResponse>.Success(
                ResendRegistrationConfirmationResponse.Create(retryAfterSeconds)
            );
        }
    }
}
