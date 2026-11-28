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

        /// <summary>
        /// Повертає ідентифікатор авторизованого користувача
        /// з контексту поточного запиту.
        ///
        /// (Returns the authenticated user identifier
        /// from the current request context.)
        /// </summary>
        /// <remarks>
        /// Використовується сценаріями, які потребують ідентифікованого користувача.
        /// Наявність коректного контексту автентифікації забезпечує викликаючий шар.
        ///
        /// (Used by workflows that require an identified user.
        /// The calling layer ensures that a valid authentication context is available.)
        /// </remarks>
        /// <returns>
        /// Ідентифікатор поточного користувача.
        ///
        /// (The current user identifier.)
        /// </returns>
        Guid GetUserId();
    }
}
