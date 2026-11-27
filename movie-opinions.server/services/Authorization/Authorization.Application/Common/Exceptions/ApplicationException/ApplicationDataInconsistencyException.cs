using Authorization.Domain.Common.Exceptions;
using Authorization.Domain.Common.Exceptions.Enums;

namespace Authorization.Application.Common.Exceptions.ApplicationException
{
    /// <summary>
    /// Описує порушення вимог до внутрішніх даних шару Application.
    ///
    /// (Represents a violation of internal data requirements in the application layer.)
    /// </summary>
    public sealed class ApplicationDataInconsistencyException : BaseException
    {
        /// <summary>
        /// Ініціалізує виняток кодом, категорією та діагностичним контекстом.
        ///
        /// (Initializes the exception with its code, category, and diagnostic context.)
        /// </summary>
        /// <param name="exceptionCode">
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
        private ApplicationDataInconsistencyException(
            string exceptionCode,
            ExceptionType exceptionType,
            string message,
            IReadOnlyDictionary<string, object> context,
            Exception? innerException = null)
            : base(exceptionCode, exceptionType, message, context, innerException) { }

        #region Helpers
        /// <summary>
        /// Формує контекст некоректного поля й додає передані діагностичні дані з префіксом Custom_.
        ///
        /// (Builds the invalid-field context and adds supplied diagnostic data with the Custom_ prefix.)
        /// </summary>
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
        /// Створює виняток, який описує відсутнє або порожнє значення поля.
        ///
        /// (Creates an exception describing a missing or empty field value.)
        /// </summary>
        /// <typeparam name="TType">
        /// Тип, пов’язаний із некоректним полем.
        ///
        /// (The type associated with the invalid field.)
        /// </typeparam>
        /// <param name="fieldName">
        /// Назва поля для діагностичного контексту.
        ///
        /// (The field name included in the diagnostic context.)
        /// </param>
        /// <param name="operationType">
        /// Операція, під час якої виявлено порушення.
        ///
        /// (The operation during which the violation was detected.)
        /// </param>
        /// <param name="message">
        /// Внутрішній опис; якщо null, формується типовий текст.
        ///
        /// (The internal description; a default message is built when null.)
        /// </param>
        /// <param name="context">
        /// Додаткові діагностичні дані, ключі яких отримають префікс Custom_.
        ///
        /// (Additional diagnostic data whose keys receive the Custom_ prefix.)
        /// </param>
        /// <param name="innerException">
        /// Початкова причина винятку, якщо вона є.
        ///
        /// (The underlying exception, when available.)
        /// </param>
        public static ApplicationDataInconsistencyException Empty<TType>(
            string fieldName,
            OperationType operationType,
            string? message = null,
            IReadOnlyDictionary<string, object>? context = null,
            Exception? innerException = null)
        {
            var data = BuildContext<TType>(
                fieldName,
                operationType,
                context
            );

            var errorMessage = message ?? BuildEmptyMessage<TType>(
                fieldName,
                operationType
            );

            return new(
                ApplicationExceptionCodes.ApplicationDataInconsistency.EmptyValue,
                ExceptionType.DataInconsistency,
                errorMessage,
                data,
                innerException
            );
        }

        /// <summary>
        /// Формує типовий внутрішній опис порожнього значення.
        ///
        /// (Builds the default internal description of an empty value.)
        /// </summary>
        private static string BuildEmptyMessage<TType>(string fieldName, OperationType operationType)
        {
            return $"An error occurred during the '{operationType}' operation. The field '{fieldName}' " +
                $"in type '{typeof(TType).Name}' is empty!";
        }
        #endregion
    }
}
