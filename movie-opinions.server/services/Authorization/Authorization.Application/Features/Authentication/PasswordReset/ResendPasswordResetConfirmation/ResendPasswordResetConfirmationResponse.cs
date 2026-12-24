using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Domain.Common.Exceptions.Enums;

namespace Authorization.Application.Features.Authentication.PasswordReset.ResendPasswordResetConfirmation
{
    /// <summary>
    /// Містить відповідь про прийнятий запит повторного надсилання сповіщення для відновлення пароля.
    ///
    /// (Contains the response to an accepted password reset notification resend request.)
    /// </summary>
    public class ResendPasswordResetConfirmationResponse
    {
        /// <summary>
        /// Налаштоване вікно очікування повторного запиту в секундах.
        ///
        /// (The configured interval before a retry, in seconds.)
        /// </summary>
        /// <remarks>
        /// Це номінальне вікно обмеження, а не виміряний залишок часу поточного ліміту.
        ///
        /// (This is the nominal rate-limit window, not the measured remaining time of the current limit.)
        /// </remarks>
        public int RetryAfterSeconds { get; }

        /// <summary>
        /// Ініціалізує відповідь повторного надсилання.
        ///
        /// (Initializes the resend confirmation response.)
        /// </summary>
        /// <param name="retryAfterSeconds">
        /// Налаштоване вікно повторного запиту в секундах.
        ///
        /// (The configured retry window in seconds.)
        /// </param>
        private ResendPasswordResetConfirmationResponse(int retryAfterSeconds)
        {
            RetryAfterSeconds = retryAfterSeconds;
        }

        /// <summary>
        /// Створює відповідь із додатною тривалістю вікна повторного запиту.
        ///
        /// (Creates a response with a positive retry window duration.)
        /// </summary>
        /// <param name="retryAfterSeconds">
        /// Налаштоване вікно повторного запиту в секундах.
        ///
        /// (The configured retry window in seconds.)
        /// </param>
        /// <returns>
        /// Створена відповідь повторного надсилання.
        ///
        /// (The created resend response.)
        /// </returns>
        /// <exception cref="ApplicationInvalidOperationException">
        /// Передано недодатне значення тривалості вікна.
        ///
        /// (A non-positive window duration was supplied.)
        /// </exception>
        public static ResendPasswordResetConfirmationResponse Create(int retryAfterSeconds)
        {
            if (retryAfterSeconds <= 0)
            {
                throw ApplicationInvalidOperationException.UnsupportedValue<ResendPasswordResetConfirmationResponse>(
                    nameof(retryAfterSeconds),
                    OperationType.Create
                );
            }

            return new ResendPasswordResetConfirmationResponse(retryAfterSeconds);
        }
    }
}
