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
using System.Security.Cryptography;
using System.Text;

namespace Authorization.Application.Features.Authentication.PasswordReset.ResendPasswordResetConfirmation
{
    internal class ResendPasswordResetConfirmationCommandHandler
        : IRequestHandler<ResendPasswordResetConfirmationCommand, Result<ResendPasswordResetConfirmationResponse>>
    {
        private readonly IRequestRateLimitService _requestRateLimitService;
        private readonly IUserPasswordResetReadRepository _userPasswordResetReadRepository;
        private readonly IUserReadRepository _userReadRepository;
        private readonly ILogger<ResendPasswordResetConfirmationCommandHandler> _logger;
        private readonly IClock _clock;
        private readonly INotificationSender _notificationSender;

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

        public async Task<Result<ResendPasswordResetConfirmationResponse>> Handle(
            ResendPasswordResetConfirmationCommand command,
            CancellationToken cancellationToken = default)
        {
            var passwordResetId = UserPasswordResetId.Restore(command.PasswordResetFlowToken);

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
