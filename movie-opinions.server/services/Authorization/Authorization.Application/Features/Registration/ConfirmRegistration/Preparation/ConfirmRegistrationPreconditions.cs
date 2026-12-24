using Authorization.Application.Abstractions.Services;
using Authorization.Application.Common.RateLimiting;
using Authorization.Domain.Common.Results;
using Authorization.Domain.UsersPendingRegistration.ValueObjects;
using System.Security.Cryptography;
using System.Text;

namespace Authorization.Application.Features.Registration.ConfirmRegistration.Preparation
{
    /// <summary>
    /// Виконує початкові перевірки можливості підтвердження реєстрації.
    ///
    /// (Checks the initial preconditions for registration confirmation.)
    /// </summary>
    internal sealed class ConfirmRegistrationPreconditions
    {
        private readonly IRequestRateLimitService _requestRateLimitService;

        /// <summary>
        /// Приймає сервіс перевірки обмежень частоти.
        ///
        /// (Accepts the rate-limit check service.)
        /// </summary>
        /// <param name="requestRateLimitService">
        /// Прикладний сервіс перевірки обмежень частоти.
        ///
        /// (The application rate-limit check service.)
        /// </param>
        public ConfirmRegistrationPreconditions(IRequestRateLimitService requestRateLimitService)
        {
            _requestRateLimitService = requestRateLimitService;
        }

        /// <summary>
        /// Створює доменний токен сценарію та перевіряє обмеження частоти підтвердження.
        ///
        /// (Parses the domain flow token and checks the confirmation rate limit.)
        /// </summary>
        /// <param name="registrationFlowToken">
        /// Сирий токен сценарію, наданий клієнтом.
        ///
        /// (The raw client-supplied flow token.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Перевірений доменний токен або очікувані помилки.
        ///
        /// (The validated domain token or expected errors.)
        /// </returns>
        public async Task<Result<RegistrationFlowToken>> EnsureCanProceedAsync(
            string registrationFlowToken,
            CancellationToken cancellationToken = default)
        {
            var registrationFlowTokenResult = RegistrationFlowToken.Parse(registrationFlowToken);

            if (registrationFlowTokenResult.IsFailure)
            {
                return Result<RegistrationFlowToken>.Failure(registrationFlowTokenResult.Errors);
            }

            var registrationToken = registrationFlowTokenResult.Value;

            var rateLimitIdentifier = Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(registrationToken.Value))
            );

            var rateLimitResult = await _requestRateLimitService.EnsureAllowedAsync(
                RateLimitAction.ConfirmRegistration,
                rateLimitIdentifier,
                cancellationToken
            );

            if (rateLimitResult.IsFailure)
            {
                return Result<RegistrationFlowToken>.Failure(rateLimitResult.Errors);
            }

            return Result<RegistrationFlowToken>.Success(registrationToken);
        }
    }
}
