using Authorization.Application.Common.Errors;
using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Exceptions.Enums;
using FluentValidation;

namespace Authorization.Application.Common.Validation
{
    /// <summary>
    /// Надає розширення FluentValidation для прив’язки типізованих кодів помилок.
    ///
    /// (Provides FluentValidation extensions for attaching typed error codes.)
    /// </summary>
    public static class ValidationExtensions
    {
        /// <summary>
        /// Прив’язує доменний код до правила валідації та його CustomState.
        ///
        /// (Attaches a domain error code to a validation rule and its CustomState.)
        /// </summary>
        /// <typeparam name="T">
        /// Тип моделі, що валідується.
        ///
        /// (The validated model type.)
        /// </typeparam>
        /// <typeparam name="TProperty">
        /// Тип властивості моделі.
        ///
        /// (The model property type.)
        /// </typeparam>
        /// <param name="rule">
        /// Правило валідації для налаштування.
        ///
        /// (The validation rule to configure.)
        /// </param>
        /// <param name="errorCode">
        /// Типізований код помилки.
        ///
        /// (The typed error code.)
        /// </param>
        /// <returns>
        /// Правило з налаштованим кодом помилки.
        ///
        /// (The rule with its configured error code.)
        /// </returns>
        /// <exception cref="ApplicationDataInconsistencyException">
        /// Код відсутній або не має непорожнього значення.
        ///
        /// (The code is missing or has no non-blank value.)
        /// </exception>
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
        /// Прив’язує прикладний код до правила валідації та його CustomState.
        ///
        /// (Attaches a application error code to a validation rule and its CustomState.)
        /// </summary>
        /// <typeparam name="T">
        /// Тип моделі, що валідується.
        ///
        /// (The validated model type.)
        /// </typeparam>
        /// <typeparam name="TProperty">
        /// Тип властивості моделі.
        ///
        /// (The model property type.)
        /// </typeparam>
        /// <param name="rule">
        /// Правило валідації для налаштування.
        ///
        /// (The validation rule to configure.)
        /// </param>
        /// <param name="errorCode">
        /// Типізований код помилки.
        ///
        /// (The typed error code.)
        /// </param>
        /// <returns>
        /// Правило з налаштованим кодом помилки.
        ///
        /// (The rule with its configured error code.)
        /// </returns>
        /// <exception cref="ApplicationDataInconsistencyException">
        /// Код відсутній або не має непорожнього значення.
        ///
        /// (The code is missing or has no non-blank value.)
        /// </exception>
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
