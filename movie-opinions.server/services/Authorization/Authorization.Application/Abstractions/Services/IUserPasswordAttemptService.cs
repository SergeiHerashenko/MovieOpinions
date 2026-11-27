using Authorization.Application.Services.OperationResult;
using Authorization.Domain.Users.Aggregate;

namespace Authorization.Application.Abstractions.Services
{
    /// <summary>
    /// Перевіряє введений пароль і координує доменну фіксацію невдалої спроби.
    ///
    /// (Verifies a supplied password and coordinates domain recording of a failed attempt.)
    /// </summary>
    /// <remarks>
    /// Сервіс працює із переданим агрегатом; транзакцію та збереження організовує викликач.
    ///
    /// (The service operates on the supplied aggregate; the caller coordinates the transaction and persistence.)
    /// </remarks>
    public interface IUserPasswordAttemptService
    {
        /// <summary>
        /// Перевіряє пароль або імітує перевірку для відсутнього користувача.
        ///
        /// (Verifies the password or performs a dummy verification for an absent user.)
        /// </summary>
        /// <remarks>
        /// Невірний пароль на наявному користувачі передається до RecordFailedPasswordAttempt. Успішна фіксація спроби
        /// повертається як відмова з UserChanged == true; сам сервіс нічого не зберігає.
        ///
        /// (An incorrect password for an existing user is passed to RecordFailedPasswordAttempt. A successfully
        /// recorded attempt is returned as a failure with UserChanged == true; the service does not persist anything.)
        /// </remarks>
        /// <param name="user">
        /// Користувач для перевірки або null, якщо його не знайдено.
        ///
        /// (The user to verify, or null if not found.)
        /// </param>
        /// <param name="rawPassword">
        /// Введений пароль без попереднього застосування правил складності нового пароля.
        ///
        /// (The supplied password, without prior application of new-password complexity rules.)
        /// </param>
        /// <returns>
        /// Результат перевірки з помилками та ознакою змін користувача.
        ///
        /// (The verification result, including errors and the user-change flag.)
        /// </returns>
        UserOperationResult Process(
            User? user,
            string rawPassword);
    }
}
