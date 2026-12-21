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
        /// Підготовлює access-токен та створює refresh-токен у переданому агрегаті.
        ///
        /// (Prepares an access token and creates a refresh token on the supplied aggregate.)
        /// </summary>
        /// <param name="user">
        /// Агрегат користувача.
        ///
        /// (The user aggregate.)
        /// </param>
        /// <param name="now">
        /// Час поточної прикладної операції.
        ///
        /// (The current application operation time.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Підготовлені токени або очікувані помилки створення сесії.
        ///
        /// (The prepared tokens or expected session creation errors.)
        /// </returns>
        /// <remarks>
        /// Збереження змін агрегату належить викликачу;
        /// створення сесії саме по собі не виконує запис до бази даних.
        ///
        /// (The caller owns aggregate change persistence;
        /// session creation itself does not write to the database.)
        /// </remarks>
        Result<TokenResponse> CreateUserSession(
            User user,
            DateTimeOffset now,
            CancellationToken cancellationToken = default,
            IpAddress? ipAddress = null,
            DeviceInfo? deviceInfo = null);
    }
}
