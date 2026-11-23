using Authorization.Application.Common.RateLimiting;
using Authorization.Domain.Results;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.IpAddresses;

namespace Authorization.Application.Abstractions.RateLimiting
{
    /// <summary>
    /// Визначає перевірку дозволеної частоти виконання дій.
    ///
    /// (Defines checks for the permitted frequency of actions.)
    /// </summary>
    public interface IRateLimiter
    {
        /// <summary>
        /// Перевіряє та враховує спробу виконання дії для переданих IP-адреси та ідентифікатора.
        ///
        /// (Checks and accounts for an action attempt using the supplied IP address and identifier.)
        /// </summary>
        /// <param name="rateLimitAction">
        /// Дія, для якої застосовується налаштований ліміт.
        ///
        /// (The action whose configured limit is applied.)
        /// </param>
        /// <param name="ipAddress">
        /// Перевірена IP-адреса клієнта.
        ///
        /// (The validated client IP address.)
        /// </param>
        /// <param name="identifier">
        /// Ідентифікатор, за яким групуються спроби: наприклад логін або flow token. Значення токена передається зі
        /// збереженням регістру.
        ///
        /// (The identifier used to group attempts, such as a login or flow token. Token values retain their
        /// original case.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Успіх або очікувана помилка перевищення дозволеної частоти.
        ///
        /// (Success or an expected rate-limit rejection.)
        /// </returns>
        Task<Result> EnsureAllowedAsync(
            RateLimitAction rateLimitAction,
            IpAddress ipAddress,
            string identifier,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Повертає налаштовану тривалість вікна обмеження для вказаної дії.
        ///
        /// (Returns the configured rate-limit window duration for the specified action.)
        /// </summary>
        /// <remarks>
        /// Не враховує нову спробу. Повертає тривалість вікна, а не фактичний залишок чинного обмеження.
        ///
        /// (Does not register an attempt. Returns the window duration rather than the actual remaining cooldown.)
        /// </remarks>
        TimeSpan GetWindow(RateLimitAction rateLimitAction);
    }
}
