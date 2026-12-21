using Authorization.Application.Abstractions.Security;
using Authorization.Application.Abstractions.Services.PasswordServices;
using Authorization.Application.Common.Errors;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects.PasswordUser;
using Authorization.Domain.Users.Aggregate;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Services.PasswordServices
{
    /// <summary>
    /// Забезпечує підготовку нового пароля та обробку парольних спроб
    /// з використанням доменних об'єктів і зовнішнього хешера.
    ///
    /// (Provides new password preparation and password attempt processing
    /// using domain objects and an external hasher.)
    /// </summary>
    internal class PasswordService : IPasswordCreationService, IUserPasswordAttemptService
    {
        private readonly IPasswordHasher _passwordHasher;
        private readonly ILogger<PasswordService> _logger;

        /// <summary>
        /// Приймає провайдер хешування паролів та журнал діагностики.
        ///
        /// (Accepts the password hashing provider and diagnostics logger.)
        /// </summary>
        /// <param name="passwordHasher">
        /// Провайдер хешування та перевірки паролів.
        ///
        /// (The password hashing and verification provider.)
        /// </param>
        /// <param name="logger">
        /// Журнал діагностичної інформації операції.
        ///
        /// (The operation diagnostics logger.)
        /// </param>
        public PasswordService(IPasswordHasher passwordHasher, ILogger<PasswordService> logger)
        {
            _passwordHasher = passwordHasher;
            _logger = logger;
        }

        /// <summary>
        /// Створює PlainPassword, хешує його за успішної валідації та створює доменний Password.
        ///
        /// (Creates a PlainPassword, hashes it after successful validation, and creates the domain Password.)
        /// </summary>
        /// <param name="rawPassword">
        /// Новий пароль у відкритому вигляді.
        ///
        /// (The new plaintext password.)
        /// </param>
        /// <returns>
        /// Доменний Password або очікувані помилки валідації нового пароля.
        ///
        /// (The domain Password or expected new-password validation errors.)
        /// </returns>
        /// <remarks>
        /// Сирий пароль не передається до журналу.
        /// Винятки хешера або порушення його контракту не перетворюються на
        /// помилки валідації.
        ///
        /// (The raw password is not written to the log.
        /// Hasher exceptions or contract violations are not converted into
        /// validation errors.)
        /// </remarks>
        public Result<Password> Create(string rawPassword)
        {
            var plainPasswordResult = PlainPassword.Create(rawPassword);

            if (plainPasswordResult.IsFailure)
            {
                _logger.LogInformation(
                    "Registration request rejected during password validation. ErrorCodes: {ErrorCodes}.",
                    string.Join(", ", plainPasswordResult.Errors.Select(error => error.Code).Distinct())
                );

                return Result<Password>.Failure(plainPasswordResult.Errors);
            }

            var passwordHash = _passwordHasher.HashPassword(plainPasswordResult.Value);

            var password = Password.Create(passwordHash);

            return Result<Password>.Success(password);
        }

        /// <summary>
        /// Розбирає пароль спроби та перевіряє його відповідність хешу.
        ///
        /// (Parses the attempted password and verifies it against the hash.)
        /// </summary>
        /// <param name="user">
        /// Завантажений користувач або null за відсутності запису.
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
        /// Успіх перевірки або діагностичні помилки.
        ///
        /// (Verification success or diagnostic errors.)
        /// </returns>
        /// <remarks>
        /// Для відсутнього користувача виконує імітацію перевірки. За
        /// неправильного пароля делегує фіксацію спроби домену. Зміни агрегату
        /// зберігає викликач.
        ///
        /// (Performs dummy verification for a missing user. An incorrect
        /// password attempt is recorded through the domain. The caller persists
        /// aggregate changes.)
        /// </remarks>
        public Result Process(User? user, string rawPassword, DateTimeOffset now)
        {
            // Для входу не застосовуємо правила створення нового пароля.
            // (Sign-in does not apply new-password creation rules.)
            var plainPasswordResult = PlainPassword.Parse(rawPassword);

            if (plainPasswordResult.IsFailure)
            {
                return Result.Failure(plainPasswordResult.Errors);
            }

            if (user is null)
            {
                _passwordHasher.FakeVerifyPassword(plainPasswordResult.Value);

                return Result.Failure(ApplicationUserErrors.UserNotFound<PasswordService>());
            }

            var passwordIsValid = _passwordHasher.VerifyPassword(plainPasswordResult.Value, user.Password.Hash);

            if (!passwordIsValid)
            {
                var attemptResult = user.RecordFailedPasswordAttempt(now);

                if (attemptResult.IsFailure)
                {
                    return Result.Failure(attemptResult.Errors);
                }

                return Result.Failure(ApplicationUserErrors.InvalidPassword<PasswordService>());
            }

            return Result.Success();
        }
    }
}
