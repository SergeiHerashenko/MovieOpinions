using Authorization.Domain.Common.ValueObjects.PasswordUser;

namespace Authorization.Application.Abstractions.Security
{
    /// <summary>
    /// Визначає контракт хешування паролів і перевірки їх відповідності переданим хешам.
    ///
    /// (Defines password hashing and verification against supplied hashes.)
    /// </summary>
    public interface IPasswordHasher
    {
        /// <summary>
        /// Хешує попередньо підготовлений пароль.
        ///
        /// (Hashes a previously prepared password.)
        /// </summary>
        /// <param name="password">
        /// Доменне представлення пароля у відкритому вигляді.
        ///
        /// (The domain representation of a plaintext password.)
        /// </param>
        /// <returns>
        /// Доменне представлення хешу.
        ///
        /// (The domain password hash.)
        /// </returns>
        PasswordHash HashPassword(PlainPassword password);

        /// <summary>
        /// Виконує імітацію перевірки пароля для відсутнього користувача.
        ///
        /// (Performs dummy password verification for an absent user.)
        /// </summary>
        /// <param name="password">
        /// Доменне представлення пароля у відкритому вигляді.
        ///
        /// (The domain representation of a plaintext password.)
        /// </param>
        /// <remarks>
        /// Призначено для зменшення відмінності в обчислювальній роботі під час перевірки наявного та відсутнього
        /// користувача.
        ///
        /// (Intended to reduce the difference in computational work between verification for existing and absent
        /// users.)
        /// </remarks>
        void FakeVerifyPassword(PlainPassword password);

        /// <summary>
        /// Перевіряє відповідність пароля переданому хешу.
        ///
        /// (Checks whether the supplied password matches the provided hash.)
        /// </summary>
        /// <param name="password">
        /// Доменне представлення пароля у відкритому вигляді.
        ///
        /// (The domain representation of a plaintext password.)
        /// </param>
        /// <param name="hash">
        /// Доменний хеш пароля, з яким перевіряється відповідність: збережений або щойно створений.
        ///
        /// (The domain password hash to verify against, either stored or newly created.)
        /// </param>
        /// <returns>
        /// true, якщо пароль відповідає хешу; інакше false.
        ///
        /// (true if the password matches the hash; otherwise false.)
        /// </returns>
        bool VerifyPassword(PlainPassword password, PasswordHash hash);
    }
}
