using Authorization.Application.Abstractions.Clock;
using Authorization.Application.Abstractions.Security;
using Authorization.Application.Abstractions.Services;
using Authorization.Application.Common.Errors.Users;
using Authorization.Application.Services.OperationResult;
using Authorization.Domain.Common.ValueObjects.PasswordUser;
using Authorization.Domain.Users.Aggregate;

namespace Authorization.Application.Services.Passwords
{
    /// <summary>
    /// Перевіряє пароль і фіксує невдалу спробу доменним методом користувача.
    ///
    /// (Verifies a password and records a failed attempt through the user domain method.)
    /// </summary>
    /// <remarks>
    /// Не читає БД і не зберігає агрегат. Для відсутнього користувача виконує імітацію перевірки пароля.
    ///
    /// (Does not read the database or persist the aggregate. Performs a dummy password verification when the user
    /// is absent.)
    /// </remarks>
    public class UserPasswordAttemptService : IUserPasswordAttemptService
    {
        private readonly IPasswordHasher _passwordHasher;
        private readonly IClock _clock;

        /// <summary>
        /// Приймає провайдер перевірки пароля та джерело часу доменної операції.
        ///
        /// (Accepts the password verification provider and the clock used for the domain operation.)
        /// </summary>
        /// <param name="passwordHasher">
        /// Провайдер перевірки пароля за хешем та імітації перевірки.
        ///
        /// (The provider for password-hash verification and dummy verification.)
        /// </param>
        /// <param name="clock">
        /// Джерело часу прикладних операцій.
        ///
        /// (The clock used by application operations.)
        /// </param>
        public UserPasswordAttemptService(
            IPasswordHasher passwordHasher,
            IClock clock)
        {
            _passwordHasher = passwordHasher;
            _clock = clock;
        }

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
        public UserOperationResult Process(
            User? user,
            string rawPassword)
        {
            var plainPasswordResult = PlainPassword.Parse(rawPassword);

            if (plainPasswordResult.IsFailure)
            {
                return UserOperationResult.Failure(plainPasswordResult.Errors);
            }

            if (user is null)
            {
                _passwordHasher.FakeVerifyPassword(plainPasswordResult.Value);

                return UserOperationResult.Failure(UserApplicationErrors.UserNotFound<UserPasswordAttemptService>());
            }

            var passwordIsValid = _passwordHasher.VerifyPassword(
                plainPasswordResult.Value,
                user.Password.Hash
            );

            if (!passwordIsValid)
            {
                var attemptResult = user.RecordFailedPasswordAttempt(_clock.UtcNow);

                if (attemptResult.IsFailure)
                {
                    return UserOperationResult.Failure(attemptResult.Errors);
                }

                return UserOperationResult.FailureWithChanges(
                    UserApplicationErrors.InvalidPassword<UserPasswordAttemptService>()
                );
            }

            return UserOperationResult.Success();
        }
    }
}
