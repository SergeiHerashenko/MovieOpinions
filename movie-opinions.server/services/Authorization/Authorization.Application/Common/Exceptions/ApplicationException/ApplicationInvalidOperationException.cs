using Authorization.Domain.Common.Exceptions;
using Authorization.Domain.Common.Exceptions.Enums;

namespace Authorization.Application.Common.Exceptions.ApplicationException
{
    /// <summary>
    /// Описує недопустиму внутрішню операцію шару Application.
    ///
    /// (Represents an invalid internal operation in the application layer.)
    /// </summary>
    public sealed class ApplicationInvalidOperationException : BaseException
    {
        /// <summary>
        /// Ініціалізує виняток кодом, категорією та діагностичним контекстом.
        ///
        /// (Initializes the exception with its code, category, and diagnostic context.)
        /// </summary>
        /// <param name="errorCode">
        /// Стабільний код винятку.
        ///
        /// (The stable exception code.)
        /// </param>
        /// <param name="exceptionType">
        /// Категорія винятку.
        ///
        /// (The exception category.)
        /// </param>
        /// <param name="message">
        /// Внутрішній діагностичний опис.
        ///
        /// (The internal diagnostic message.)
        /// </param>
        /// <param name="context">
        /// Діагностичний контекст винятку.
        ///
        /// (The exception diagnostic context.)
        /// </param>
        /// <param name="innerException">
        /// Початкова причина винятку, якщо вона є.
        ///
        /// (The underlying exception, when available.)
        /// </param>
        private ApplicationInvalidOperationException(
            string errorCode,
            ExceptionType exceptionType,
            string message,
            IReadOnlyDictionary<string, object> context,
            Exception? innerException = null)
            : base(errorCode, exceptionType, message, context, innerException) { }

        #region Helpers
        /// <summary>
        /// Формує контекст винятку та додає додаткові поля з префіксом Custom_.
        ///
        /// (Builds the exception context and adds extra fields with the Custom_ prefix.)
        /// </summary>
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
        /// Створює виняток для доступу до значення, недоступного в поточному стані.
        ///
        /// (Creates an exception for accessing a value unavailable in the current state.)
        /// </summary>
        /// <typeparam name="TType">
        /// Тип, пов’язаний з операцією.
        ///
        /// (The type associated with the operation.)</typeparam>
        /// <param name="valueName">
        /// Назва недоступного значення.
        ///
        /// (The name of the unavailable value.)</param>
        /// <param name="operationType">
        /// Операція для діагностики.
        ///
        /// (The operation included in diagnostics.)</param>
        /// <param name="message">
        /// Внутрішній опис або null для типового тексту.
        ///
        /// (An internal message or null.)</param>
        /// <param name="context">
        /// Додаткові поля з префіксом Custom_.
        ///
        /// (Extra fields added with the Custom_ prefix.)
        /// </param>
        /// <param name="innerException">Початкова причина, якщо є. (The underlying exception, if any.)</param>
        public static ApplicationInvalidOperationException ValueAccessOnFailure<TType>(
            string valueName,
            OperationType operationType = OperationType.Read,
            string? message = null,
            IReadOnlyDictionary<string, object>? context = null,
            Exception? innerException = null)
        {
            var data = BuildContext<TType>(
                valueName,
                operationType,
                context
            );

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
        /// Формує типовий внутрішній опис недоступного значення.
        ///
        /// (Builds the default internal message for an unavailable value.)
        /// </summary>
        private static string BuildValueAccessOnFailureMessage<TType>(string valueName)
        {
            return $"Unable to access the value '{valueName}' in type '{typeof(TType).Name}'.";
        }
        #endregion

        #region UnsupportedValue
        /// <summary>
        /// Створює виняток для значення, яке операція не підтримує.
        ///
        /// (Creates an exception for a value unsupported by the operation.)
        /// </summary>
        /// <typeparam name="TType">Тип, пов’язаний з операцією. (The type associated with the operation.)</typeparam>
        /// <param name="valueName">
        /// Назва або опис непідтримуваного значення.
        ///
        /// (The name or description of the unsupported value.)
        /// </param>
        /// <param name="operationType">
        /// Операція для діагностики.
        ///
        /// (The operation included in diagnostics.)</param>
        /// <param name="message">
        /// Внутрішній опис або null для типового тексту.
        ///
        /// (An internal message or null.)</param>
        /// <param name="context">
        /// Додаткові поля з префіксом Custom_.
        ///
        /// (Extra fields added with the Custom_ prefix.)
        /// </param>
        /// <param name="innerException">Початкова причина, якщо є. (The underlying exception, if any.)</param>
        public static ApplicationInvalidOperationException UnsupportedValue<TType>(
            string valueName,
            OperationType operationType = OperationType.Read,
            string? message = null,
            IReadOnlyDictionary<string, object>? context = null,
            Exception? innerException = null)
        {
            var data = BuildContext<TType>(
               valueName,
               operationType,
               context
            );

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
        /// Формує типовий внутрішній опис непідтримуваного значення.
        ///
        /// (Builds the default internal message for an unsupported value.)
        /// </summary>
        private static string BuildUnsupportedValueMessage<TType>(string valueName)
        {
            return $"The value '{valueName}' is not supported by type '{typeof(TType).Name}'.";
        }
        #endregion
    }
}
