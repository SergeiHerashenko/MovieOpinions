using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.DevicesInfo;

namespace Authorization.Application.Abstractions.UserContext
{
    /// <summary>
    /// Визначає доступ до контексту клієнтського запиту.
    ///
    /// (Defines access to the client request context.)
    /// </summary>
    public interface IUserContext
    {
        /// <summary>
        /// Повертає текстове представлення IP-адреси клієнта.
        ///
        /// (Gets the textual client IP address.)
        /// </summary>
        /// <returns>
        /// IP-адреса до доменної валідації.
        ///
        /// (The IP address before domain validation.)
        /// </returns>
        string GetIpAddress();

        /// <summary>
        /// Повертає доменну інформацію про клієнтський пристрій.
        ///
        /// (Gets domain information about the client device.)
        /// </summary>
        /// <returns>
        /// Інформація про пристрій.
        ///
        /// (The device information.)
        /// </returns>
        DeviceInfo InfoDevice();

        /// <summary>
        /// Повертає доступну інформацію про місцезнаходження клієнта.
        ///
        /// (Gets available information about the client location.)
        /// </summary>
        /// <returns>
        /// Місцезнаходження або null, якщо воно невідоме.
        ///
        /// (The location or null when unknown.)
        /// </returns>
        string? GetLocation();

        /// <summary>
        /// Повертає ідентифікатор поточного користувача з контексту запиту.
        ///
        /// (Gets the current user identifier from the request context.)
        /// </summary>
        /// <returns>
        /// Непорожній ідентифікатор автентифікованого користувача.
        ///
        /// (The non-empty identifier of the authenticated user.)
        /// </returns>
        /// <remarks>
        /// Викликається в автентифікованих сценаріях. Реалізація має
        /// отримувати ідентифікатор з перевіреного контексту,
        /// а не з довільних даних клієнтського запиту.
        ///
        /// (Called by authenticated workflows. The implementation must
        /// obtain the identifier from a verified context rather than
        /// arbitrary client-supplied request data.)
        /// </remarks>
        Guid GetUserId();
    }
}
