using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Guard;

namespace Authorization.Domain.Common.Validation
{
    /// <summary>
    /// Представляє результат доменної валідації:
    /// успіх без порушення або невдачу з описом порушення.
    ///
    /// (Represents the outcome of domain validation:
    /// success without a violation or failure with a violation description.)
    /// </summary>
    /// <typeparam name="TFailure">
    /// Тип представлення виявленого порушення.
    ///
    /// (The representation type of a detected violation.)
    /// </typeparam>
    internal sealed class ValidationResult<TFailure>
        where TFailure : class
    {
        /// <summary>
        /// Вказує, чи валідація завершилася без порушень.
        ///
        /// (Indicates whether validation completed without violations.)
        /// </summary>
        public bool IsValid { get; }

        /// <summary>
        /// Вказує, чи під час валідації виявлено порушення.
        ///
        /// (Indicates whether a violation was detected during validation.)
        /// </summary>
        public bool IsInvalid => !IsValid;

        /// <summary>
        /// Збережений опис порушення або null для успішного результату.
        ///
        /// (The stored violation description, or null for a successful result.)
        /// </summary>
        private readonly TFailure? _failure;

        /// <summary>
        /// Опис порушення, виявленого під час невдалої валідації.
        /// Доступний лише коли IsInvalid дорівнює true.
        ///
        /// (The violation description produced by failed validation.
        /// Available only when IsInvalid is true.)
        /// </summary>
        /// <exception cref="DomainInvalidOperationException">
        /// Здійснено спробу отримати порушення успішного результату валідації.
        ///
        /// (An attempt was made to retrieve a violation from a successful validation result.)
        /// </exception>
        public TFailure Failure => IsInvalid
            ? _failure!
            : throw DomainInvalidOperationException.ValueAccessOnFailure<ValidationResult<TFailure>>(
                nameof(Failure),
                OperationType.Read,
                "The validation result must be invalid to access its failure."
            );

        /// <summary>
        /// Ініціалізує результат валідації та перевіряє узгодженість
        /// його статусу з наявністю опису порушення.
        ///
        /// (Initializes a validation result and verifies consistency
        /// between its status and the presence of a violation description.)
        /// </summary>
        /// <param name="isValid">
        /// Ознака успішного завершення валідації.
        ///
        /// (Indicates whether validation completed successfully.)
        /// </param>
        /// <param name="failure">
        /// Опис порушення для невдалого результату
        /// або null для успішного результату.
        ///
        /// (The violation description for a failed result,
        /// or null for a successful result.)
        /// </param>
        /// <exception cref="DomainDataInconsistencyException">
        /// Для невдалого результату передано null замість опису порушення.
        ///
        /// (Null was supplied instead of a violation description for a failed result.)
        /// </exception>
        /// <exception cref="DomainInvariantViolationException">
        /// Для успішного результату передано опис порушення.
        ///
        /// (A violation description was supplied for a successful result.)
        /// </exception>
        private ValidationResult(bool isValid, TFailure? failure)
        {
            if (!isValid)
            {
                DomainGuard.AgainstNull<ValidationResult<TFailure>>(
                    OperationType.Create,
                    (failure, nameof(failure))
                );
            }

            if (isValid && failure is not null)
            {
                throw DomainInvariantViolationException.BrokenState<ValidationResult<TFailure>>(
                    "A valid validation result must not contain a failure.",
                    new Dictionary<string, object?>
                    {
                        ["IsValid"] = isValid,
                        ["HasFailure"] = failure is not null
                    },
                    OperationType.Create
                );
            }

            IsValid = isValid;
            _failure = failure;
        }

        /// <summary>
        /// Створює успішний результат валідації без порушення.
        ///
        /// (Creates a successful validation result without a violation.)
        /// </summary>
        /// <returns>
        /// Успішний результат валідації.
        ///
        /// (A successful validation result.)
        /// </returns>
        public static ValidationResult<TFailure> Valid()
            => new(true, default);

        /// <summary>
        /// Створює невдалий результат валідації з переданим описом порушення.
        ///
        /// (Creates a failed validation result with the supplied violation description.)
        /// </summary>
        /// <param name="failure">
        /// Ненульовий опис виявленого порушення.
        ///
        /// (A non-null description of the detected violation.)
        /// </param>
        /// <returns>
        /// Невдалий результат валідації з переданим порушенням.
        ///
        /// (A failed validation result containing the supplied violation.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Переданий опис порушення дорівнює null.
        ///
        /// (The supplied violation description is null.)
        /// </exception>
        public static ValidationResult<TFailure> Invalid(TFailure failure)
            => new(false, failure);
    }
}
