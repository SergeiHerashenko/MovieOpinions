using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.ValueObjects;
using Authorization.Domain.Results;
using Authorization.Domain.UsersPendingRegistration.Errors;

namespace Authorization.Domain.UsersPendingRegistration.ValueObjects
{
    /// <summary>
    /// Представляє криптографічно випадковий непрозорий токен конкретного потоку
    /// незавершеної реєстрації.
    ///
    /// (Represents a cryptographically random opaque token of a particular pending
    /// registration flow.)
    /// </summary>
    /// <remarks>
    /// Пов'язує операції з поточним потоком і дає змогу відхиляти застарілий токен
    /// після оновлення реєстрації. Правила генерації, формату та рівності успадковано
    /// від FlowToken. Зовнішнє значення перевіряється через Parse, а збережене —
    /// через Restore.
    ///
    /// (Associates operations with the current flow and allows stale tokens to be
    /// rejected after registration is refreshed. Generation, format, and equality
    /// rules are inherited from FlowToken. External values are validated through
    /// Parse, and persisted values through Restore.)
    /// </remarks>
    public sealed class RegistrationFlowToken : FlowToken
    {
        /// <summary>
        /// Зберігає готове значення токена через базовий клас FlowToken.
        ///
        /// (Stores an existing token value through the FlowToken base class.)
        /// </summary>
        /// <remarks>
        /// Значення має бути згенероване або перевірене фабричним методом перед викликом
        /// конструктора.
        ///
        /// (The value must be generated or validated by a factory method before the
        /// constructor is called.)
        /// </remarks>
        /// <param name="value">
        /// Згенероване або перевірене Base64-значення токена.
        ///
        /// (The generated or validated Base64 token value.)
        /// </param>
        private RegistrationFlowToken(string value)
            : base(value) { }

        #region Creation
        /// <summary>
        /// Генерує новий токен потоку реєстрації з криптографічно випадкових байтів.
        ///
        /// (Generates a new registration flow token from cryptographically random bytes.)
        /// </summary>
        /// <returns>
        /// Новий токен із Base64-представленням 64 байтів довжиною 88 символів.
        ///
        /// (A new token containing an 88-character Base64 representation of 64 bytes.)
        /// </returns>
        internal static RegistrationFlowToken Create()
        {
            return new RegistrationFlowToken(GenerateValue());
        }
        #endregion

        #region Restoration
        /// <summary>
        /// Відновлює токен потоку реєстрації зі збереженого значення, перевіряючи його
        /// непорожність, довжину та формат.
        ///
        /// (Restores a registration flow token from a persisted value, validating that it
        /// is non-blank and has the expected length and format.)
        /// </summary>
        /// <param name="registrationFlowToken">
        /// Збережене Base64-значення токена потоку реєстрації.
        ///
        /// (The persisted Base64 registration flow token value.)
        /// </param>
        /// <returns>
        /// Відновлений токен зі значенням, яке точно відповідає переданому рядку.
        ///
        /// (The restored token whose value exactly matches the supplied string.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Значення відсутнє, порожнє, складається лише з пробільних символів, має
        /// неправильну довжину або не є коректним Base64-представленням токена
        /// очікуваного розміру.
        ///
        /// (The value is null, empty, whitespace-only, has an invalid length, or is not a
        /// valid Base64 representation of a token with the expected size.)
        /// </exception>
        public static RegistrationFlowToken Restore(string registrationFlowToken)
        {
            if (string.IsNullOrWhiteSpace(registrationFlowToken))
            {
                throw DomainDataInconsistencyException.Empty<RegistrationFlowToken>(nameof(registrationFlowToken));
            }

            if (!HasExpectedLength(registrationFlowToken))
            {
                throw DomainDataInconsistencyException.ValueOutOfRange<RegistrationFlowToken>(
                    nameof(registrationFlowToken),
                    registrationFlowToken.Length,
                    context: new Dictionary<string, object>
                    {
                        ["ActualLength"] = registrationFlowToken.Length
                    }
                );
            }

            if (!HasValidFormat(registrationFlowToken))
            {
                throw DomainDataInconsistencyException.InvalidFieldFormat<RegistrationFlowToken>(
                    nameof(registrationFlowToken),
                    registrationFlowToken
                );
            }

            return new RegistrationFlowToken(registrationFlowToken);
        }
        #endregion

        #region Parse
        /// <summary>
        /// Перевіряє зовнішнє значення токена потоку реєстрації та повертає очікувані
        /// помилки валідації через Result.
        ///
        /// (Validates an externally supplied registration flow token value and returns
        /// expected validation failures through Result.)
        /// </summary>
        /// <param name="rawRegistrationFlowToken">
        /// Неперевірений рядок токена із зовнішнього запиту або null.
        ///
        /// (The unvalidated token string from an external request, or null.)
        /// </param>
        /// <returns>
        /// Успішний результат із токеном або відмова через порожнє значення, неправильну
        /// довжину, Base64-формат чи розмір декодованого токена.
        ///
        /// (A successful result containing the token, or a failure for a blank value, an
        /// invalid length, Base64 format, or decoded token size.)
        /// </returns>
        public static Result<RegistrationFlowToken> Parse(string? rawRegistrationFlowToken)
        {
            if (string.IsNullOrWhiteSpace(rawRegistrationFlowToken))
            {
                return Result<RegistrationFlowToken>.Failure(
                    RegistrationFlowTokenErrors.Empty<RegistrationFlowToken>()
                );
            }

            if (!HasExpectedLength(rawRegistrationFlowToken))
            {
                return Result<RegistrationFlowToken>.Failure(
                    RegistrationFlowTokenErrors.InvalidLength<RegistrationFlowToken>(
                        rawRegistrationFlowToken.Length,
                        ExpectedEncodedLength
                    )
                );
            }

            if (!HasValidFormat(rawRegistrationFlowToken))
            {
                return Result<RegistrationFlowToken>.Failure(
                    RegistrationFlowTokenErrors.InvalidFormat<RegistrationFlowToken>()
                );
            }

            return Result<RegistrationFlowToken>.Success(
                new RegistrationFlowToken(rawRegistrationFlowToken)
            );
        }
        #endregion
    }
}
