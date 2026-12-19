using Authorization.Application.Common.RateLimiting;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.IpAddresses;

namespace Authorization.Application.Abstractions.RateLimiting
{
    /// <summary>
    /// Визначає низькорівневий контракт обмеження частоти запитів.
    ///
    /// (Defines the lower-level request rate-limiting contract.)
    /// </summary>
    public interface IRateLimiter
    {
        /// <summary>
        /// Перевіряє допустимість дії за IP-адресою та ідентифікатором.
        ///
        /// (Checks whether an action is allowed for the IP address and identifier.)
        /// </summary>
        /// <param name="rateLimitAction">
        /// Тип обмежуваної дії.
        ///
        /// (The rate-limited action type.)
        /// </param>
        /// <param name="ipAddress">
        /// Доменна IP-адреса клієнта.
        ///
        /// (The client domain IP address.)
        /// </param>
        /// <param name="identifier">
        /// Ідентифікатор, пов’язаний із запитом.
        ///
        /// (The request-associated identifier.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The cancellation token.)
        /// </param>
        /// <returns>
        /// Успіх, якщо дію дозволено, або очікувана відмова.
        ///
        /// (Success if the action is allowed, or an expected denial.)
        /// </returns>
        Task<Result> EnsureAllowedAsync(
            RateLimitAction rateLimitAction,
            IpAddress ipAddress,
            string identifier,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Повертає налаштоване вікно обмеження частоти для дії.
        ///
        /// (Gets the configured rate-limit window for an action.)
        /// </summary>
        /// <param name="rateLimitAction">
        /// Тип обмежуваної дії.
        ///
        /// (The rate-limited action type.)
        /// </param>
        /// <returns>
        /// Тривалість вікна обмеження.
        ///
        /// (The rate-limit window duration.)
        /// </returns>
        TimeSpan GetWindow(RateLimitAction rateLimitAction);
    }
}
