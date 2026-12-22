using Authorization.Domain.Users.Entities.UsersRefreshToken;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.RefreshTokens;

namespace Authorization.Application.Abstractions.Persistence.ReadRepositories
{
    /// <summary>
    /// Визначає контракт читання refresh-токенів користувачів
    /// без блокування для запису.
    ///
    /// (Defines the user refresh-token read contract
    /// without acquiring a write lock.)
    /// </summary>
    /// <remarks>
    /// Попереднє читання дозволяє визначити власника токена,
    /// але не замінює повторне читання під блокуванням.
    ///
    /// (The preliminary read identifies the token owner
    /// but does not replace a subsequent locked read.)
    /// </remarks>
    public interface IUserRefreshTokenReadRepository
    {
        /// <summary>
        /// Завантажує refresh-токен за його доменним значенням
        /// без блокування для запису.
        ///
        /// (Loads a refresh token by its domain value
        /// without acquiring a write lock.)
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
        /// Читання не підтверджує можливість споживання токена.
        /// Токен зі збереженим статусом Active не відфільтровується
        /// лише через завершення строку його дії. Остаточну
        /// перевірку виконує домен після повторного читання.
        ///
        /// (The read does not establish whether the token can be consumed.
        /// A token with stored Active status is not filtered out solely
        /// because its lifetime has elapsed. Final validation is performed
        /// by the domain after the subsequent read.)
        /// </remarks>
        Task<UserRefreshToken?> GetByTokenAsync(
            RefreshToken refreshToken,
            CancellationToken cancellationToken = default);
    }
}
