using Authorization.Domain.Common.Validation.Enums;

namespace Authorization.Domain.Common.Validation.Interfaces
{
    /// <summary>
    /// Контракт окремого доменного правила валідації.
    /// Повертає успішний результат перевірки
    /// або невдалий результат з описом виявленого порушення.
    ///
    /// (Contract for an individual domain validation rule.
    /// Returns a successful validation result
    /// or a failed result describing the detected violation.)
    /// </summary>
    /// <typeparam name="TData">
    /// Тип даних, які перевіряються.
    ///
    /// (The type of the data being validated.)
    /// </typeparam>
    /// <typeparam name="TFailure">
    /// Тип представлення виявленого порушення.
    ///
    /// (The representation type of a detected violation.)
    /// </typeparam>
    internal interface IValidationRule<TData, TFailure>
        where TData : class, IValidationData
        where TFailure : class, IValidationFailure
    {
        /// <summary>
        /// Пріоритет, який визначає порядок виконання правила.
        ///
        /// (Priority that determines the rule execution order.)
        /// </summary>
        ValidationPriority Priority { get; }

        /// <summary>
        /// Перевіряє передані дані відповідно до правила.
        ///
        /// (Validates the supplied data against the rule.)
        /// </summary>
        /// <param name="data">
        /// Дані для перевірки.
        ///
        /// (The data to validate.)
        /// </param>
        /// <returns>
        /// Успішний результат, якщо порушення не виявлено,
        /// або невдалий результат з описом порушення.
        ///
        /// (A successful result if no violation was detected,
        /// or a failed result describing the violation.)
        /// </returns>
        ValidationResult<TFailure> Validate(TData data);
    }
}
