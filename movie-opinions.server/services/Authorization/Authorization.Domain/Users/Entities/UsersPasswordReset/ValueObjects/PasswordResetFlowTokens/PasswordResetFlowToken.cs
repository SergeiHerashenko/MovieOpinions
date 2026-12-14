using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.PasswordResetFlowTokens.Errors;

namespace Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.PasswordResetFlowTokens
{
    /// <summary>
    /// Непрозорий токен потоку скидання пароля. Використовує спільні правила
    /// FlowToken для генерації, формату та рівності.
    ///
    /// (Opaque password reset flow token. Uses the shared FlowToken rules for
    /// generation, format, and equality.)
    /// </summary>
    public sealed class PasswordResetFlowToken : FlowToken
    {
        /// <summary>
        /// Зберігає значення токена, коректність якого забезпечена фабрикою конкретного
        /// типу.
        ///
        /// (Stores the token value whose validity is ensured by the concrete type
        /// factory.)
        /// </summary>
        /// <param name="value">
        /// Перевірене або згенероване закодоване значення токена.
        ///
        /// (Validated or generated encoded token value.)
        /// </param>
        private PasswordResetFlowToken(string value)
            : base(value) { }

        #region Creation
        /// <summary>
        /// Створює новий криптографічно випадковий токен потоку скидання пароля.
        ///
        /// (Creates a new cryptographically random password reset flow token.)
        /// </summary>
        /// <returns>
        /// Новий токен у Base64-представленні.
        ///
        /// (New token represented as Base64.)
        /// </returns>
        internal static PasswordResetFlowToken Create()
        {
            return new PasswordResetFlowToken(GenerateValue());
        }
        #endregion

        #region Restoration
        /// <summary>
        /// Відновлює збережений токен скидання пароля, перевіряючи наявність, очікувану
        /// довжину та Base64-формат без нормалізації.
        ///
        /// (Restores a persisted password reset token by validating presence, expected
        /// length, and Base64 format without normalization.)
        /// </summary>
        /// <param name="passwordResetFlowToken">
        /// Токен процесу скидання пароля.
        ///
        /// (The password reset flow token.)
        /// </param>
        /// <returns>
        /// Відновлений токен зі збереженим секретним значенням.
        ///
        /// (The restored token containing the persisted secret value.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Збережений токен відсутній або має неправильну довжину чи формат.
        ///
        /// (The persisted token is missing or has an invalid length or format.)
        /// </exception>
        public static PasswordResetFlowToken Restore(string passwordResetFlowToken)
        {
            if (string.IsNullOrWhiteSpace(passwordResetFlowToken))
            {
                throw DomainDataInconsistencyException.Empty<PasswordResetFlowToken>(nameof(passwordResetFlowToken));
            }

            if (!HasExpectedLength(passwordResetFlowToken))
            {
                throw DomainDataInconsistencyException.ValueOutOfRange<PasswordResetFlowToken>(
                    nameof(passwordResetFlowToken),
                    passwordResetFlowToken.Length,
                    context: new Dictionary<string, object>
                    {
                        ["ActualLength"] = passwordResetFlowToken.Length
                    }
                );
            }

            if (!HasValidFormat(passwordResetFlowToken))
            {
                throw DomainDataInconsistencyException.InvalidFieldFormat<PasswordResetFlowToken>(
                    nameof(passwordResetFlowToken),
                    passwordResetFlowToken
                );
            }

            return new PasswordResetFlowToken(passwordResetFlowToken);
        }
        #endregion

        #region Parse
        /// <summary>
        /// Перевіряє недовірене вхідне значення та створює токен потоку скидання пароля.
        ///
        /// (Validates an untrusted input value and creates a password reset flow token.)
        /// </summary>
        /// <remarks>
        /// Формат має бути коректним Base64 із розміром декодованих даних, очікуваним
        /// FlowToken. Перевірка не шукає токен у сховищі й не визначає строк дії потоку.
        ///
        /// (The format must be valid Base64 with the decoded size expected by FlowToken.
        /// This validation does not look up the token in storage or determine whether the
        /// flow has expired.)
        /// </remarks>
        /// <param name="rawPasswordResetFlowToken">
        /// Вхідне закодоване значення токена. Null, порожнє значення та пробіли
        /// відхиляються.
        ///
        /// (Incoming encoded token value. Null, empty, and whitespace-only values are
        /// rejected.)
        /// </param>
        /// <returns>
        /// Успішний результат із токеном або помилки порожнього значення, довжини чи
        /// формату.
        ///
        /// (A successful result containing the token, or empty-value, length, or format
        /// errors.)
        /// </returns>
        public static Result<PasswordResetFlowToken> Parse(string? rawPasswordResetFlowToken)
        {
            if (string.IsNullOrWhiteSpace(rawPasswordResetFlowToken))
            {
                return Result<PasswordResetFlowToken>.Failure(
                    PasswordResetFlowTokenErrors.Empty<PasswordResetFlowToken>()
                );
            }

            if (!HasExpectedLength(rawPasswordResetFlowToken))
            {
                return Result<PasswordResetFlowToken>.Failure(
                    PasswordResetFlowTokenErrors.InvalidLength<PasswordResetFlowToken>(
                        rawPasswordResetFlowToken.Length,
                        ExpectedEncodedLength
                    )
                );
            }

            if (!HasValidFormat(rawPasswordResetFlowToken))
            {
                return Result<PasswordResetFlowToken>.Failure(
                    PasswordResetFlowTokenErrors.InvalidFormat<PasswordResetFlowToken>()
                );
            }

            return Result<PasswordResetFlowToken>.Success(
                new PasswordResetFlowToken(rawPasswordResetFlowToken)
            );
        }
        #endregion
    }
}
