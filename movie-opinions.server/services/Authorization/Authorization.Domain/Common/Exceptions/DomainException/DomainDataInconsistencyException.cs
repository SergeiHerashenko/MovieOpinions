using Authorization.Domain.Common.Exceptions.Enums;

namespace Authorization.Domain.Common.Exceptions.DomainException
{
    /// <summary>
    /// Виняток, що виникає при порушенні консистентності даних у доменному шарі.
    ///
    /// (Exception that occurs when data consistency is violated in the domain layer.)
    /// </summary>
    public sealed class DomainDataInconsistencyException : BaseException<DomainExceptionCode>
    {
        /// <summary>
        /// Ініціалізує внутрішній виняток, передаючи типізований код,
        /// категорію, повідомлення, контекст і початковий виняток
        /// базовому конструктору.
        ///
        /// (Initializes an internal exception by passing the typed code,
        /// category, message, context, and original exception
        /// to the base constructor.)
        /// </summary>
        /// <param name="exceptionCode">
        /// Типізований діагностичний код винятку.
        ///
        /// (Strongly typed diagnostic exception code.)
        /// </param>
        /// <param name="exceptionType">
        /// Семантична категорія винятку.
        ///
        /// (Semantic exception category.)
        /// </param>
        /// <param name="message">
        /// Непорожнє внутрішнє діагностичне повідомлення.
        ///
        /// (Non-blank internal diagnostic message.)
        /// </param>
        /// <param name="context">
        /// Підготовлений діагностичний контекст.
        ///
        /// (Prepared diagnostic context.)
        /// </param>
        /// <param name="innerException">
        /// Початковий виняток, що спричинив поточний, або null.
        ///
        /// (Original exception that caused the current exception, or null.)
        /// </param>
        private DomainDataInconsistencyException(
            DomainExceptionCode exceptionCode,
            ExceptionType exceptionType,
            string message,
            IReadOnlyDictionary<string, object> context,
            Exception? innerException = null)
            : base(exceptionCode, exceptionType, message, context, innerException) { }

        #region Helpers
        /// <summary>
        /// Формує діагностичний контекст типу, поля й операції
        /// та додає додаткові значення з префіксом Custom_.
        ///
        /// (Builds the diagnostic context for the type, field, and operation
        /// and adds extra values with the Custom_ prefix.)
        /// </summary>
        /// <typeparam name="TType">
        /// Доменний тип, для якого формується результат або діагностика.
        ///
        /// (The domain type for which the result or diagnostics is created.)
        /// </typeparam>
        /// <param name="fieldName">
        /// Назва поля, значення або колбека для діагностики.
        ///
        /// (The field, value, or callback name used in diagnostics.)
        /// </param>
        /// <param name="operationType">
        /// Тип доменної операції для діагностики.
        ///
        /// (The domain operation type used in diagnostics.)
        /// </param>
        /// <param name="context">
        /// Додаткові значення діагностичного контексту.
        ///
        /// (The additional diagnostic context values.)
        /// </param>
        /// <returns>
        /// Словник діагностичних даних із контекстом доменного типу й операції.
        ///
        /// (The diagnostic data dictionary containing the domain type and operation
        /// context.)
        /// </returns>
        private static Dictionary<string, object> BuildContext<TType>(
            string fieldName,
            OperationType operationType = OperationType.Restore,
            IReadOnlyDictionary<string, object>? context = null)
        {
            var data = new Dictionary<string, object>()
            {
                ["Layer"] = "Domain",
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
        /// Створює виняток, коли в доменному об’єкті виявлено порожнє обов’язкове поле.
        ///
        /// (Creates an exception when an empty required field is found in a domain object.)
        /// </summary>
        /// <typeparam name="TType">
        /// Тип доменного об’єкта, в якому виявлено проблему.
        ///
        /// (The type of the domain object in which the issue was detected.)
        /// </typeparam>
        /// <param name="fieldName">
        /// Назва поля, з яким пов’язана проблема.
        ///
        /// (The name of the field associated with the issue.)
        /// </param>
        /// <param name="operationType">
        /// Операція, під час якої виявлено проблему.
        /// За замовчуванням — Restore.
        ///
        /// (The operation during which the issue was detected.
        /// Defaults to Restore.)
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
        /// Створений виняток неузгодженості доменних даних.
        ///
        /// (The created domain data inconsistency exception.)
        /// </returns>
        /// <exception cref="ArgumentException">
        /// Передане повідомлення порожнє або складається
        /// лише з пробільних символів.
        ///
        /// (The supplied message is empty or whitespace-only.)
        /// </exception>
        public static DomainDataInconsistencyException Empty<TType>(
            string fieldName,
            OperationType operationType = OperationType.Restore,
            string? message = null,
            IReadOnlyDictionary<string, object>? context = null,
            Exception? innerException = null)
        {
            var data = BuildContext<TType>(fieldName, operationType, context);

            var errorMessage = message ?? BuildEmptyMessage<TType>(fieldName, operationType);

            return new(
                DomainExceptionCodes.DomainDataInconsistency.EmptyValue,
                ExceptionType.DataInconsistency,
                errorMessage,
                data,
                innerException
            );
        }

        /// <summary>
        /// Формує стандартне повідомлення про порожнє значення
        /// обов’язкового поля доменного об’єкта.
        ///
        /// (Builds the default message describing an empty value
        /// of a required domain object field.)
        /// </summary>
        /// <typeparam name="TType">
        /// Тип доменного об’єкта, в якому виявлено проблему.
        ///
        /// (Type of the domain object in which the issue was detected.)
        /// </typeparam>
        /// <param name="fieldName">
        /// Назва поля, з яким пов’язана помилка.
        ///
        /// (Name of the field associated with the error.)
        /// </param>
        /// <param name="operationType">
        /// Операція, під час якої виявлено проблему.
        ///
        /// (Operation during which the issue was detected.)
        /// </param>
        /// <returns>
        /// Повідомлення з назвою операції, поля та доменного типу.
        ///
        /// (Message containing the operation name, field name, and domain type name.)
        /// </returns>
        private static string BuildEmptyMessage<TType>(string fieldName, OperationType operationType)
        {
            return $"An error occurred during the '{operationType}' operation. The field '{fieldName}' " +
                $"in type '{typeof(TType).Name}' is empty!";
        }
        #endregion

        #region InvalidFieldFormat
        /// <summary>
        /// Створює виняток, коли значення поля доменного об’єкта має невалідний формат.
        ///
        /// (Creates an exception when a domain object field has an invalid format.)
        /// </summary>
        /// <typeparam name="TType">
        /// Тип доменного об’єкта, в якому виявлено проблему.
        ///
        /// (The type of the domain object in which the issue was detected.)
        /// </typeparam>
        /// <param name="fieldName">
        /// Назва поля, з яким пов’язана проблема.
        ///
        /// (The name of the field associated with the issue.)
        /// </param>
        /// <param name="value">
        /// Значення, назва типу якого додається до діагностичного контексту.
        /// Для null записується "null".
        ///
        /// (A value whose type name is added to the diagnostic context.
        /// For null, "null" is recorded.)
        /// </param>
        /// <param name="operationType">
        /// Операція, під час якої виявлено проблему.
        /// За замовчуванням — Restore.
        ///
        /// (The operation during which the issue was detected.
        /// Defaults to Restore.)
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
        /// Створений виняток неузгодженості доменних даних.
        ///
        /// (The created domain data inconsistency exception.)
        /// </returns>
        /// <exception cref="ArgumentException">
        /// Передане повідомлення порожнє або складається
        /// лише з пробільних символів.
        ///
        /// (The supplied message is empty or whitespace-only.)
        /// </exception>
        public static DomainDataInconsistencyException InvalidFieldFormat<TType>(
            string fieldName,
            object? value,
            OperationType operationType = OperationType.Restore,
            string? message = null,
            IReadOnlyDictionary<string, object>? context = null,
            Exception? innerException = null)
        {
            var data = BuildContext<TType>(fieldName, operationType, context);

            data["ValueType"] = value?.GetType().Name ?? "null";

            var errorMessage = message ?? BuildInvalidFieldFormatMessage<TType>(fieldName, operationType);

            return new(
                DomainExceptionCodes.DomainDataInconsistency.InvalidFormat,
                ExceptionType.DataInconsistency,
                errorMessage,
                data,
                innerException
            );
        }

        /// <summary>
        /// Формує стандартне повідомлення про неправильний формат
        /// значення поля доменного об’єкта.
        ///
        /// (Builds the default message describing an invalid format
        /// of a domain object field value.)
        /// </summary>
        /// <typeparam name="TType">
        /// Тип доменного об’єкта, в якому виявлено проблему.
        ///
        /// (Type of the domain object in which the issue was detected.)
        /// </typeparam>
        /// <param name="fieldName">
        /// Назва поля, з яким пов’язана помилка формату.
        ///
        /// (Name of the field associated with the format error.)
        /// </param>
        /// <param name="operationType">
        /// Операція, під час якої виявлено проблему.
        ///
        /// (Operation during which the issue was detected.)
        /// </param>
        /// <returns>
        /// Повідомлення з назвою операції, поля та доменного типу.
        ///
        /// (Message containing the operation name, field name, and domain type name.)
        /// </returns>
        private static string BuildInvalidFieldFormatMessage<TType>(string fieldName, OperationType operationType)
        {
            return $"An error occurred during the '{operationType}' operation. The field '{fieldName}' in " +
                $"type '{typeof(TType).Name}' has an invalid format!";
        }
        #endregion

        #region UnsupportedDiscriminator
        /// <summary>
        /// Створює виняток для випадку, коли отримано непідтримуваний дискримінатор.
        ///
        /// (Creates an exception when an unsupported discriminator is received.)
        /// </summary>
        /// <typeparam name="TType">
        /// Тип доменного об’єкта, в якому виявлено проблему.
        ///
        /// (The type of the domain object in which the issue was detected.)
        /// </typeparam>
        /// <param name="fieldName">
        /// Назва поля, з яким пов’язана проблема.
        ///
        /// (The name of the field associated with the issue.)
        /// </param>
        /// <param name="discriminatorValue">
        /// Непідтримуване значення дискримінатора.
        /// Якщо null, у контексті та стандартному повідомленні
        /// використовується "Unknown".
        ///
        /// (The unsupported discriminator value.
        /// If null, "Unknown" is used in the context and default message.)
        /// </param>
        /// <param name="operationType">
        /// Операція, під час якої виявлено проблему.
        /// За замовчуванням — Restore.
        ///
        /// (The operation during which the issue was detected.
        /// Defaults to Restore.)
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
        /// Створений виняток неузгодженості доменних даних.
        ///
        /// (The created domain data inconsistency exception.)
        /// </returns>
        /// <exception cref="ArgumentException">
        /// Передане повідомлення порожнє або складається
        /// лише з пробільних символів.
        ///
        /// (The supplied message is empty or whitespace-only.)
        /// </exception>
        public static DomainDataInconsistencyException UnsupportedDiscriminator<TType>(
            string fieldName,
            object? discriminatorValue,
            OperationType operationType = OperationType.Restore,
            string? message = null,
            IReadOnlyDictionary<string, object>? context = null,
            Exception? innerException = null)
        {
            var data = BuildContext<TType>(fieldName, operationType, context);

            data["Value"] = discriminatorValue ?? "Unknown";

            var errorMessage = message ?? BuildUnsupportedMessage<TType>(
                discriminatorValue ?? "Unknown",
                operationType
            );

            return new(
                DomainExceptionCodes.DomainDataInconsistency.UnsupportedType,
                ExceptionType.DataInconsistency,
                errorMessage,
                data,
                innerException
            );
        }

        /// <summary>
        /// Формує стандартне повідомлення про непідтримуване
        /// значення дискримінатора для доменного типу.
        ///
        /// (Builds the default message describing an unsupported
        /// discriminator value for a domain type.)
        /// </summary>
        /// <typeparam name="TType">
        /// Тип доменного об’єкта, в якому виявлено проблему.
        ///
        /// (Type of the domain object in which the issue was detected.)
        /// </typeparam>
        /// <param name="discriminatorValue">
        /// Ненульове значення дискримінатора, рядкове представлення
        /// якого включається до повідомлення.
        ///
        /// (Non-null discriminator value whose string representation
        /// is included in the message.)
        /// </param>
        /// <param name="operationType">
        /// Операція, під час якої виявлено проблему.
        ///
        /// (Operation during which the issue was detected.)
        /// </param>
        /// <returns>
        /// Повідомлення з назвою операції, значенням дискримінатора
        /// та назвою доменного типу.
        ///
        /// (Message containing the operation name, discriminator value,
        /// and domain type name.)
        /// </returns>
        private static string BuildUnsupportedMessage<TType>(object discriminatorValue, OperationType operationType)
        {
            return $"An error occurred during the '{operationType}' operation. Unsupported discriminator " +
                $"value '{discriminatorValue.ToString()}' for type '{typeof(TType).Name}'!";
        }
        #endregion

        #region ValueOutOfRange
        /// <summary>
        /// Створює виняток, коли значення поля виходить за допустимий діапазон.
        ///
        /// (Creates an exception when a field value is outside its allowed range.)
        /// </summary>
        /// <typeparam name="TType">
        /// Тип доменного об’єкта, в якому виявлено проблему.
        ///
        /// (The type of the domain object in which the issue was detected.)
        /// </typeparam>
        /// <param name="fieldName">
        /// Назва поля, з яким пов’язана проблема.
        ///
        /// (The name of the field associated with the issue.)
        /// </param>
        /// <param name="value">
        /// Значення, назва типу якого додається до діагностичного контексту.
        /// Для null записується "null".
        ///
        /// (A value whose type name is added to the diagnostic context.
        /// For null, "null" is recorded.)
        /// </param>
        /// <param name="operationType">
        /// Операція, під час якої виявлено проблему.
        /// За замовчуванням — Restore.
        ///
        /// (The operation during which the issue was detected.
        /// Defaults to Restore.)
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
        /// Створений виняток неузгодженості доменних даних.
        ///
        /// (The created domain data inconsistency exception.)
        /// </returns>
        /// <exception cref="ArgumentException">
        /// Передане повідомлення порожнє або складається
        /// лише з пробільних символів.
        ///
        /// (The supplied message is empty or whitespace-only.)
        /// </exception>
        public static DomainDataInconsistencyException ValueOutOfRange<TType>(
            string fieldName,
            object? value = null,
            OperationType operationType = OperationType.Restore,
            string? message = null,
            IReadOnlyDictionary<string, object>? context = null,
            Exception? innerException = null)
        {
            var data = BuildContext<TType>(fieldName, operationType, context);

            data["ValueType"] = value?.GetType().Name ?? "null";

            var errorMessage = message ?? BuildValueOutOfRangeMessage<TType>(fieldName, operationType);

            return new(
                DomainExceptionCodes.DomainDataInconsistency.OutOfRange,
                ExceptionType.DataInconsistency,
                errorMessage,
                data,
                innerException
            );
        }

        /// <summary>
        /// Формує стандартне повідомлення про вихід значення поля
        /// доменного об’єкта за допустимі межі.
        ///
        /// (Builds the default message describing a domain object field value
        /// outside the permitted range.)
        /// </summary>
        /// <typeparam name="TType">
        /// Тип доменного об’єкта, в якому виявлено проблему.
        ///
        /// (Type of the domain object in which the issue was detected.)
        /// </typeparam>
        /// <param name="fieldName">
        /// Назва поля, значення якого виходить за допустимі межі.
        ///
        /// (Name of the field whose value is outside the permitted range.)
        /// </param>
        /// <param name="operationType">
        /// Операція, під час якої виявлено проблему.
        ///
        /// (Operation during which the issue was detected.)
        /// </param>
        /// <returns>
        /// Повідомлення з назвою операції, поля та доменного типу.
        ///
        /// (Message containing the operation name, field name, and domain type name.)
        /// </returns>
        private static string BuildValueOutOfRangeMessage<TType>(string fieldName, OperationType operationType)
        {
            return $"An error occurred during the '{operationType}' operation. The field '{fieldName}' " +
                $"in type '{typeof(TType).Name}' has a value outside the allowed range!";
        }
        #endregion
    }
}
