using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Validation;

namespace Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.IpAddresses.Validation
{
    /// <summary>
    /// Координує повний набір правил валідації IPv4-адреси
    /// та формує відповідне представлення порушення.
    ///
    /// (Coordinates the complete IPv4-address validation rule set
    /// and produces the appropriate failure representation.)
    /// </summary>
    internal static partial class IpAddressValidator
    {
        #region Rules
        /// <summary>
        /// Містить упорядкований набір правил перевірки
        /// наявності значення та канонічного формату IPv4-адреси.
        ///
        /// (Contains the ordered rule set for validating
        /// value presence and the canonical IPv4-address format.)
        /// </summary>
        private static readonly ValidationOrchestrator<IpAddressValidationData, ValidationFailure> _validation = new(
            [
                new RequiredRule(),
                new ValidFormatRule()
            ]
        );
        #endregion

        #region Validation
        /// <summary>
        /// Перевіряє дані та повертає ValidationResult з очікуваною помилкою першого
        /// порушеного правила або без порушення.
        ///
        /// (Validates the data and returns a ValidationResult with the expected error of
        /// the first violated rule, or with no failure.)
        /// </summary>
        /// <param name="operationType">
        /// Операція, під час якої виконується валідація.
        ///
        /// (The operation during which validation is performed.)
        /// </param>
        /// <param name="value">
        /// Представлення IPv4-адреси для перевірки.
        ///
        /// (The IPv4-address representation to validate.)
        /// </param>
        /// <returns>
        /// Успішний ValidationResult без порушення або невдалий ValidationResult із
        /// першою доменною помилкою.
        ///
        /// (A valid ValidationResult with no failure, or an invalid ValidationResult
        /// containing the first domain error.)
        /// </returns>
        /// <exception cref="DomainInvalidOperationException">
        /// Виникає, якщо порушено внутрішню передумову
        /// або порядок виконання правил.
        ///
        /// (Thrown when an internal rule precondition
        /// or the required rule execution order is violated.)
        /// </exception>
        internal static ValidationResult<Error> ValidateForError(
            OperationType operationType,
            string value)
        {
            var data = BuildData(operationType, value);

            return DomainValidationExecutor.ValidateForError(_validation, data);
        }

        /// <summary>
        /// Перевіряє дані та повертає результат валідації; за порушення створює об’єкт
        /// винятку, але самостійно його не кидає. Прямі винятки правил не перехоплюються.
        ///
        /// (Validates the data and returns a validation result; on failure, constructs an
        /// exception object without throwing it. Exceptions thrown directly by rules are
        /// not caught.)
        /// </summary>
        /// <param name="operationType">
        /// Операція, під час якої виконується валідація.
        ///
        /// (The operation during which validation is performed.)
        /// </param>
        /// <param name="value">
        /// Представлення IPv4-адреси для перевірки.
        ///
        /// (The IPv4-address representation to validate.)
        /// </param>
        /// <returns>
        /// Успішний ValidationResult без порушення або невдалий ValidationResult зі
        /// створеним об’єктом винятку; результат не є null.
        ///
        /// (A valid ValidationResult with no failure, or an invalid ValidationResult
        /// containing the constructed exception object; the result is never null.)
        /// </returns>
        /// <exception cref="DomainInvalidOperationException">
        /// Виникає, якщо порушено внутрішню передумову
        /// або порядок виконання правил.
        ///
        /// (Thrown when an internal rule precondition
        /// or the required rule execution order is violated.)
        /// </exception>
        internal static ValidationResult<Exception> ValidateForException(
            OperationType operationType,
            string value)
        {
            var data = BuildData(operationType, value);

            return DomainValidationExecutor.ValidateForException(_validation, data);
        }
        #endregion

        #region Helpers
        /// <summary>
        /// Об’єднує вхідні значення IP-адреси та тип операції
        /// у дані для виконання правил валідації.
        ///
        /// (Combines the incoming IP address values and operation type
        /// into the data used by validation rules.)
        /// </summary>
        /// <param name="operationType">
        /// Тип доменної операції для діагностики.
        ///
        /// (The domain operation type used in diagnostics.)
        /// </param>
        /// <param name="value">
        /// Значення, яке перевіряється або зберігається відповідною операцією.
        ///
        /// (The value validated or stored by the corresponding operation.)
        /// </param>
        /// <returns>
        /// Об’єкт даних валідації зі значеннями та контекстом операції.
        ///
        /// (The validation data object containing values and the operation context.)
        /// </returns>
        private static IpAddressValidationData BuildData(OperationType operationType, string value)
        {
            return new IpAddressValidationData()
            {
                OperationType = operationType,
                Value = value
            };
        }
        #endregion
    }
}
