using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Users.Aggregate;

namespace Authorization.Application.Abstractions.Persistence.ReadRepositories
{
    /// <summary>
    /// Визначає читання агрегату користувача за доменним логіном.
    ///
    /// (Defines reading a user aggregate by its domain login.)
    /// </summary>
    public interface IUserReadRepository
    {
        /// <summary>
        /// Читає агрегат користувача за доменним логіном.
        ///
        /// (Reads a user aggregate by its domain login.)
        /// </summary>
        /// <param name="login">
        /// Доменний логін користувача.
        ///
        /// (The user domain login.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Знайдений користувач або null, якщо відповідного запису немає.
        ///
        /// (The matching user, or null when no record exists.)
        /// </returns>
        Task<User?> GetUserByLoginAsync(
            Login login,
            CancellationToken cancellationToken = default);
    }
}
