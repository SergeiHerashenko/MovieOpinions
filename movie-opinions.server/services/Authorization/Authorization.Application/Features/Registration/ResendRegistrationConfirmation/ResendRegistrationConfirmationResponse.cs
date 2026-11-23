using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Domain.Common.Exceptions.Enums;

namespace Authorization.Application.Features.Registration.ResendRegistrationConfirmation
{
    /// <summary>
    /// Передає рекомендований інтервал до наступної спроби повторного надсилання.
    ///
    /// (Carries the recommended delay before another confirmation resend attempt.)
    /// </summary>
    public class ResendRegistrationConfirmationResponse
    {
        /// <summary>
        /// Повна налаштована тривалість вікна лімітера в секундах, округлена вгору.
        ///
        /// (The full configured limiter window in seconds, rounded up.)
        /// </summary>
        /// <remarks>
        /// У поточному флоу це не виміряний залишок уже активного обмеження.
        ///
        /// (In the current flow, this is not a measured remainder of an already active cooldown.)
        /// </remarks>
        public int RetryAfterSeconds { get; }

        /// <summary>
        /// Зберігає підготовлений інтервал до наступної спроби надсилання.
        ///
        /// (Stores the prepared delay before the next resend attempt.)
        /// </summary>
        private ResendRegistrationConfirmationResponse(int retryAfterSeconds)
        {
            RetryAfterSeconds = retryAfterSeconds;
        }

        /// <summary>
        /// Формує відповідь із додатним інтервалом повторної спроби.
        ///
        /// (Builds a response with a positive retry interval.)
        /// </summary>
        /// <exception cref="ApplicationInvalidOperationException">
        /// Значення інтервалу дорівнює нулю або є від’ємним.
        ///
        /// (The interval is zero or negative.)
        /// </exception>
        public static ResendRegistrationConfirmationResponse Create(int retryAfterSeconds)
        {
            if (retryAfterSeconds <= 0)
            {
                throw ApplicationInvalidOperationException.UnsupportedValue<ResendRegistrationConfirmationResponse>(
                    nameof(retryAfterSeconds),
                    OperationType.Create
                );
            }

            return new ResendRegistrationConfirmationResponse(retryAfterSeconds);
        }
    }
}
