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
            INotificationSender notificationSender)
        {
            _userPendingRegistrationReadRepository = userPendingRegistrationReadRepository;
            _clock = clock;
            _rateLimiter = rateLimiter;
            _userContext = userContext;
            _notificationSender = notificationSender;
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
                return Result<ResendRegistrationConfirmationResponse>.Failure(rateLimitResult.Errors);
            }

            var pendingRegistration = await _userPendingRegistrationReadRepository.GetByFlowTokenAsync(
                registrationFlowTokenResult.Value,
                cancellationToken
            );

            if (pendingRegistration is null)
            {
                return Result<ResendRegistrationConfirmationResponse>
                    .Failure(ResendRegistrationConfirmationErrors
                        .RegistrationNotFound<ResendRegistrationConfirmationCommandHandler>()
                    );
            }

            if (pendingRegistration.IsExpired(_clock.UtcNow))
            {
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
                return Result<ResendRegistrationConfirmationResponse>.Failure(notificationResult.Errors);
            }

            var window = _rateLimiter.GetWindow(RateLimitAction.ResendRegistrationConfirmation);

            var retryAfterSeconds = (int)Math.Ceiling(window.TotalSeconds);

            return Result<ResendRegistrationConfirmationResponse>.Success(
                ResendRegistrationConfirmationResponse.Create(retryAfterSeconds)
            );
        }
    }
}
