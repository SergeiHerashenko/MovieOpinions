using Authorization.Application.Common.Security;
using Authorization.Domain.Results;
using Authorization.Domain.Users.Aggregate;

namespace Authorization.Application.Abstractions.Services
{
    /// <summary>
    /// Визначає створення даних авторизаційної сесії користувача.
    ///
    /// (Defines creation of user authorization session data.)
    /// </summary>
    public interface ITokenService
    {
        /// <summary>
        /// Створює access-токен і новий доменний refresh-токен для користувача.
        ///
        /// (Creates an access token and a new domain refresh token for the user.)
        /// </summary>
        /// <remarks>
        /// Refresh-токен і зміна агрегату формуються в пам’яті; їх збереження організовує викликаючий сценарій.
        ///
        /// (The refresh token and aggregate change are created in memory; the calling use case coordinates
        /// persistence.)
        /// </remarks>
        /// <returns>
        /// Підготовлені дані сесії або очікувані помилки її створення.
        ///
        /// (Prepared session data or expected session-creation errors.)
        /// </returns>
        Result<TokenResponse> CreateUserSession(
            User user,
            CancellationToken cancellationToken = default);
    }
}
