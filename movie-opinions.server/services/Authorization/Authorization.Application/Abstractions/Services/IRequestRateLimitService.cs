using Authorization.Application.Common.RateLimiting;
using Authorization.Domain.Common.Results;

namespace Authorization.Application.Abstractions.Services
{
    /// <summary>
    /// Визначає прикладну перевірку обмежень частоти з урахуванням контексту поточного запиту.
    ///
    /// (Defines application-level rate-limit checks using the current request context.)
    /// </summary>
    public interface IRequestRateLimitService
    {
        /// <summary>
        /// Перевіряє, чи дозволена дія з урахуванням IP-адреси поточного запиту.
        ///
        /// (Checks whether the action is allowed for the current request IP address.)
        /// </summary>
        /// <param name="action">
        /// Тип операції, для якої застосовується обмеження.
        ///
        /// (The operation type to rate-limit.)
        /// </param>
        /// <param name="identifier">
        /// Ідентифікатор запиту або суб’єкта дії.
        ///
        /// (The request or action-subject identifier.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The cancellation token.)
        /// </param>
        /// <returns>
        /// Успіх або помилки підготовки IP-адреси чи обмеження частоти.
        ///
        /// (Success or errors from IP address preparation or rate limiting.)
        /// </returns>
        Task<Result> EnsureAllowedAsync(
            RateLimitAction action,
            string identifier,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Повертає налаштовану тривалість вікна обмеження для заданої дії.
        ///
        /// (Gets the configured rate-limit window duration for the action.)
        /// </summary>
        /// <param name="action">
        /// Тип дії, для якої визначено обмеження частоти.
        ///
        /// (The action type associated with a rate limit.)
        /// </param>
        /// <returns>
        /// Налаштована тривалість вікна обмеження частоти, а не фактичний залишок часу.
        ///
        /// (The configured rate-limit window duration, not the actual remaining time.)
        /// </returns>
        TimeSpan GetWindow(RateLimitAction action);
    }
}
