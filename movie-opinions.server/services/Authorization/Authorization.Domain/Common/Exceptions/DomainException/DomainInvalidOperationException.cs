using Authorization.Domain.Common.Exceptions.Enums;

namespace Authorization.Domain.Common.Exceptions.DomainException
{
    /// <summary>
    /// Внутрішній виняток некоректного використання доменної операції:
    /// доступу до недоступного значення, відсутнього колбеку
    /// або порушення передумови.
    ///
    /// (Internal exception for invalid use of a domain operation:
    /// access to an unavailable value, a missing callback,
    /// or a violated precondition.)
    /// </summary>
    public sealed class DomainInvalidOperationException : BaseException<DomainExceptionCode>
    {
        /// <summary>
        /// Передає типізований код, категорію, повідомлення,
        /// діагностичний контекст і початковий виняток базовому конструктору.
        ///
        /// (Passes the typed code, category, message,
        /// diagnostic context, and original exception to the base constructor.)
        /// </summary>
        /// <param name="exceptionCode">
        /// Типізований діагностичний код винятку.
        ///
        /// (The typed diagnostic exception code.)
        /// </param>
        /// <param name="exceptionType">
        /// Семантична категорія внутрішнього винятку.
        ///
        /// (The semantic internal exception category.)
        /// </param>
        /// <param name="message">
        /// Повідомлення внутрішнього винятку.
        ///
        /// (The internal exception message.)
        /// </param>
        /// <param name="context">
        /// Додаткові значення діагностичного контексту.
        ///
        /// (The additional diagnostic context values.)
        /// </param>
        /// <param name="innerException">
        /// Початковий виняток або null, якщо його немає.
        ///
        /// (The original exception, or null when absent.)
        /// </param>
        private DomainInvalidOperationException(
            DomainExceptionCode exceptionCode,
            ExceptionType exceptionType,
            string message,
            IReadOnlyDictionary<string, object> context,
            Exception? innerException = null)
            : base(exceptionCode, exceptionType, message, context, innerException) { }

        #region ValueAccessOnFailure
        /// <summary>
        /// Створює виняток для випадку, коли здійснюється спроба отримати значення,
        /// доступ до якого неможливий у поточному стані системи.
        ///
        /// (Creates an exception for cases when an attempt is made to access a value that is
        /// unavailable in the current state.)
        /// </summary>
        /// <typeparam name="TType">
        /// Тип, у якому виконується некоректна операція.
        ///
        /// (The type in which the invalid operation is performed.)
        /// </typeparam>
        /// <param name="valueName">
        /// Назва значення або властивості, до яких намагалися отримати доступ.
        ///
        /// (The name of the value or property that was accessed.)
        /// </param>
        /// <param name="operationType">
        /// Операція, під час якої виявлено проблему.
        /// За замовчуванням — Read.
        ///
        /// (The operation during which the issue was detected.
        /// Defaults to Read.)
        /// </param>
        /// <param name="message">
        /// Непорожнє діагностичне повідомлення.
        /// Якщо null, формується стандартне повідомлення.
        /// Порожній рядок або рядок лише з пробільних символів
        /// відхиляється базовим конструктором.
        ///
        /// (A non-blank diagnostic message.
        /// If null, a default message is generated.
        /// An empty or whitespace-only string is rejected
        /// by the base constructor.)
        /// </param>
        /// <param name="context">
        /// Додаткові дані, ключі яких додаються до контексту
        /// з префіксом "Custom_".
        ///
        /// (Additional data whose keys are added to the context
        /// with the "Custom_" prefix.)
        /// </param>
        /// <param name="innerException">
        /// Початковий виняток, що спричинив проблему, якщо він є.
        ///
        /// (The original exception that caused the issue, if any.)
        /// </param>
        /// <returns>
        /// Створений виняток некоректної операції.
        ///
        /// (The created invalid operation exception.)
        /// </returns>
        /// <exception cref="ArgumentException">
        /// Передане повідомлення порожнє або складається
        /// лише з пробільних символів.
        ///
        /// (The supplied message is empty or whitespace-only.)
        /// </exception>
        public static DomainInvalidOperationException ValueAccessOnFailure<TType>(
            string valueName,
            OperationType operationType = OperationType.Read,
            string? message = null,
            IReadOnlyDictionary<string, object>? context = null,
            Exception? innerException = null)
        {
            var data = new Dictionary<string, object>()
            {
                ["Layer"] = "Domain",
                ["Type"] = typeof(TType).Name,
                ["Operation"] = operationType.ToString(),
                ["ValueName"] = valueName
            };

            if (context is not null)
            {
                foreach (var (key, value) in context)
                {
                    data[$"Custom_{key}"] = value;
                }
            }

            var errorMessage = message ?? BuildValueAccessOnFailureMessage<TType>(valueName);

            return new(
                DomainExceptionCodes.DomainInvalidOperation.ValueAccessOnFailure,
                ExceptionType.InvalidOperation,
                errorMessage,
                data,
                innerException
            );
        }

        /// <summary>
        /// Формує типовий опис доступу до недоступного значення.
        ///
        /// (Builds the default description of access to an unavailable value.)
        /// </summary>
        /// <typeparam name="TType">
        /// Доменний тип, для якого формується результат або діагностика.
        ///
        /// (The domain type for which the result or diagnostics is created.)
        /// </typeparam>
        /// <param name="valueName">
        /// Назва поля, значення або колбека для діагностики.
        ///
        /// (The field, value, or callback name used in diagnostics.)
        /// </param>
        /// <returns>
        /// Сформоване діагностичне повідомлення.
        ///
        /// (The generated diagnostic message.)
        /// </returns>
        private static string BuildValueAccessOnFailureMessage<TType>(string valueName)
        {
            return $"Unable to access the value '{valueName}' in type '{typeof(TType).Name}'!";
        }
        #endregion

        #region NullCallback
        /// <summary>
        /// Створює виняток для випадку, коли переданий колбек (функція зворотного виклику) виявився null.
        ///
        /// (Creates an exception for cases when a provided callback delegate is null.)
        /// </summary>
        /// <typeparam name="TType">
        /// Тип, у якому виконується некоректна операція.
        ///
        /// (The type in which the invalid operation is performed.)
        /// </typeparam>
        /// <param name="callbackName">
        /// Назва колбеку, значення якого дорівнює null.
        ///
        /// (The name of the callback whose value is null.)
        /// </param>
        /// <param name="operationType">
        /// Операція, під час якої виявлено проблему.
        /// За замовчуванням — Read.
        ///
        /// (The operation during which the issue was detected.
        /// Defaults to Read.)
        /// </param>
        /// <param name="message">
        /// Непорожнє діагностичне повідомлення.
        /// Якщо null, формується стандартне повідомлення.
        /// Порожній рядок або рядок лише з пробільних символів
        /// відхиляється базовим конструктором.
        ///
        /// (A non-blank diagnostic message.
        /// If null, a default message is generated.
        /// An empty or whitespace-only string is rejected
        /// by the base constructor.)
        /// </param>
        /// <param name="context">
        /// Додаткові дані, ключі яких додаються до контексту
        /// з префіксом "Custom_".
        ///
        /// (Additional data whose keys are added to the context
        /// with the "Custom_" prefix.)
        /// </param>
        /// <param name="innerException">
        /// Початковий виняток, що спричинив проблему, якщо він є.
        ///
        /// (The original exception that caused the issue, if any.)
        /// </param>
        /// <returns>
        /// Створений виняток некоректної операції.
        ///
        /// (The created invalid operation exception.)
        /// </returns>
        /// <exception cref="ArgumentException">
        /// Передане повідомлення порожнє або складається
        /// лише з пробільних символів.
        ///
        /// (The supplied message is empty or whitespace-only.)
        /// </exception>
        public static DomainInvalidOperationException NullCallback<TType>(
            string callbackName,
            OperationType operationType = OperationType.Read,
            string? message = null,
            IReadOnlyDictionary<string, object>? context = null,
            Exception? innerException = null)
        {
            var data = new Dictionary<string, object>()
            {
                ["Layer"] = "Domain",
                ["Type"] = typeof(TType).Name,
                ["Operation"] = operationType.ToString(),
                ["CallbackName"] = callbackName
            };

            if (context is not null)
            {
                foreach (var (key, value) in context)
                {
                    data[$"Custom_{key}"] = value;
                }
            }

            var errorMessage = message ?? BuildNullCallbackMessage<TType>(callbackName, operationType);

            return new(
                DomainExceptionCodes.DomainInvalidOperation.NullCallback,
                ExceptionType.InvalidOperation,
                errorMessage,
                data,
                innerException
            );
        }

        /// <summary>
        /// Формує типовий опис відсутнього callback для доменної операції.
        ///
        /// (Builds the default description of a missing callback for a domain operation.)
        /// </summary>
        /// <typeparam name="TType">
        /// Доменний тип, для якого формується результат або діагностика.
        ///
        /// (The domain type for which the result or diagnostics is created.)
        /// </typeparam>
        /// <param name="callbackName">
        /// Назва поля, значення або колбека для діагностики.
        ///
        /// (The field, value, or callback name used in diagnostics.)
        /// </param>
        /// <param name="operationType">
        /// Тип доменної операції для діагностики.
        ///
        /// (The domain operation type used in diagnostics.)
        /// </param>
        /// <returns>
        /// Сформоване діагностичне повідомлення.
        ///
        /// (The generated diagnostic message.)
        /// </returns>
        private static string BuildNullCallbackMessage<TType>(string callbackName, OperationType operationType)
        {
            return $"The callback '{callbackName}' is null during {operationType} for type '{typeof(TType).Name}'!";
        }
        #endregion

        #region PreconditionFailed
        /// <summary>
        /// Створює виняток для випадку, коли порушено передумову (precondition)
        /// або необхідний стан для виконання операції.
        ///
        /// (Creates an exception for cases when a precondition or required state for executing an
        /// operation is violated.)
        /// </summary>
        /// <typeparam name="TType">
        /// Тип, у якому виконується некоректна операція.
        ///
        /// (The type in which the invalid operation is performed.)
        /// </typeparam>
        /// <param name="sourceContext">
        /// Назва компонента, правила або методу,
        /// у якому виявлено порушення передумови.
        ///
        /// (The name of the component, rule, or method
        /// where the precondition violation was detected.)
        /// </param>
        /// <param name="prerequisite">
        /// Опис умови, яка має виконуватися для здійснення операції.
        ///
        /// (A description of the condition that must hold
        /// for the operation to proceed.)
        /// </param>
        /// <param name="operationType">
        /// Операція, під час якої виявлено проблему.
        /// За замовчуванням — Read.
        ///
        /// (The operation during which the issue was detected.
        /// Defaults to Read.)
        /// </param>
        /// <param name="message">
        /// Непорожнє діагностичне повідомлення.
        /// Якщо null, формується стандартне повідомлення.
        /// Порожній рядок або рядок лише з пробільних символів
        /// відхиляється базовим конструктором.
        ///
        /// (A non-blank diagnostic message.
        /// If null, a default message is generated.
        /// An empty or whitespace-only string is rejected
        /// by the base constructor.)
        /// </param>
        /// <param name="context">
        /// Додаткові дані, ключі яких додаються до контексту
        /// з префіксом "Custom_".
        ///
        /// (Additional data whose keys are added to the context
        /// with the "Custom_" prefix.)
        /// </param>
        /// <param name="innerException">
        /// Початковий виняток, що спричинив проблему, якщо він є.
        ///
        /// (The original exception that caused the issue, if any.)
        /// </param>
        /// <returns>
        /// Створений виняток некоректної операції.
        ///
        /// (The created invalid operation exception.)
        /// </returns>
        /// <exception cref="ArgumentException">
        /// Передане повідомлення порожнє або складається
        /// лише з пробільних символів.
        ///
        /// (The supplied message is empty or whitespace-only.)
        /// </exception>
        public static DomainInvalidOperationException PreconditionFailed<TType>(
            string sourceContext,
            string prerequisite,
            OperationType operationType = OperationType.Read,
            string? message = null,
            IReadOnlyDictionary<string, object>? context = null,
            Exception? innerException = null)
        {
            var data = new Dictionary<string, object>()
            {
                ["Layer"] = "Domain",
                ["Type"] = typeof(TType).Name,
                ["Operation"] = operationType.ToString(),
                ["SourceContext"] = sourceContext,
                ["Prerequisite"] = prerequisite
            };

            if (context is not null)
            {
                foreach (var (key, value) in context)
                {
                    data[$"Custom_{key}"] = value;
                }
            }

            var errorMessage = message ?? BuildPreconditionFailedMessage<TType>(sourceContext, prerequisite);

            return new(
                DomainExceptionCodes.DomainInvalidOperation.PreconditionFailed,
                ExceptionType.InvalidOperation,
                errorMessage,
                data,
                innerException
            );
        }

        /// <summary>
        /// Формує опис порушеної передумови з контекстом виклику.
        ///
        /// (Builds a description of a violated precondition and its calling context.)
        /// </summary>
        /// <typeparam name="TType">
        /// Доменний тип, для якого формується результат або діагностика.
        ///
        /// (The domain type for which the result or diagnostics is created.)
        /// </typeparam>
        /// <param name="sourceContext">
        /// Додаткові значення діагностичного контексту.
        ///
        /// (The additional diagnostic context values.)
        /// </param>
        /// <param name="prerequisite">
        /// Опис передумови, яка мала бути виконана.
        ///
        /// (The description of the precondition that should have been met.)
        /// </param>
        /// <returns>
        /// Сформоване діагностичне повідомлення.
        ///
        /// (The generated diagnostic message.)
        /// </returns>
        private static string BuildPreconditionFailedMessage<TType>(string sourceContext, string prerequisite)
        {
            return $"Precondition failed in '{sourceContext}' for type '{typeof(TType).Name}'. " +
                $"Required prerequisite '{prerequisite}' was not satisfied.";
        }
        #endregion
    }
}
