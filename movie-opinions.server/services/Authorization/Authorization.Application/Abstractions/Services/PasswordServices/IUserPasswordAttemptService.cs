using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Aggregate;

namespace Authorization.Application.Abstractions.Services.PasswordServices
{
    /// <summary>
    /// Визначає прикладну перевірку парольної спроби.
    ///
    /// (Defines application-level password attempt verification.)
    /// </summary>
    public interface IUserPasswordAttemptService
    {
        /// <summary>
        /// Перевіряє пароль і фіксує невдалу спробу за правилами домену.
        ///
        /// (Verifies a password and records failed attempts under domain
        /// rules.)
        /// </summary>
        /// <param name="user">
        /// Завантажений користувач або null, якщо запису немає.
        ///
        /// (The loaded user or null if no record exists.)
        /// </param>
        /// <param name="rawPassword">
        /// Пароль спроби у відкритому вигляді.
        ///
        /// (The attempted plaintext password.)
        /// </param>
        /// <param name="now">
        /// Час поточної операції.
        ///
        /// (The current operation time.)
        /// </param>
        /// <returns>
        /// Успіх перевірки або діагностичні помилки відмови.
        ///
        /// (Verification success or diagnostic rejection errors.)
        /// </returns>
        /// <remarks>
        /// За відсутності користувача виконується імітація перевірки. Невдала
        /// спроба може змінити агрегат; викликач зберігає зміни.
        ///
        /// (Dummy verification is used for a missing user. A failed attempt may
        /// change the aggregate; the caller persists changes.)
        /// </remarks>
        Result Process(User? user, string rawPassword, DateTimeOffset now);
    }
}
