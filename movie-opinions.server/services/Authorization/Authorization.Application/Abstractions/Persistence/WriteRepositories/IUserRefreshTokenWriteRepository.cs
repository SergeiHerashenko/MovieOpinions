using Authorization.Domain.Users.AggregateChanges.RefreshTokens;
using Authorization.Domain.Users.Entities.UsersRefreshToken;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.RefreshTokens;

namespace Authorization.Application.Abstractions.Persistence.WriteRepositories
{
    /// <summary>
    /// Визначає контракт доступу до refresh-токенів для сценаріїв запису.
    ///
    /// (Defines refresh-token data access for write workflows.)
    /// </summary>
    public interface IUserRefreshTokenWriteRepository
    {
        /// <summary>
        /// Зберігає створену сутність refresh-токена користувача.
        ///
        /// (Persists the created user refresh-token entity.)
        /// </summary>
        /// <param name="userRefreshToken">
        /// Створена сутність refresh-токена користувача.
        ///
        /// (The created user refresh-token entity.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Завдання виконання операції.
        ///
        /// (The operation task.)
        /// </returns>
        Task CreateRefreshTokenAsync(
            UserRefreshToken userRefreshToken,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Застосовує зафіксовану зміну сутності refresh-токена.
        ///
        /// (Applies the recorded refresh-token entity change.)
        /// </summary>
        /// <param name="entity">
        /// Зміна refresh-токена з агрегату.
        ///
        /// (The refresh-token aggregate change.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Завдання виконання операції.
        ///
        /// (The operation task.)
        /// </returns>
        Task UpdateRefreshTokenAsync(
            UserRefreshTokenUpdated entity,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Завантажує refresh-токен за значенням із блокуванням для подальшої зміни.
        ///
        /// (Loads a refresh token by value with a lock for subsequent modification.)
        /// </summary>
        /// <param name="refreshToken">
        /// Доменне значення refresh-токена для пошуку.
        ///
        /// (The domain refresh-token value to look up.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Знайдена сутність або null, якщо запису немає.
        ///
        /// (The located entity, or null if no record exists.)
        /// </returns>
        /// <remarks>
        /// Блокування повинно діяти в межах транзакції викликача.
        /// Пошук за значенням не підтверджує належність токена
        /// поточному користувачу чи допустимість його стану.
        /// Якщо сценарій блокує також користувача, дотримується
        /// порядок User, потім Token.
        ///
        /// (The lock must remain in effect within the caller transaction.
        /// Lookup by value does not establish token ownership or whether
        /// its state permits the intended operation. If the workflow also
        /// locks the user, the order is User, then Token.)
        /// </remarks>
        Task<UserRefreshToken?> GetByTokenForUpdateAsync(
            RefreshToken refreshToken,
            CancellationToken cancellationToken = default);
    }
}
