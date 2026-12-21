using Authorization.Domain.Common.Exceptions;
using Authorization.Domain.Common.Exceptions.Enums;

namespace Authorization.Application.Common.Exceptions.ApplicationException
{
    /// <summary>
    /// Представляє неприпустиму внутрішню операцію прикладного шару.
    ///
    /// (Represents an invalid internal application-layer operation.)
    /// </summary>
    public sealed class ApplicationInvalidOperationException : BaseException<ApplicationExceptionCode>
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
        private ApplicationInvalidOperationException(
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
        /// <param name="valueName">
        /// Назва проблемного значення.
        ///
        /// (The problematic value name.)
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
            string valueName,
            OperationType operationType,
            IReadOnlyDictionary<string, object>? context = null)
        {
            var data = new Dictionary<string, object>()
            {
                ["Layer"] = "Application",
                ["Type"] = typeof(TType).Name,
                ["ValueName"] = valueName,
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

        #region ValueAccessOnFailure
        /// <summary>
        /// Створює виняток для неприпустимого доступу до значення невдалого результату.
        ///
        /// (Creates an exception for invalid access to a failed result value.)
        /// </summary>
        /// <typeparam name="TType">
        /// Тип, у контексті якого виникла проблема.
        ///
        /// (The type in whose context the issue occurred.)
        /// </typeparam>
        /// <param name="valueName">
        /// Назва проблемного значення.
        ///
        /// (The problematic value name.)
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
        /// Виняток неприпустимої операції.
        ///
        /// (The invalid operation exception.)
        /// </returns>
        public static ApplicationInvalidOperationException ValueAccessOnFailure<TType>(
            string valueName,
            OperationType operationType = OperationType.Read,
            string? message = null,
            IReadOnlyDictionary<string, object>? context = null,
            Exception? innerException = null)
        {
            var data = BuildContext<TType>(valueName, operationType, context);

            var errorMessage = message ?? BuildValueAccessOnFailureMessage<TType>(valueName);

            return new(
                ApplicationExceptionCodes.ApplicationInvalidOperation.ValueAccessOnFailure,
                ExceptionType.InvalidOperation,
                errorMessage,
                data,
                innerException
            );
        }

        /// <summary>
        /// Формує стандартний опис недоступного значення.
        ///
        /// (Builds the default inaccessible-value description.)
        /// </summary>
        /// <typeparam name="TType">
        /// Тип, у контексті якого виникла проблема.
        ///
        /// (The type in whose context the issue occurred.)
        /// </typeparam>
        /// <param name="valueName">
        /// Назва проблемного значення.
        ///
        /// (The problematic value name.)
        /// </param>
        /// <returns>
        /// Текст діагностичного повідомлення.
        ///
        /// (The diagnostic message text.)
        /// </returns>
        private static string BuildValueAccessOnFailureMessage<TType>(string valueName)
        {
            return $"Unable to access the value '{valueName}' in type '{typeof(TType).Name}'.";
        }
        #endregion

        #region UnsupportedValue
        /// <summary>
        /// Створює виняток для значення або форми відповіді, які не підтримуються.
        ///
        /// (Creates an exception for an unsupported value or response shape.)
        /// </summary>
        /// <typeparam name="TType">
        /// Тип, у контексті якого виникла проблема.
        ///
        /// (The type in whose context the issue occurred.)
        /// </typeparam>
        /// <param name="valueName">
        /// Назва проблемного значення.
        ///
        /// (The problematic value name.)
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
        /// Виняток неприпустимої операції.
        ///
        /// (The invalid operation exception.)
        /// </returns>
        public static ApplicationInvalidOperationException UnsupportedValue<TType>(
            string valueName,
            OperationType operationType = OperationType.Read,
            string? message = null,
            IReadOnlyDictionary<string, object>? context = null,
            Exception? innerException = null)
        {
            var data = BuildContext<TType>(valueName, operationType, context);

            var errorMessage = message ?? BuildUnsupportedValueMessage<TType>(valueName);

            return new(
                ApplicationExceptionCodes.ApplicationInvalidOperation.UnsupportedValue,
                ExceptionType.InvalidOperation,
                errorMessage,
                data,
                innerException
            );
        }

        /// <summary>
        /// Формує стандартний опис непідтримуваного значення.
        ///
        /// (Builds the default unsupported-value description.)
        /// </summary>
        /// <typeparam name="TType">
        /// Тип, у контексті якого виникла проблема.
        ///
        /// (The type in whose context the issue occurred.)
        /// </typeparam>
        /// <param name="valueName">
        /// Назва проблемного значення.
        ///
        /// (The problematic value name.)
        /// </param>
        /// <returns>
        /// Текст діагностичного повідомлення.
        ///
        /// (The diagnostic message text.)
        /// </returns>
        private static string BuildUnsupportedValueMessage<TType>(string valueName)
        {
            return $"The value '{valueName}' is not supported by type '{typeof(TType).Name}'.";
        }
        #endregion

        #region UnexpectedResult
        /// <summary>
        /// Створює виняток для результату, який суперечить
        /// очікуваному перебігу операції.
        ///
        /// (Creates an exception for a result that contradicts
        /// the expected operation flow.)
        /// </summary>
        /// <typeparam name="TType">
        /// Тип, у контексті якого виникла проблема.
        ///
        /// (The type in whose context the issue occurred.)
        /// </typeparam>
        /// <param name="valueName">
        /// Назва неочікуваного результату.
        ///
        /// (The unexpected result name.)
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
        /// Виняток неприпустимої операції.
        ///
        /// (The invalid operation exception.)
        /// </returns>
        public static ApplicationInvalidOperationException UnexpectedResult<TType>(
            string valueName,
            OperationType operationType = OperationType.Read,
            string? message = null,
            IReadOnlyDictionary<string, object>? context = null,
            Exception? innerException = null)
        {
            var data = BuildContext<TType>(valueName, operationType, context);

            var errorMessage = message ?? BuildUnexpectedResultMessage<TType>(valueName);

            return new(
                ApplicationExceptionCodes.ApplicationInvalidOperation.UnexpectedResult,
                ExceptionType.InvalidOperation,
                errorMessage,
                data,
                innerException
            );
        }

        /// <summary>
        /// Формує стандартний опис неочікуваного результату.
        ///
        /// (Builds the default unexpected-result description.)
        /// </summary>
        /// <typeparam name="TType">
        /// Тип, у контексті якого виникла проблема.
        ///
        /// (The type in whose context the issue occurred.)
        /// </typeparam>
        /// <param name="valueName">
        /// Назва неочікуваного результату.
        ///
        /// (The unexpected result name.)
        /// </param>
        /// <returns>
        /// Текст діагностичного повідомлення.
        ///
        /// (The diagnostic message text.)
        /// </returns>
        private static string BuildUnexpectedResultMessage<TType>(string valueName)
        {
            return $"Unexpected result '{valueName}' in type '{typeof(TType).Name}'.";
        }
        #endregion
    }
}
