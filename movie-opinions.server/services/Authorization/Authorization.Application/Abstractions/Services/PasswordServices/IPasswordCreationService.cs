using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects.PasswordUser;

namespace Authorization.Application.Abstractions.Services.PasswordServices
{
    /// <summary>
    /// Визначає прикладний сервіс підготовки нового доменного пароля.
    ///
    /// (Defines the application service for preparing a new domain password.)
    /// </summary>
    public interface IPasswordCreationService
    {
        /// <summary>
        /// Перевіряє новий пароль і готує його доменне представлення на основі хешу.
        ///
        /// (Validates a new password and prepares its hash-based domain representation.)
        /// </summary>
        /// <param name="rawPassword">
        /// Новий пароль у відкритому вигляді.
        ///
        /// (The new plaintext password.)
        /// </param>
        /// <returns>
        /// Створений Password або очікувані помилки валідації.
        ///
        /// (The created Password or expected validation errors.)
        /// </returns>
        Result<Password> Create(string rawPassword);
    }
}
