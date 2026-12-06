using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Validation.Interfaces;

namespace Authorization.Domain.Common.Validation
{
    /// <summary>
    /// Містить обидва можливі представлення порушеного правила:
    /// очікувану помилку та фабрику доменного винятку.
    ///
    /// (Contains both possible representations of a violated rule:
    /// an expected error and a domain-exception factory.)
    /// </summary>
    internal sealed class ValidationFailure : IExceptionValidationFailure
    {
        /// <summary>
        /// Доменна помилка, яка описує причину невдалої перевірки.
        ///
        /// (Domain error describing the validation failure.)
        /// </summary>
        public required Error Error { get; init; }

        /// <summary>
        /// Фабрика, що створює доменний виняток для виявленого
        /// порушення з урахуванням переданого типу операції.
        ///
        /// (Factory that creates a domain exception for the detected
        /// violation using the supplied operation type.)
        /// </summary>
        public required Func<OperationType, Exception> BuildException { get; init; }
    }
}
