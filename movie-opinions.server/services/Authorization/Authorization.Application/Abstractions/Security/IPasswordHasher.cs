using Authorization.Domain.Common.ValueObjects.PasswordUser;

namespace Authorization.Application.Abstractions.Security
{
    /// <summary>
    /// Визначає хешування пароля, перевірку за збереженим хешем та імітацію перевірки.
    ///
    /// (Defines password hashing, verification against a stored hash, and dummy verification.)
    /// </summary>
    public interface IPasswordHasher
    {
        /// <summary>
        /// Хешує перевірений пароль і повертає доменне представлення хешу.
        ///
        /// (Hashes the validated password and returns the domain representation of the hash.)
        /// </summary>
        PasswordHash HashPassword(PlainPassword password);

        /// <summary>
        /// Виконує імітацію перевірки пароля, коли користувача не знайдено.
        ///
        /// (Performs a dummy password verification when the user is not found.)
        /// </summary>
        /// <remarks>
        /// Використовується для зменшення різниці в обчислювальній роботі між перевіркою наявного та відсутнього
        /// користувача.
        ///
        /// (Used to reduce the difference in computational work between verification for existing and absent users.)
        /// </remarks>
        /// <param name="password">
        /// Пароль у відкритому вигляді.
        ///
        /// (The plaintext password.)
        /// </param>
        void FakeVerifyPassword(PlainPassword password);

        /// <summary>
        /// Перевіряє відповідність введеного пароля збереженому доменному хешу.
        ///
        /// (Checks whether the supplied password matches the stored domain password hash.)
        /// </summary>
        /// <param name="password">
        /// Пароль у відкритому вигляді.
        ///
        /// (The plaintext password.)
        /// </param>
        /// <param name="hash">
        /// Доменне представлення збереженого хешу.
        ///
        /// (The domain representation of the stored password hash.)
        /// </param>
        /// <returns>
        /// true, якщо пароль відповідає хешу; інакше false.
        ///
        /// (true if the password matches the hash; otherwise false.)
        /// </returns>
        bool VerifyPassword(
            PlainPassword password,
            PasswordHash hash);
    }
}
