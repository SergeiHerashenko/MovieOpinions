using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Results;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Behaviors
{
    /// <summary>
    /// Перевіряє запит перед наступним етапом конвеєра та повертає очікувані помилки через Result.
    ///
    /// (Validates a request before the next pipeline stage and returns expected failures through Result.)
    /// </summary>
    /// <remarks>
    /// Типізовані коди беруться з CustomState. Стандартні повідомлення FluentValidation
    /// та вхідні значення не переносяться до Error.
    ///
    /// (Typed codes are read from CustomState. Default FluentValidation messages
    /// and input values are not copied into Error.)
    /// </remarks>
    /// <typeparam name="TRequest">
    /// Тип запиту MediatR.
    ///
    /// (The MediatR request type.)
    /// </typeparam>
    /// <typeparam name="TResponse">
    /// Тип відповіді; для помилок валідації підтримуються Result і Result&lt;T&gt;.
    ///
    /// (The response type; validation failures support Result and Result&lt;T&gt;.)
    /// </typeparam>
    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;
        private readonly ILogger<ValidationBehavior<TRequest, TResponse>> _logger;

        /// <summary>
        /// Приймає валідатори поточного типу запиту.
        ///
        /// (Accepts validators for the current request type.)
        /// </summary>
        /// <param name="validators">
        /// Зареєстровані валідатори запиту.
        ///
        /// (Registered request validators.)
        /// </param>
        /// <param name="logger">
        /// Журнал відхилених валідаторами запитів.
        ///
        /// (The logger for requests rejected by validators.)
        /// </param>
        public ValidationBehavior(
            IEnumerable<IValidator<TRequest>> validators,
            ILogger<ValidationBehavior<TRequest, TResponse>> logger)
        {
            _validators = validators;
            _logger = logger;
        }

        /// <inheritdoc/>
        /// <exception cref="ApplicationDataInconsistencyException">
        /// Відсутній типізований код правила або необхідна фабрика Result.
        ///
        /// (A typed rule code or the required Result factory is missing.)
        /// </exception>
        /// <exception cref="ApplicationInvalidOperationException">
        /// Виявлено помилки валідації, але тип відповіді не підтримує їх повернення через Result.
        ///
        /// (Validation failed, but the response type does not support returning failures through Result.)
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
        /// Створює невдалий Result відповідного типу, не викликаючи наступний етап конвеєра.
        ///
        /// (Creates a failed Result of the required type without invoking the next pipeline stage.)
        /// </summary>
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
