using Authorization.Domain.Common.ValueObjects.PasswordUser;

namespace Authorization.Application.Abstractions.Security
{
    /// <summary>
    /// Визначає контракт хешування перевіреного пароля.
    ///
    /// (Defines the contract for hashing a validated password.)
    /// </summary>
    public interface IPasswordHasher
    {
        /// <summary>
        /// Хешує перевірений пароль і повертає доменне представлення хешу.
        ///
        /// (Hashes the validated password and returns the domain representation of the hash.)
        /// </summary>
        PasswordHash HashPassword(PlainPassword password);
    }
}
