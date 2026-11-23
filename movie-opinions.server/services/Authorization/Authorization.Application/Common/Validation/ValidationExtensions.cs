using Authorization.Application.Common.Errors;
using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Exceptions.Enums;
using FluentValidation;

namespace Authorization.Application.Common.Validation
{
    /// <summary>
    /// Пов’язує правила FluentValidation із типізованими кодами помилок.
    ///
    /// (Associates FluentValidation rules with typed error codes.)
    /// </summary>
    /// <remarks>
    /// Під час формування Result слід використовувати код із CustomState. Стандартний ErrorMessage не призначений для
    /// відповіді API та може містити вхідні значення.
    ///
    /// (Use the code from CustomState when building a Result. The default ErrorMessage is not intended for an API
    /// response and may contain input values.)
    /// </remarks>
    public static class ValidationExtensions
    {
        /// <summary>
        /// Задає рядковий доменний код і зберігає його типізований об’єкт у CustomState.
        ///
        /// (Sets the domain code string and retains its typed object in CustomState.)
        /// </summary>
        /// <param name="rule">
        /// Правило, до якого додається код помилки.
        ///
        /// (The rule to associate with the error code.)
        /// </param>
        /// <param name="errorCode">
        /// Ненульовий код із доменного каталогу очікуваних помилок.
        ///
        /// (A non-null code from the domain catalog of expected errors.)
        /// </param>
        public static IRuleBuilderOptions<T, TProperty> WithDomainErrorCode<T, TProperty>(
            this IRuleBuilderOptions<T, TProperty> rule,
            DomainErrorCode errorCode)
        {
            if (errorCode is null || string.IsNullOrWhiteSpace(errorCode.Value))
            {
                throw ApplicationDataInconsistencyException.Empty<T>(
                    nameof(errorCode),
                    OperationType.Create
                );
            }

            return rule
                .WithErrorCode(errorCode.Value)
                .WithState(_ => errorCode);
        }

        /// <summary>
        /// Задає рядковий код Application і зберігає його типізований об’єкт у CustomState.
        ///
        /// (Sets the application code string and retains its typed object in CustomState.)
        /// </summary>
        /// <param name="rule">
        /// Правило, до якого додається код помилки.
        ///
        /// (The rule to associate with the error code.)
        /// </param>
        /// <param name="errorCode">
        /// Ненульовий код із каталогу очікуваних помилок Application.
        ///
        /// (A non-null code from the application catalog of expected errors.)
        /// </param>
        public static IRuleBuilderOptions<T, TProperty> WithApplicationErrorCode<T, TProperty>(
            this IRuleBuilderOptions<T, TProperty> rule,
            ApplicationErrorCode errorCode)
        {
            if (errorCode is null || string.IsNullOrWhiteSpace(errorCode.Value))
            {
                throw ApplicationDataInconsistencyException.Empty<T>(
                    nameof(errorCode),
                    OperationType.Create
                );
            }

            return rule
                .WithErrorCode(errorCode.Value)
                .WithState(_ => errorCode);
        }
    }
}
