using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.DevicesInfo;

namespace Authorization.Application.Abstractions.UserContext
{
    /// <summary>
    /// Надає дані контексту поточного запиту, зокрема для неавторизованого користувача.
    ///
    /// (Provides current request context, including for an unauthenticated user.)
    /// </summary>
    public interface IUserContext
    {
        /// <summary>
        /// Повертає IP-адресу клієнта в початковому рядковому представленні.
        ///
        /// (Returns the client IP address in its raw string representation.)
        /// </summary>
        string GetIpAddress();

        /// <summary>
        /// Повертає доменне представлення пристрою поточного клієнта.
        ///
        /// (Returns the current client’s device information as a domain value object.)
        /// </summary>
        DeviceInfo InfoDevice();

        /// <summary>
        /// Повертає доступний опис місцезнаходження клієнта або null, якщо його не визначено.
        ///
        /// (Returns available client location information, or null when it is unknown.)
        /// </summary>
        string? GetLocation();
    }
}
