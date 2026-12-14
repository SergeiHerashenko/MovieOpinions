using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Validation;

namespace Authorization.Domain.Common.ValueObjects.EmailUser.Validation.Emails
{
    /// <summary>
    /// Координує правила загальної структури email-адреси
    /// та формує потрібне представлення першого виявленого порушення.
    ///
    /// Правила окремих локальної та доменної частин виконуються
    /// відповідними value objects після успішної загальної перевірки.
    ///
    /// (Coordinates the overall email-address validation rules
    /// and produces the required representation of the first failure.
    ///
    /// Rules specific to the local and domain parts are evaluated
    /// by the corresponding value objects after successful
    /// overall validation.)
    /// </summary>
    internal static partial class EmailValidator
    {
        #region Rules
        /// <summary>
        /// Містить упорядкований набір правил загальної
        /// структури email-адреси.
        ///
        /// (Contains the ordered rule set for validating
        /// the overall email-address structure.)
        /// </summary>
        private static readonly ValidationOrchestrator<EmailValidationData, ValidationFailure> _validation = new(
            [
                new RequiredRule(),
                new WhitespaceEmailRule(),
                new SingleAtSignEmailRule(),
                new TooLongEmailRule()
            ]
        );
        #endregion

        #region Validation
        /// <summary>
        /// Перевіряє загальну структуру email-адреси та формує
        /// результат із доменною помилкою, якщо виявлено порушення.
        ///
        /// (Validates the overall email-address structure and produces
        /// a result containing a domain error if a violation is detected.)
        /// </summary>
        /// <param name="operationType">
        /// Операція, під час якої виконується валідація.
        ///
        /// (The operation during which validation is performed.)
        /// </param>
        /// <param name="value">
        /// Значення email-адреси після видалення зовнішніх пробілів.
        /// Нормалізацію регістру виконують value objects складових.
        ///
        /// (The email-address value with surrounding whitespace removed.
        /// Letter-case normalization is performed by the component value objects.)
        /// </param>
        /// <returns>
        /// Успішний результат, якщо правила загальної структури виконані,
        /// або невдалий результат із доменною помилкою першого порушення.
        ///
        /// (A successful result when the overall structural rules succeed,
        /// or a failed result containing the domain error for the first violation.)
        /// </returns>
        /// <exception cref="DomainInvalidOperationException">
        /// Виникає, якщо порушено внутрішню передумову
        /// або порядок виконання правил.
        ///
        /// (Thrown when an internal precondition or the
        /// validation-rule execution order is violated.)
        /// </exception>
        internal static ValidationResult<Error> ValidateForError(OperationType operationType, string value)
        {
            var data = BuildData(operationType, value);

            return DomainValidationExecutor.ValidateForError(_validation, data);
        }

        /// <summary>
        /// Перевіряє збережену email-адресу та для звичайного порушення
        /// створює відповідний об’єкт доменного винятку, не кидаючи його.
        ///
        /// Винятки, спричинені порушенням внутрішніх передумов правил,
        /// передаються безпосередньо виклику.
        ///
        /// (Validates a persisted email address and creates
        /// the corresponding domain exception object for a regular
        /// validation failure without throwing it.
        ///
        /// Exceptions caused by violated internal rule preconditions
        /// propagate directly to the caller.)
        /// </summary>
        /// <param name="operationType">
        /// Операція, під час якої виконується валідація.
        ///
        /// (The operation during which validation is performed.)
        /// </param>
        /// <param name="value">
        /// Збережене значення email-адреси.
        ///
        /// (The persisted email-address value.)
        /// </param>
        /// <returns>
        /// Успішний результат, якщо правила загальної структури виконані,
        /// або невдалий результат зі створеним об’єктом винятку
        /// для першого виявленого порушення.
        ///
        /// (A successful result when the overall structural rules succeed,
        /// or a failed result containing the exception object
        /// created for the first detected violation.)
        /// </returns>
        /// <exception cref="DomainInvalidOperationException">
        /// Виникає, якщо порушено внутрішню передумову
        /// або порядок виконання правил.
        ///
        /// (Thrown when an internal precondition or the
        /// validation-rule execution order is violated.)
        /// </exception>
        internal static ValidationResult<Exception> ValidateForException(OperationType operationType, string value)
        {
            var data = BuildData(operationType, value);

            return DomainValidationExecutor.ValidateForException(_validation, data);
        }
        #endregion

        #region Helpers
        /// <summary>
        /// Об’єднує повне значення email-адреси та тип доменної операції
        /// у дані для виконання правил валідації.
        ///
        /// (Combines the complete email-address value and domain operation type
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
        private static EmailValidationData BuildData(
            OperationType operationType,
            string value)
        {
            return new EmailValidationData()
            {
                OperationType = operationType,
                Value = value
            };
        }
        #endregion
    }
}
