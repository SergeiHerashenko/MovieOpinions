using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Validation;

namespace Authorization.Domain.Common.ValueObjects.EmailUser.Validation.DomainPart
{
    /// <summary>
    /// Координує структурну валідацію доменної частини email-адреси
    /// та політики, що застосовуються лише під час створення.
    ///
    /// Структурні правила використовуються як під час створення,
    /// так і під час відновлення. Політика заборонених доменів
    /// виконується лише під час створення і тільки після успішної
    /// структурної валідації.
    ///
    /// (Coordinates structural validation of the email domain part
    /// and policies applied only during creation.
    ///
    /// Structural rules are used during both creation and restoration.
    /// The blocked-domain policy is evaluated only during creation
    /// and only after successful structural validation.)
    /// </summary>
    internal static partial class EmailDomainValidator
    {
        #region Rules
        /// <summary>
        /// Містить політики, які застосовуються лише до створення
        /// нових доменних частин email-адрес.
        ///
        /// (Contains policies applied only when creating
        /// new email domain parts.)
        /// </summary>
        private static readonly
            ValidationOrchestrator<EmailDomainValidationData, ValidationFailure> _creationPolicyValidation = new(
                [
                    new BlockedEmailDomainRule()
                ]
            );

        /// <summary>
        /// Містить структурні правила, спільні для створення
        /// та відновлення доменної частини.
        ///
        /// (Contains structural rules shared by creation
        /// and restoration of the domain part.)
        /// </summary>
        private static readonly
            ValidationOrchestrator<EmailDomainValidationData, ValidationFailure> _structuralValidation = new(
                [
                    new RequiredRule(),
                    new RegexEmailDomainRule(),
                    new TooLongEmailDomainRule(),
                    new TooShortEmailDomainRule()
                ]
            );
        #endregion

        #region Validation
        /// <summary>
        /// Перевіряє нормалізоване значення під час створення.
        ///
        /// Спочатку виконує структурну валідацію, а після її
        /// успішного завершення — політики створення.
        ///
        /// (Validates a normalized value during creation.
        ///
        /// Structural validation is performed first, followed by
        /// creation policies after structural validation succeeds.)
        /// </summary>
        /// <param name="operationType">
        /// Операція, під час якої виконується валідація.
        ///
        /// (The operation during which validation is performed.)
        /// </param>
        /// <param name="value">
        /// Нормалізоване значення доменної частини.
        ///
        /// (The normalized email domain-part value.)
        /// </param>
        /// <returns>
        /// Успішний результат, якщо структурні правила та політики
        /// створення виконані, або невдалий результат
        /// із першою виявленою доменною помилкою.
        ///
        /// (A successful result when structural rules and creation
        /// policies succeed, or a failed result containing
        /// the first detected domain error.)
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

            var structuralResult = DomainValidationExecutor.ValidateForError(_structuralValidation, data);

            if (structuralResult.IsInvalid)
            {
                return structuralResult;
            }

            return DomainValidationExecutor.ValidateForError(_creationPolicyValidation, data);
        }

        /// <summary>
        /// Перевіряє збережене значення за структурними правилами
        /// та створює відповідний об’єкт доменного винятку.
        ///
        /// Політики створення, зокрема список заборонених доменів,
        /// під час відновлення не застосовуються.
        ///
        /// Метод повертає об’єкт винятку для звичайного порушення
        /// валідності, але самостійно його не кидає. Винятки
        /// порушення внутрішніх передумов передаються безпосередньо виклику.
        ///
        /// (Validates a persisted value using structural rules
        /// and creates the corresponding domain exception object.
        ///
        /// Creation policies, including the blocked-domain list,
        /// are not applied during restoration.
        ///
        /// The method returns the exception object for a regular validation
        /// failure without throwing it. Internal precondition exceptions
        /// propagate directly to the caller.)
        /// </summary>
        /// <param name="operationType">
        /// Операція, під час якої виконується валідація.
        ///
        /// (The operation during which validation is performed.)
        /// </param>
        /// <param name="value">
        /// Збережене значення доменної частини.
        ///
        /// (The persisted email domain-part value.)
        /// </param>
        /// <returns>
        /// Успішний результат, якщо структурні правила виконані,
        /// або невдалий результат зі створеним об’єктом винятку
        /// для першого виявленого порушення.
        ///
        /// (A successful result when structural rules succeed,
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

            return DomainValidationExecutor.ValidateForException(_structuralValidation, data);
        }
        #endregion

        #region Helpers
        /// <summary>
        /// Формує незмінний набір даних для виконання правил валідації.
        ///
        /// (Builds an immutable data set used by the validation rules.)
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
        private static EmailDomainValidationData BuildData(OperationType operationType, string value)
        {
            return new EmailDomainValidationData()
            {
                OperationType = operationType,
                Value = value
            };
        }
        #endregion
    }
}
