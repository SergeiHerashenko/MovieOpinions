using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;
using Authorization.Domain.Common.Errors.Interfaces;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Results;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Behaviors
{
    /// <summary>
    /// Виконує прикладну валідацію MediatR-запиту до виклику його обробника.
    ///
    /// (Performs application validation of a MediatR request before invoking its handler.)
    /// </summary>
    /// <typeparam name="TRequest">
    /// Тип запиту.
    ///
    /// (The request type.)
    /// </typeparam>
    /// <typeparam name="TResponse">
    /// Тип відповіді запиту.
    ///
    /// (The request response type.)
    /// </typeparam>
    /// <remarks>
    /// Очікувані помилки передаються через Result. Відсутній типізований код або непідтримувана форма відповіді є
    /// дефектом конфігурації.
    ///
    /// (Expected errors are returned through Result. A missing typed code or unsupported response shape is a
    /// configuration defect.)
    /// </remarks>
    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;
        private readonly ILogger<ValidationBehavior<TRequest, TResponse>> _logger;

        /// <summary>
        /// Приймає валідатори запиту та журнал діагностики.
        ///
        /// (Accepts the request validators and diagnostics logger.)
        /// </summary>
        /// <param name="validators">
        /// Валідатори для поточного типу запиту.
        ///
        /// (The validators for the current request type.)
        /// </param>
        /// <param name="logger">
        /// Журнал діагностичної інформації операції.
        ///
        /// (The operation diagnostics logger.)
        /// </param>
        public ValidationBehavior(
            IEnumerable<IValidator<TRequest>> validators,
            ILogger<ValidationBehavior<TRequest, TResponse>> logger)
        {
            _validators = validators;
            _logger = logger;
        }

        /// <summary>
        /// Виконує валідатори з окремими контекстами, перетворює помилки та викликає наступний крок за успішної
        /// валідації.
        ///
        /// (Runs the validators with separate contexts, converts failures, and invokes the next step on successful
        /// validation.)
        /// </summary>
        /// <param name="request">
        /// Запит для перевірки.
        ///
        /// (The request to validate.)
        /// </param>
        /// <param name="next">
        /// Наступний делегат конвеєра MediatR.
        ///
        /// (The next MediatR pipeline delegate.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The cancellation token.)
        /// </param>
        /// <returns>
        /// Відповідь наступного кроку або невдалий Result.
        ///
        /// (The next-step response or a failed Result.)
        /// </returns>
        /// <exception cref="ApplicationDataInconsistencyException">
        /// Відсутній типізований код помилки або необхідна фабрика Result.
        ///
        /// (A typed error code or the required Result factory is missing.)
        /// </exception>
        /// <exception cref="ApplicationInvalidOperationException">
        /// Тип відповіді не підтримує формування невдалого Result.
        ///
        /// (The response type does not support construction of a failed Result.)
        /// </exception>
        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken = default)
        {
            if (!_validators.Any())
            {
                return await next();
            }

            // Окремі контексти запобігають спільному накопиченню й дублюванню помилок.
            // Separate contexts prevent shared failure accumulation and duplicate errors.
            var validationResult = await Task.WhenAll(
                _validators.Select(validator => validator.ValidateAsync(
                    new ValidationContext<TRequest>(request),
                    cancellationToken
                ))
            );

            var failures = validationResult
                .SelectMany(r => r.Errors)
                .Where(f => f != null)
                .ToList();

            if (failures.Count == 0)
            {
                return await next();
            }

            // Зберігаємо типізований код і власний опис без вхідних значень та стандартного ErrorMessage.
            // Keep the typed code and an internal description without input values or the default ErrorMessage.
            var errors = failures
                .Select(failure =>
                {
                    var errorCode = failure.CustomState as IErrorCode;

                    if (errorCode is null)
                    {
                        throw ApplicationDataInconsistencyException.Empty<TRequest>(
                            nameof(errorCode),
                            OperationType.Create,
                            message: $"Validation rule for property '{failure.PropertyName}' has no typed error code."
                        );
                    }

                    return new Error(
                        errorCode,
                        $"Validation failed for property '{failure.PropertyName}'. " +
                        $"Request: '{typeof(TRequest).Name}'.",
                        ErrorType.Validation
                    );
                })
                .ToList();

            _logger.LogInformation(
                "Request rejected by validation. RequestType: {RequestType}, ErrorCodes: {ErrorCodes}.",
                typeof(TRequest).Name,
                string.Join(", ", errors.Select(error => error.Code).Distinct())
            );

            return CreateFailureResult(errors);
        }

        /// <summary>
        /// Створює невдалий Result або Result&lt;T&gt; відповідно до типу відповіді запиту.
        ///
        /// (Creates a failed Result or Result&lt;T&gt; matching the request response type.)
        /// </summary>
        /// <param name="errors">
        /// Помилки прикладної валідації.
        ///
        /// (The application validation errors.)
        /// </param>
        /// <returns>
        /// Невдала відповідь потрібного типу.
        ///
        /// (The failed response of the required type.)
        /// </returns>
        /// <exception cref="ApplicationDataInconsistencyException">
        /// Не знайдено необхідної фабрики невдалого Result.
        ///
        /// (The required failed Result factory cannot be found.)
        /// </exception>
        /// <exception cref="ApplicationInvalidOperationException">
        /// Тип відповіді не підтримується.
        ///
        /// (The response type is unsupported.)
        /// </exception>
        private static TResponse CreateFailureResult(List<Error> errors)
        {
            var responseType = typeof(TResponse);

            if (responseType == typeof(Result))
            {
                return (TResponse)(object)Result.Failure(errors);
            }

            if (responseType.IsGenericType &&
                responseType.GetGenericTypeDefinition() == typeof(Result<>))
            {
                // Для Result<T> знаходимо фабрику відповідного закритого узагальненого типу.
                // Resolve the failure factory for the matching closed generic Result<T> type.
                var dataType = responseType.GetGenericArguments()[0];

                var failureMethod = typeof(Result<>)
                    .MakeGenericType(dataType)
                    .GetMethod(nameof(Result.Failure), new[] { typeof(IReadOnlyList<Error>) });

                if (failureMethod is null)
                {
                    throw ApplicationDataInconsistencyException.Empty<TResponse>(
                        nameof(failureMethod),
                        OperationType.Read
                    );
                }

                return (TResponse)failureMethod.Invoke(null, new object[] { errors })!;
            }

            throw ApplicationInvalidOperationException.UnsupportedValue<TResponse>(
                responseType.FullName ?? responseType.Name,
                OperationType.Read
            );
        }
    }
}
