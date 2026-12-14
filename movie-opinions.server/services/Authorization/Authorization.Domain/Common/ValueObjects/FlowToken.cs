using Authorization.Domain.Common.Models;
using System.Security.Cryptography;

namespace Authorization.Domain.Common.ValueObjects
{
    /// <summary>
    /// Базовий клас криптографічно випадкових непрозорих
    /// токенів доменних потоків.
    /// Централізує правила генерації, довжини, формату та рівності токенів.
    ///
    /// (Base class for cryptographically random opaque domain flow tokens.
    /// Centralizes token generation, length, format, and equality rules.)
    /// </summary>
    public abstract class FlowToken : ValueObject
    {
        /// <summary>
        /// Кількість криптографічно випадкових байтів у значенні flow-токена: 64.
        ///
        /// (The number of cryptographically random bytes in a flow token: 64.)
        /// </summary>
        private const int TOKEN_SIZE_IN_BYTES = 64;

        /// <summary>
        /// Очікувана довжина Base64-представлення токена, включно із заповненням.
        ///
        /// (The expected length of the Base64-encoded token, including padding.)
        /// </summary>
        private const int ENCODED_TOKEN_LENGTH = (TOKEN_SIZE_IN_BYTES + 2) / 3 * 4;

        #region Properties
        /// <summary>
        /// Закодоване значення токена.
        ///
        /// (Encoded token value.)
        /// </summary>
        public string Value { get; }

        /// <summary>
        /// Очікувана довжина Base64-представлення токена.
        ///
        /// (Expected length of the Base64-encoded token.)
        /// </summary>
        protected static int ExpectedEncodedLength => ENCODED_TOKEN_LENGTH;
        #endregion

        #region Creation
        /// <summary>
        /// Зберігає передане значення токена без додаткової перевірки.
        /// Коректність значення забезпечує фабрика конкретного типу токена.
        ///
        /// (Stores the supplied token value without additional validation.
        /// The concrete token type factory ensures the value is valid.)
        /// </summary>
        /// <param name="value">
        /// Значення, яке перевіряється або зберігається відповідною операцією.
        ///
        /// (The value validated or stored by the corresponding operation.)
        /// </param>
        protected FlowToken(string value)
        {
            Value = value;
        }

        /// <summary>
        /// Генерує нове криптографічно випадкове значення токена.
        ///
        /// (Generates a new cryptographically random token value.)
        /// </summary>
        /// <returns>
        /// Новий секретний токен: 64 випадкові байти у Base64-представленні.
        ///
        /// (A new secret token: 64 random bytes encoded in Base64.)
        /// </returns>
        protected static string GenerateValue()
        {
            return Convert.ToBase64String(
                RandomNumberGenerator.GetBytes(TOKEN_SIZE_IN_BYTES)
            );
        }
        #endregion

        #region Validation
        /// <summary>
        /// Перевіряє довжину закодованого значення токена.
        ///
        /// (Validates the length of the encoded token value.)
        /// </summary>
        /// <param name="value">
        /// Значення, яке перевіряється або зберігається відповідною операцією.
        ///
        /// (The value validated or stored by the corresponding operation.)
        /// </param>
        /// <returns>
        /// true для очікуваної довжини закодованого токена; інакше false.
        ///
        /// (true for the expected encoded token length; otherwise false.)
        /// </returns>
        protected static bool HasExpectedLength(string value)
        {
            return value.Length == ENCODED_TOKEN_LENGTH;
        }

        /// <summary>
        /// Перевіряє, що значення є коректним Base64-представленням
        /// токена очікуваного розміру.
        ///
        /// (Validates that the value is a valid Base64 representation
        /// of a token with the expected size.)
        /// </summary>
        /// <param name="value">
        /// Значення, яке перевіряється або зберігається відповідною операцією.
        ///
        /// (The value validated or stored by the corresponding operation.)
        /// </param>
        /// <returns>
        /// true для Base64-токена очікуваного декодованого розміру; інакше false.
        ///
        /// (true for a Base64 token of the expected decoded size; otherwise false.)
        /// </returns>
        protected static bool HasValidFormat(string value)
        {
            Span<byte> tokenBytes = stackalloc byte[TOKEN_SIZE_IN_BYTES];

            return Convert.TryFromBase64String(value, tokenBytes, out var bytesWritten)
                && bytesWritten == TOKEN_SIZE_IN_BYTES;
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
