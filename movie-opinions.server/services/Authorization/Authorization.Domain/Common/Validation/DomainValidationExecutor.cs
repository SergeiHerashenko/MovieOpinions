using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Validation.Interfaces;

namespace Authorization.Domain.Common.Validation
{
    /// <summary>
    /// Виконує доменну валідацію через переданий оркестратор.
    /// Повертає успішний результат або невдалий результат,
    /// що містить очікувану доменну помилку чи об’єкт винятку.
    ///
    /// Винятки, безпосередньо кинуті правилами або фабрикою
    /// винятку, не перехоплюються.
    ///
    /// (Executes domain validation through the supplied orchestrator.
    /// Returns a successful result or a failed result containing
    /// an expected domain error or an exception object.
    ///
    /// Exceptions thrown directly by rules or by the exception
    /// factory are not intercepted.)
    /// </summary>
    internal static class DomainValidationExecutor
    {
        /// <summary>
        /// Виконує валідацію та перетворює виявлене порушення
        /// на очікувану доменну помилку всередині результату.
        ///
        /// (Executes validation and converts a detected violation
        /// into an expected domain error within the result.)
        /// </summary>
        /// <typeparam name="TData">
        /// Тип даних, що перевіряються.
        ///
        /// (The type of the data being validated.)
        /// </typeparam>
        /// <typeparam name="TFailure">
        /// Тип представлення порушення, що містить очікувану доменну помилку.
        ///
        /// (The violation representation type containing an expected domain error.)
        /// </typeparam>
        /// <param name="validator">
        /// Оркестратор правил валідації.
        ///
        /// (The validation rule orchestrator.)
        /// </param>
        /// <param name="data">
        /// Дані для перевірки.
        ///
        /// (The data to validate.)
        /// </param>
        /// <returns>
        /// Успішний результат, якщо порушень не виявлено,
        /// або невдалий результат з доменною помилкою першого порушення.
        ///
        /// (A successful result if no violations were detected,
        /// or a failed result containing the domain error for the first violation.)
        /// </returns>
        internal static ValidationResult<Error> ValidateForError<TData, TFailure>(
            ValidationOrchestrator<TData, TFailure> validator,
            TData data)
            where TData : class, IValidationData
            where TFailure : class, IValidationFailure
        {
            var validationResult = validator.Validate(data);

            if (validationResult.IsValid)
            {
                return ValidationResult<Error>.Valid();
            }

            return ValidationResult<Error>.Invalid(validationResult.Failure.Error);
        }

        /// <summary>
        /// Виконує валідацію та створює відповідний об’єкт винятку
        /// для виявленого порушення, але самостійно його не кидає.
        ///
        /// (Executes validation and creates the corresponding exception
        /// object for a detected violation without throwing it.)
        /// </summary>
        /// <typeparam name="TData">
        /// Тип даних, що перевіряються та містять контекст операції.
        ///
        /// (The type of validation data containing the operation context.)
        /// </typeparam>
        /// <typeparam name="TFailure">
        /// Тип представлення порушення, що підтримує побудову доменного винятку.
        ///
        /// (The violation representation type supporting domain exception construction.)
        /// </typeparam>
        /// <param name="validator">
        /// Оркестратор правил валідації.
        ///
        /// (The validation rule orchestrator.)
        /// </param>
        /// <param name="data">
        /// Дані для перевірки разом із типом виконуваної операції.
        ///
        /// (The data to validate, including the operation type.)
        /// </param>
        /// <returns>
        /// Успішний результат, якщо порушень не виявлено,
        /// або невдалий результат з об’єктом винятку для першого порушення.
        ///
        /// (A successful result if no violations were detected,
        /// or a failed result containing an exception object for the first violation.)
        /// </returns>
        internal static ValidationResult<Exception> ValidateForException<TData, TFailure>(
            ValidationOrchestrator<TData, TFailure> validator,
            TData data)
            where TData : class, IValidationData, IHasOperationType
            where TFailure : class, IExceptionValidationFailure
        {
            var validationResult = validator.Validate(data);

            if (validationResult.IsValid)
            {
                return ValidationResult<Exception>.Valid();
            }

            var exception = validationResult.Failure.BuildException(data.OperationType);

            return ValidationResult<Exception>.Invalid(exception);
        }
    }
}
