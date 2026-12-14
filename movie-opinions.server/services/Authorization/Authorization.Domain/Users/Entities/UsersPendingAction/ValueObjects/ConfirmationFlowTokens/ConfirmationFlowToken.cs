using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects;
using Authorization.Domain.Users.Entities.UsersPendingAction.ValueObjects.ConfirmationFlowTokens.Errors;

namespace Authorization.Domain.Users.Entities.UsersPendingAction.ValueObjects.ConfirmationFlowTokens
{
    /// <summary>
    /// Криптографічно випадковий непрозорий токен,
    /// який ідентифікує потік підтвердження відкладеної дії користувача.
    ///
    /// (Cryptographically random opaque token that identifies
    /// a pending user-action confirmation flow.)
    /// </summary>
    public sealed class ConfirmationFlowToken : FlowToken
    {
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
        private ConfirmationFlowToken(string value)
            : base(value) { }

        #region Creation
        /// <summary>
        /// Генерує новий криптографічно випадковий токен
        /// потоку підтвердження відкладеної дії.
        ///
        /// (Generates a new cryptographically random token
        /// for a pending-action confirmation flow.)
        /// </summary>
        /// <returns>
        /// Новий токен потоку підтвердження відкладеної дії.
        ///
        /// (A new token for the pending-action confirmation flow.)
        /// </returns>
        internal static ConfirmationFlowToken Create()
        {
            return new ConfirmationFlowToken(GenerateValue());
        }
        #endregion

        #region Restoration
        /// <summary>
        /// Відновлює збережений токен підтвердження дії, перевіряючи наявність, очікувану
        /// довжину та Base64-формат без нормалізації.
        ///
        /// (Restores a persisted action confirmation token by validating presence,
        /// expected length, and Base64 format without normalization.)
        /// </summary>
        /// <param name="confirmationFlowToken">
        /// Токен процесу підтвердження дії.
        ///
        /// (The action confirmation flow token.)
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
        public static ConfirmationFlowToken Restore(string confirmationFlowToken)
        {
            if (string.IsNullOrWhiteSpace(confirmationFlowToken))
                throw DomainDataInconsistencyException.Empty<ConfirmationFlowToken>(nameof(confirmationFlowToken));

            if (!HasExpectedLength(confirmationFlowToken))
            {
                throw DomainDataInconsistencyException.ValueOutOfRange<ConfirmationFlowToken>(
                    nameof(confirmationFlowToken),
                    confirmationFlowToken.Length,
                    context: new Dictionary<string, object>
                    {
                        ["ActualLength"] = confirmationFlowToken.Length
                    }
                );
            }

            if (!HasValidFormat(confirmationFlowToken))
            {
                throw DomainDataInconsistencyException.InvalidFieldFormat<ConfirmationFlowToken>(
                    nameof(confirmationFlowToken),
                    confirmationFlowToken
                );
            }

            return new ConfirmationFlowToken(confirmationFlowToken);
        }
        #endregion

        #region Parse
        /// <summary>
        /// Перевіряє та перетворює отримане значення
        /// на ConfirmationFlowToken.
        ///
        /// (Validates and parses the provided value
        /// into a ConfirmationFlowToken.)
        /// </summary>
        /// <param name="rawConfirmationFlowToken">
        /// Необроблене закодоване значення токена. Може бути null,
        /// що розглядається як очікувана помилка валідації.
        ///
        /// (The raw encoded token value. A null value
        /// is treated as an expected validation error.)
        /// </param>
        /// <returns>
        /// Успішний результат із токеном або невдалий результат
        /// із помилкою порожнього значення, довжини чи формату.
        ///
        /// (A successful result containing the token, or a failed result
        /// containing an empty-value, length, or format validation error.)
        /// </returns>
        public static Result<ConfirmationFlowToken> Parse(string? rawConfirmationFlowToken)
        {
            if (string.IsNullOrWhiteSpace(rawConfirmationFlowToken))
            {
                return Result<ConfirmationFlowToken>.Failure(
                    ConfirmationFlowTokenErrors.Empty<ConfirmationFlowToken>()
                );
            }

            if (!HasExpectedLength(rawConfirmationFlowToken))
            {
                return Result<ConfirmationFlowToken>.Failure(
                    ConfirmationFlowTokenErrors.InvalidLength<ConfirmationFlowToken>(
                        rawConfirmationFlowToken.Length,
                        ExpectedEncodedLength
                    )
                );
            }

            if (!HasValidFormat(rawConfirmationFlowToken))
            {
                return Result<ConfirmationFlowToken>.Failure(
                    ConfirmationFlowTokenErrors.InvalidFormat<ConfirmationFlowToken>()
                );
            }

            return Result<ConfirmationFlowToken>.Success(
                new ConfirmationFlowToken(rawConfirmationFlowToken)
            );
        }
        #endregion
    }
}
