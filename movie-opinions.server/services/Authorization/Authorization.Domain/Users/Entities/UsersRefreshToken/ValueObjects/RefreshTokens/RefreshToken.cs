using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Models;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.RefreshTokens.Errors;
using System.Security.Cryptography;

namespace Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.RefreshTokens
{
    /// <summary>
    /// Криптографічно випадковий непрозорий refresh token.
    /// Його сире значення є конфіденційним і не повинно
    /// потрапляти в логи чи діагностичні повідомлення.
    ///
    /// (Cryptographically random opaque refresh token.
    /// Its raw value is confidential and must not be written
    /// to logs or diagnostic messages.)
    /// </summary>
    public sealed class RefreshToken : ValueObject
    {
        /// <summary>
        /// Кількість криптографічно випадкових байтів у значенні refresh-токена: 64.
        ///
        /// (The number of cryptographically random bytes in a refresh token: 64.)
        /// </summary>
        private const int REFRESH_TOKEN_SIZE_IN_BYTES = 64;

        /// <summary>
        /// Очікувана довжина Base64-представлення токена, включно із заповненням.
        ///
        /// (The expected length of the Base64-encoded token, including padding.)
        /// </summary>
        private const int ENCODED_TOKEN_LENGTH = ((REFRESH_TOKEN_SIZE_IN_BYTES + 2) / 3) * 4;

        /// <summary>
        /// Сире закодоване значення refresh token.
        ///
        /// (Raw encoded refresh-token value.)
        /// </summary>
        public string Value { get; }

        /// <summary>
        /// Зберігає підготовлені значення без повторної валідації; перевірки виконує
        /// відповідна фабрика.
        ///
        /// (Stores prepared values without revalidating them; the corresponding factory
        /// performs validation.)
        /// </summary>
        /// <param name="value">
        /// Значення, яке перевіряється або зберігається відповідною операцією.
        ///
        /// (The value validated or stored by the corresponding operation.)
        /// </param>
        private RefreshToken(string value)
        {
            Value = value;
        }

        #region Creation
        /// <summary>
        /// Генерує новий криптографічно випадковий refresh token.
        ///
        /// (Generates a new cryptographically random refresh token.)
        /// </summary>
        /// <returns>
        /// Новий refresh token зі значенням, закодованим у Base64.
        ///
        /// (A new refresh token with its value encoded in Base64.)
        /// </returns>
        internal static RefreshToken Create()
        {
            var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(REFRESH_TOKEN_SIZE_IN_BYTES));

            return new RefreshToken(token);
        }
        #endregion

        #region Restoration
        /// <summary>
        /// Відновлює refresh token зі збереженого значення
        /// та перевіряє його структурну коректність.
        ///
        /// (Restores a refresh token from its persisted value
        /// and validates its structural correctness.)
        /// </summary>
        /// <param name="value">
        /// Збережене Base64-представлення секретного значення refresh-токена.
        ///
        /// (The persisted Base64 representation of the refresh token's secret value.)
        /// </param>
        /// <returns>
        /// Відновлений refresh token зі значенням, закодованим у Base64.
        ///
        /// (A restored refresh token with its value encoded in Base64.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Виникає, якщо значення порожнє, має неправильну довжину
        /// або не є валідним Base64-токеном очікуваного розміру.
        ///
        /// (Thrown when the value is missing, has an invalid length,
        /// or is not valid Base64 representing a token of the expected size.)
        /// </exception>
        public static RefreshToken Restore(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw DomainDataInconsistencyException.Empty<RefreshToken>(nameof(value));
            }

            if (value.Length != ENCODED_TOKEN_LENGTH)
            {
                throw DomainDataInconsistencyException.ValueOutOfRange<RefreshToken>(
                    nameof(value),
                    value.Length,
                    OperationType.Restore,
                    context: new Dictionary<string, object>
                    {
                        ["ActualLength"] = value.Length,
                        ["ExpectedLength"] = ENCODED_TOKEN_LENGTH
                    }
                );
            }

            Span<byte> tokenBytes = stackalloc byte[REFRESH_TOKEN_SIZE_IN_BYTES];

            if (!Convert.TryFromBase64String(value, tokenBytes, out var bytesWritten)
                || bytesWritten != REFRESH_TOKEN_SIZE_IN_BYTES)
            {
                throw DomainDataInconsistencyException.InvalidFieldFormat<RefreshToken>(
                    nameof(value),
                    value
                );
            }

            return new RefreshToken(value);
        }
        #endregion

        #region Parse
        /// <summary>
        /// Перевіряє структуру вхідного refresh-токена
        /// та створює його доменне представлення.
        ///
        /// (Validates the structure of an incoming refresh token
        /// and creates its domain representation.)
        /// </summary>
        /// <param name="value">
        /// Вхідне Base64-представлення токена. Може бути null.
        ///
        /// (The incoming Base64 token representation. May be null.)
        /// </param>
        /// <returns>
        /// Успішний результат із RefreshToken або помилку порожнього
        /// значення, довжини, формату чи розміру декодованих даних.
        ///
        /// (Success containing a RefreshToken, or a failure caused by
        /// an empty value, invalid length, format, or decoded size.)
        /// </returns>
        /// <remarks>
        /// Успішний результат підтверджує структурну коректність значення.
        /// Існування, власник і стан токена перевіряються окремо.
        ///
        /// (Success confirms the structural validity of the value.
        /// Token existence, ownership, and state are checked separately.)
        /// </remarks>
        public static Result<RefreshToken> Parse(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return Result<RefreshToken>.Failure(RefreshTokenErrors.Empty<RefreshToken>());
            }

            if (value.Length != ENCODED_TOKEN_LENGTH)
            {
                return Result<RefreshToken>.Failure(RefreshTokenErrors.InvalidParseLength<RefreshToken>());
            }

            Span<byte> tokenBytes = stackalloc byte[REFRESH_TOKEN_SIZE_IN_BYTES];

            if (!Convert.TryFromBase64String(
                    value,
                    tokenBytes,
                    out var bytesWritten)
                || bytesWritten != REFRESH_TOKEN_SIZE_IN_BYTES)
            {
                return Result<RefreshToken>.Failure(RefreshTokenErrors.InvalidParseFormat<RefreshToken>());
            }

            return Result<RefreshToken>.Success(new RefreshToken(value));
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
