using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Models;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects.PasswordUser.Errors;
using Authorization.Domain.Common.ValueObjects.PasswordUser.Validation.ValidatedPlainPassword;

namespace Authorization.Domain.Common.ValueObjects.PasswordUser
{
    /// <summary>
    /// Представляє пароль у відкритому вигляді для короткочасного
    /// використання під час хешування або перевірки відповідності.
    ///
    /// Create перевіряє поточні вимоги до нового пароля.
    /// Parse перевіряє лише, що введений пароль не є null,
    /// порожнім рядком або рядком лише з пробільних символів.
    ///
    /// Значення не нормалізується, не підтримує відновлення
    /// та не повинно зберігатися або журналюватися.
    ///
    /// (Represents a plaintext password for short-lived use
    /// during hashing or password verification.
    ///
    /// Create validates the current new-password requirements.
    /// Parse checks only that the supplied password is not null,
    /// empty, or whitespace-only.
    ///
    /// The value is not normalized, cannot be restored,
    /// and must not be persisted or logged.)
    /// </summary>
    public sealed class PlainPassword : ValueObject
    {
        /// <summary>
        /// Точне передане значення пароля, збережене без нормалізації.
        ///
        /// (The exact supplied password value, preserved without normalization.)
        /// </summary>
        public string Value { get; }

        /// <summary>
        /// Зберігає пароль у відкритому вигляді без нормалізації
        /// після перевірки, передбаченої відповідною фабрикою.
        ///
        /// (Stores the plaintext password without normalization
        /// after validation by the corresponding factory.)
        /// </summary>
        /// <param name="value">
        /// Значення пароля, перевірене методом Create або Parse.
        ///
        /// (The password value validated by Create or Parse.)
        /// </param>
        private PlainPassword(string value)
        {
            Value = value;
        }

        #region Creation
        /// <summary>
        /// Перевіряє новий пароль за поточними правилами довжини
        /// та складу й створює його доменне представлення.
        ///
        /// Початкове значення пароля зберігається без нормалізації.
        ///
        /// (Validates a new password against the current length
        /// and character requirements and creates its domain representation.
        ///
        /// The original password value is preserved without normalization.)
        /// </summary>
        /// <param name="rawPassword">
        /// Новий пароль у відкритому вигляді.
        ///
        /// (The new plaintext password.)
        /// </param>
        /// <returns>
        /// Успішний результат із PlainPassword або перше
        /// виявлене порушення правил пароля.
        ///
        /// (A successful result containing PlainPassword,
        /// or the first detected password-rule violation.)
        /// </returns>
        /// <exception cref="DomainInvalidOperationException">
        /// Виникає, якщо порушено внутрішню передумову
        /// або порядок виконання правил валідації.
        ///
        /// (Thrown when an internal precondition or the validation-rule
        /// execution order is violated.)
        /// </exception>
        public static Result<PlainPassword> Create(string rawPassword)
        {
            var failure = PlainPasswordValidator.ValidateForError(OperationType.Create, rawPassword);

            if (failure.IsInvalid)
            {
                return Result<PlainPassword>.Failure(failure.Failure);
            }

            return Result<PlainPassword>.Success(new PlainPassword(rawPassword));
        }
        #endregion

        #region Parse
        /// <summary>
        /// Створює представлення введеного пароля для перевірки
        /// відповідності збереженому хешу.
        ///
        /// Перевіряє лише наявність непорожнього значення,
        /// що не складається виключно з пробільних символів.
        /// Поточні вимоги до довжини та складу нового пароля
        /// не застосовуються. Значення зберігається без змін.
        ///
        /// (Creates a representation of an input password
        /// for verification against a stored hash.
        ///
        /// Checks only that the value is present, non-empty,
        /// and not whitespace-only. Current new-password length
        /// and character requirements are not applied.
        /// The value is preserved without modification.)
        /// </summary>
        /// <param name="rawPassword">
        /// Пароль у відкритому вигляді.
        ///
        /// (The plaintext password.)
        /// </param>
        /// <returns>
        /// Успішний результат із PlainPassword або помилка,
        /// якщо пароль відсутній, порожній чи складається лише з пробільних символів.
        ///
        /// (A successful result containing PlainPassword, or an error
        /// if the password is null, empty, or consists only of whitespace.)
        /// </returns>
        public static Result<PlainPassword> Parse(string? rawPassword)
        {
            if (string.IsNullOrWhiteSpace(rawPassword))
            {
                return Result<PlainPassword>.Failure(PlainPasswordErrors.EmptyPlainPassword<PlainPassword>());
            }

            return Result<PlainPassword>.Success(new PlainPassword(rawPassword));
        }
        #endregion

        #region Equality
        /// <inheritdoc/>
        public override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
        #endregion
    }
}
