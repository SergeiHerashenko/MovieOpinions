using Authorization.Application.Common.Security;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.DevicesInfo;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.IpAddresses;

namespace Authorization.Application.Abstractions.Services
{
    /// <summary>
    /// Визначає прикладний контракт підготовки сесії користувача.
    ///
    /// (Defines the application user-session preparation contract.)
    /// </summary>
    public interface ITokenService
    {
        /// <summary>
        /// Формує access-токен та створює refresh-токен у переданому агрегаті.
        ///
        /// (Builds an access token and creates a refresh token on the supplied
        /// aggregate.)
        /// </summary>
        /// <param name="user">
        /// Агрегат користувача.
        ///
        /// (The user aggregate.)
        /// </param>
        /// <param name="now">
        /// Час поточної операції.
        ///
        /// (The current operation time.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <param name="ipAddress">
        /// Підготовлена IP-адреса або null для отримання з контексту.
        ///
        /// (The prepared IP address or null to resolve it from request
        /// context.)
        /// </param>
        /// <param name="deviceInfo">
        /// Підготовлені дані пристрою або null для отримання з контексту.
        ///
        /// (The prepared device details or null to resolve them from request
        /// context.)
        /// </param>
        /// <returns>
        /// Підготовлені токени або очікувані помилки створення сесії.
        ///
        /// (The prepared tokens or expected session creation errors.)
        /// </returns>
        /// <remarks>
        /// Передані IP-адреса та пристрій використовуються без повторного
        /// отримання. Збереження змін агрегату належить викликачу.
        ///
        /// (The supplied IP address and device details are reused without
        /// resolving them again. The caller persists aggregate changes.)
        /// </remarks>
        Result<TokenResponse> CreateUserSession(
            User user,
            DateTimeOffset now,
            CancellationToken cancellationToken = default,
            IpAddress? ipAddress = null,
            DeviceInfo? deviceInfo = null);
    }
}
