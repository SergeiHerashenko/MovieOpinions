using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Validation;

namespace Authorization.Domain.Common.ValueObjects.EmailUser.Validation.LocalPart
{
    /// <summary>
    /// Координує повний набір правил валідації локальної
    /// частини email-адреси та формує потрібне представлення
    /// першого виявленого порушення.
    ///
    /// Один набір структурних правил використовується як під час
    /// створення, так і під час відновлення значення.
    ///
    /// (Coordinates the complete validation rule set for the email
    /// local part and produces the required representation
    /// of the first detected failure.
    ///
    /// The same structural rule set is used during both creation
    /// and restoration.)
    /// </summary>
    internal static partial class EmailLocalValidator
    {
        #region Rules
        /// <summary>
        /// Містить упорядкований набір структурних правил
        /// локальної частини email-адреси.
        ///
        /// (Contains the ordered structural validation rules
        /// for the email local part.)
        /// </summary>
        private static readonly ValidationOrchestrator<EmailLocalValidationData, ValidationFailure> _validation = new(
            [
                new RequiredRule(),
                new RegexEmailLocalRule(),
                new TooLongEmailLocalRule(),
                new TooShortEmailLocalRule()
            ]
        );
        #endregion

        #region Validation
        /// <summary>
        /// Перевіряє локальну частину email-адреси та формує результат
        /// із доменною помилкою, якщо виявлено порушення.
        ///
        /// (Validates the email local part and produces a result
        /// containing a domain error if a violation is detected.)
        /// </summary>
        /// <param name="operationType">
        /// Операція, під час якої виконується валідація.
        ///
        /// (The operation during which validation is performed.)
        /// </param>
        /// <param name="value">
        /// Нормалізоване значення локальної частини.
        ///
        /// (The normalized email local-part value.)
        /// </param>
        /// <returns>
        /// Успішний результат, якщо всі правила виконані,
        /// або невдалий результат із доменною помилкою першого порушення.
        ///
        /// (A successful result when all rules succeed,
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
        /// Перевіряє збережене значення та для звичайного порушення
        /// створює відповідний об’єкт доменного винятку, не кидаючи його.
        ///
        /// Винятки, спричинені порушенням внутрішніх передумов правил,
        /// передаються безпосередньо виклику.
        ///
        /// (Validates a persisted value and creates the corresponding
        /// domain exception object for a regular validation failure
        /// without throwing it.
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
        /// Збережене значення локальної частини.
        ///
        /// (The persisted email local-part value.)
        /// </param>
        /// <returns>
        /// Успішний результат, якщо всі правила виконані,
        /// або невдалий результат зі створеним об’єктом винятку
        /// для першого виявленого порушення.
        ///
        /// (A successful result when all rules succeed,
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
        /// Об’єднує вхідні значення локальної частини email-адреси та тип операції
        /// у дані для виконання правил валідації.
        ///
        /// (Combines the incoming email local part values and operation type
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
        private static EmailLocalValidationData BuildData(OperationType operationType, string value)
        {
            return new EmailLocalValidationData()
            {
                OperationType = operationType,
                Value = value
            };
        }
        #endregion
    }
}
