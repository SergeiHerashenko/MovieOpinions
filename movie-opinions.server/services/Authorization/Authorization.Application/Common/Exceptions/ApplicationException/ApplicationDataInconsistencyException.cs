using Authorization.Domain.Common.Exceptions;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Models;

namespace Authorization.Application.Common.Exceptions.ApplicationException
{
    /// <summary>
    /// Представляє неконсистентний стан прикладного шару.
    ///
    /// (Represents inconsistent application-layer state.)
    /// </summary>
    public sealed class ApplicationDataInconsistencyException : BaseException<ApplicationExceptionCode>
    {
        /// <summary>
        /// Ініціалізує виняток із кодом, категорією, повідомленням та контекстом.
        ///
        /// (Initializes the exception with its code, category, message, and context.)
        /// </summary>
        /// <param name="exceptionCode">
        /// Типізований код винятку.
        ///
        /// (The typed exception code.)
        /// </param>
        /// <param name="exceptionType">
        /// Категорія винятку.
        ///
        /// (The exception category.)
        /// </param>
        /// <param name="message">
        /// Діагностичне повідомлення.
        ///
        /// (The diagnostic message.)
        /// </param>
        /// <param name="context">
        /// Діагностичний контекст.
        ///
        /// (The diagnostic context.)
        /// </param>
        /// <param name="innerException">
        /// Внутрішній виняток або null.
        ///
        /// (The inner exception or null.)
        /// </param>
        private ApplicationDataInconsistencyException(
            ApplicationExceptionCode exceptionCode,
            ExceptionType exceptionType,
            string message,
            IReadOnlyDictionary<string, object> context,
            Exception? innerException = null)
            : base(exceptionCode, exceptionType, message, context, innerException) { }

        #region Helpers
        /// <summary>
        /// Формує діагностичний контекст із відомостями про шар, тип і операцію.
        ///
        /// (Builds diagnostic context with layer, type, and operation information.)
        /// </summary>
        /// <typeparam name="TType">
        /// Тип, у контексті якого виникла проблема.
        ///
        /// (The type in whose context the issue occurred.)
        /// </typeparam>
        /// <param name="fieldName">
        /// Назва проблемного поля.
        ///
        /// (The problematic field name.)
        /// </param>
        /// <param name="operationType">
        /// Тип операції прикладного шару.
        ///
        /// (The application operation type.)
        /// </param>
        /// <param name="context">
        /// Додатковий діагностичний контекст або null.
        ///
        /// (Additional diagnostic context or null.)
        /// </param>
        /// <returns>
        /// Контекст винятку з додатковими полями під префіксом Custom_.
        ///
        /// (The exception context with additional fields prefixed by Custom_.)
        /// </returns>
        private static Dictionary<string, object> BuildContext<TType>(
            string fieldName,
            OperationType operationType,
            IReadOnlyDictionary<string, object>? context = null)
        {
            var data = new Dictionary<string, object>()
            {
                ["Layer"] = "Application",
                ["Type"] = typeof(TType).Name,
                ["Field"] = fieldName,
                ["Operation"] = operationType.ToString()
            };

            if (context is null)
            {
                return data;
            }

            foreach (var (key, value) in context)
            {
                data[$"Custom_{key}"] = value;
            }

            return data;
        }
        #endregion

        #region Empty
        /// <summary>
        /// Створює виняток для відсутнього обов’язкового внутрішнього значення.
        ///
        /// (Creates an exception for a missing required internal value.)
        /// </summary>
        /// <typeparam name="TType">
        /// Тип, у контексті якого виникла проблема.
        ///
        /// (The type in whose context the issue occurred.)
        /// </typeparam>
        /// <param name="fieldName">
        /// Назва проблемного поля.
        ///
        /// (The problematic field name.)
        /// </param>
        /// <param name="operationType">
        /// Тип операції прикладного шару.
        ///
        /// (The application operation type.)
        /// </param>
        /// <param name="message">
        /// Власне повідомлення або null для стандартного опису.
        ///
        /// (A custom message or null for the default description.)
        /// </param>
        /// <param name="context">
        /// Додатковий діагностичний контекст або null.
        ///
        /// (Additional diagnostic context or null.)
        /// </param>
        /// <param name="innerException">
        /// Внутрішній виняток або null.
        ///
        /// (The inner exception or null.)
        /// </param>
        /// <returns>
        /// Виняток неконсистентного стану.
        ///
        /// (The data inconsistency exception.)
        /// </returns>
        public static ApplicationDataInconsistencyException Empty<TType>(
            string fieldName,
            OperationType operationType,
            string? message = null,
            IReadOnlyDictionary<string, object>? context = null,
            Exception? innerException = null)
        {
            var data = BuildContext<TType>(fieldName, operationType, context);

            var errorMessage = message ?? BuildEmptyMessage<TType>(fieldName, operationType);

            return new(
                ApplicationExceptionCodes.ApplicationDataInconsistency.EmptyValue,
                ExceptionType.DataInconsistency,
                errorMessage,
                data,
                innerException
            );
        }

        /// <summary>
        /// Формує стандартний опис відсутнього значення.
        ///
        /// (Builds the default missing-value description.)
        /// </summary>
        /// <typeparam name="TType">
        /// Тип, у контексті якого виникла проблема.
        ///
        /// (The type in whose context the issue occurred.)
        /// </typeparam>
        /// <param name="fieldName">
        /// Назва проблемного поля.
        ///
        /// (The problematic field name.)
        /// </param>
        /// <param name="operationType">
        /// Тип операції прикладного шару.
        ///
        /// (The application operation type.)
        /// </param>
        /// <returns>
        /// Текст діагностичного повідомлення.
        ///
        /// (The diagnostic message text.)
        /// </returns>
        private static string BuildEmptyMessage<TType>(string fieldName, OperationType operationType)
        {
            return $"An error occurred during the '{operationType}' operation. The field '{fieldName}' " +
                $"in type '{typeof(TType).Name}' is empty!";
        }
        #endregion

        #region IdentityMismatch
        /// <summary>
        /// Створює виняток невідповідності типізованих ідентифікаторів.
        ///
        /// (Creates an exception for mismatched strongly typed identifiers.)
        /// </summary>
        /// <typeparam name="TType">
        /// Тип, у контексті якого виникла помилка.
        ///
        /// (The type in whose context the error occurred.)
        /// </typeparam>
        /// <typeparam name="TId">
        /// Тип строго типізованого ідентифікатора.
        ///
        /// (The strongly typed identifier type.)
        /// </typeparam>
        /// <typeparam name="TValue">
        /// Тип внутрішнього значення ідентифікатора.
        ///
        /// (The identifier underlying value type.)
        /// </typeparam>
        /// <param name="fieldName">
        /// Назва поля, ідентифікатор якого перевіряється.
        ///
        /// (The field whose identifier is checked.)
        /// </param>
        /// <param name="expectedId">
        /// Очікуваний типізований ідентифікатор.
        ///
        /// (The expected strongly typed identifier.)
        /// </param>
        /// <param name="actualId">
        /// Фактичний ідентифікатор завантаженої сутності.
        ///
        /// (The actual identifier of the loaded entity.)
        /// </param>
        /// <param name="operationType">
        /// Тип операції прикладного шару.
        ///
        /// (The application operation type.)
        /// </param>
        /// <param name="message">
        /// Власне повідомлення або null для стандартного опису.
        ///
        /// (A custom message or null for the default description.)
        /// </param>
        /// <param name="context">
        /// Додатковий діагностичний контекст або null.
        ///
        /// (Additional diagnostic context or null.)
        /// </param>
        /// <param name="innerException">
        /// Початковий виняток або null.
        ///
        /// (The original exception or null.)
        /// </param>
        /// <returns>
        /// Виняток неконсистентного стану з очікуваним та фактичним значеннями в контексті.
        ///
        /// (The data inconsistency exception with expected and actual values in its context.)
        /// </returns>
        /// <remarks>
        /// Фабрика формує виняток; рішення про наявність невідповідності приймає викликач.
        ///
        /// (The factory constructs the exception; the caller determines whether a mismatch exists.)
        /// </remarks>
        public static ApplicationDataInconsistencyException IdentityMismatch<TType, TId, TValue>(
            string fieldName,
            TId expectedId,
            TId actualId,
            OperationType operationType,
            string? message = null,
            IReadOnlyDictionary<string, object>? context = null,
            Exception? innerException = null)
            where TId : StronglyTypedId<TValue>
            where TValue : notnull
        {
            var data = BuildContext<TType>(fieldName, operationType, context);

            data["ExpectedId"] = expectedId.Value;
            data["ActualId"] = actualId.Value;

            var errorMessage = message ?? BuildIdentityMismatchMessage<TType>(fieldName, operationType);

            return new(
                ApplicationExceptionCodes.ApplicationDataInconsistency.IdentityMismatch,
                ExceptionType.DataInconsistency,
                errorMessage,
                data,
                innerException
            );
        }

        /// <summary>
        /// Формує стандартний опис невідповідності ідентифікаторів.
        ///
        /// (Builds the default identifier mismatch description.)
        /// </summary>
        /// <typeparam name="TType">
        /// Тип, у контексті якого виникла помилка.
        ///
        /// (The type in whose context the error occurred.)
        /// </typeparam>
        /// <param name="fieldName">
        /// Назва поля, ідентифікатор якого перевіряється.
        ///
        /// (The field whose identifier is checked.)
        /// </param>
        /// <param name="operationType">
        /// Тип операції прикладного шару.
        ///
        /// (The application operation type.)
        /// </param>
        /// <returns>
        /// Діагностичне повідомлення.
        ///
        /// (The diagnostic message.)
        /// </returns>
        private static string BuildIdentityMismatchMessage<TType>(string fieldName, OperationType operationType)
        {
            return $"An identity mismatch occurred during the '{operationType}' operation. " +
                $"The actual identifier '{fieldName}' in type '{typeof(TType).Name}' " +
                "does not match the expected identifier.";
        }
        #endregion
    }
}
