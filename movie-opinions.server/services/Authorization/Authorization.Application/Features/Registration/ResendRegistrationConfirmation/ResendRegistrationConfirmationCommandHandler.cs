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

namespace Authorization.Application.Features.Registration.ResendRegistrationConfirmation
{
    internal class ResendRegistrationConfirmationCommandHandler
        : IRequestHandler<ResendRegistrationConfirmationCommand, Result<ResendRegistrationConfirmationResponse>>
    {
        private readonly IRequestRateLimitService _requestRateLimitService;
        private readonly IUserPendingRegistrationReadRepository _userPendingRegistrationReadRepository;
        private readonly IClock _clock;
        private readonly INotificationSender _notificationSender;
        private readonly ILogger<ResendRegistrationConfirmationCommandHandler> _logger;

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

            var rateLimitResult = await _requestRateLimitService.EnsureAllowedAsync(
                RateLimitAction.ResendRegistrationConfirmation,
                registrationFlowToken.Value,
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
