using Authorization.Application.Abstractions.Services;
using Authorization.Application.Common.RateLimiting;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.UserPasswordResetIds;

namespace Authorization.Application.Features.Authentication.PasswordReset.ConfirmPasswordResetRequest.Preparation
{
    /// <summary>
    /// Виконує попередню перевірку ідентифікатора запиту та обмеження частоти його підтвердження.
    ///
    /// (Performs preliminary request identifier validation and confirmation rate limiting.)
    /// </summary>
    internal sealed class ConfirmPasswordResetRequestPreconditions
    {
        private readonly IRequestRateLimitService _requestRateLimitService;

        /// <summary>
        /// Приймає сервіс обмеження частоти запитів.
        ///
        /// (Accepts the request rate limiting service.)
        /// </summary>
        /// <param name="requestRateLimitService">
        /// Сервіс обмеження частоти прикладних запитів.
        ///
        /// (The application request rate limiting service.)
        /// </param>
        public ConfirmPasswordResetRequestPreconditions(IRequestRateLimitService requestRateLimitService)
        {
            _requestRateLimitService = requestRateLimitService;
        }

        /// <summary>
        /// Перетворює зовнішній Guid у типізований ідентифікатор та перевіряє дозвіл на продовження сценарію за
        /// обмеженням частоти.
        ///
        /// (Converts an external Guid to a strongly typed identifier and checks whether rate limiting allows the
        /// workflow to proceed.)
        /// </summary>
        /// <param name="resetPasswordId">
        /// Зовнішнє значення ідентифікатора запиту.
        ///
        /// (The externally supplied request identifier.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Перевірений типізований ідентифікатор або очікувані помилки.
        ///
        /// (The validated strongly typed identifier, or expected errors.)
        /// </returns>
        public async Task<Result<UserPasswordResetId>> EnsureCanProceedAsync(
            Guid resetPasswordId,
            CancellationToken cancellationToken = default)
        {
            var passwordResetIdResult = UserPasswordResetId.Parse(resetPasswordId);

            if (passwordResetIdResult.IsFailure)
            {
                return Result<UserPasswordResetId>.Failure(passwordResetIdResult.Errors);
            }

            var passwordResetId = passwordResetIdResult.Value;

            var rateLimitResult = await _requestRateLimitService.EnsureAllowedAsync(
                RateLimitAction.ConfirmResetPasswordRequest,
                passwordResetId.Value.ToString(),
                cancellationToken
            );

            if (rateLimitResult.IsFailure)
            {
                return Result<UserPasswordResetId>.Failure(rateLimitResult.Errors);
            }

            return Result<UserPasswordResetId>.Success(passwordResetId);
        }
    }
}
