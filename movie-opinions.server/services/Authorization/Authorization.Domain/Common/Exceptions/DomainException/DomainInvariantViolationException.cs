using Authorization.Domain.Common.Exceptions.Enums;

namespace Authorization.Domain.Common.Exceptions.DomainException
{
    /// <summary>
    /// Внутрішній виняток, що описує порушення інваріанта
    /// доменного об’єкта та зберігає діагностичні дані його стану.
    ///
    /// (Internal exception describing a domain object invariant violation
    /// and storing diagnostic information about its state.)
    /// </summary>
    public sealed class DomainInvariantViolationException : BaseException<DomainExceptionCode>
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
        private DomainInvariantViolationException(
            DomainExceptionCode exceptionCode,
            ExceptionType exceptionType,
            string message,
            IReadOnlyDictionary<string, object> context,
            Exception? innerException = null)
            : base(exceptionCode, exceptionType, message, context, innerException) { }

        #region BrokenState
        /// <summary>
        /// Створює виняток, що описує порушення інваріанта доменного об’єкта.
        ///
        /// (Creates an exception describing a domain invariant violation.)
        /// </summary>
        /// <typeparam name="TType">
        /// Тип доменного об’єкта, інваріант якого порушено.
        ///
        /// (The type of the domain object whose invariant was violated.)
        /// </typeparam>
        /// <param name="ruleDescription">
        /// Опис порушеного інваріанта.
        ///
        /// (A description of the violated invariant.)
        /// </param>
        /// <param name="stateContext">
        /// Ненульовий словник діагностичних даних стану.
        /// Ключі додаються до контексту з префіксом "State_".
        /// Окремі значення null замінюються рядком "null".
        ///
        /// (Non-null dictionary of diagnostic state data.
        /// Keys are added to the context with the "State_" prefix.
        /// Individual null values are replaced with the string "null".)
        /// </param>
        /// <param name="operationType">
        /// Операція, під час якої виявлено порушення.
        /// За замовчуванням — Restore.
        ///
        /// (The operation during which the violation was detected.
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
        /// <param name="innerException">
        /// Початковий виняток, що спричинив проблему, якщо він є.
        ///
        /// (The original exception that caused the issue, if any.)
        /// </param>
        /// <returns>
        /// Створений виняток порушення доменного інваріанта.
        ///
        /// (The created domain invariant violation exception.)
        /// </returns>
        /// <exception cref="ArgumentException">
        /// Передане повідомлення порожнє або складається
        /// лише з пробільних символів.
        ///
        /// (The supplied message is empty or whitespace-only.)
        /// </exception>
        public static DomainInvariantViolationException BrokenState<TType>(
            string ruleDescription,
            IReadOnlyDictionary<string, object?> stateContext,
            OperationType operationType = OperationType.Restore,
            string? message = null,
            Exception? innerException = null)
        {
            var data = new Dictionary<string, object>()
            {
                ["Layer"] = "Domain",
                ["Type"] = typeof(TType).Name,
                ["Operation"] = operationType.ToString(),
                ["Rule"] = ruleDescription
            };

            foreach (var (key, value) in stateContext)
            {
                data[$"State_{key}"] = value ?? "null";
            }

            var errorMessage = message ?? BuildBrokenStateMessage<TType>(ruleDescription);

            return new(
                DomainExceptionCodes.DomainInvariantViolation.InvalidState,
                ExceptionType.InvariantViolation,
                errorMessage,
                data,
                innerException
            );
        }

        /// <summary>
        /// Формує стандартне повідомлення з назвою доменного типу
        /// та описом порушеного інваріанта.
        ///
        /// (Builds the default message containing the domain type name
        /// and the description of the violated invariant.)
        /// </summary>
        /// <typeparam name="TEntity">
        /// Тип доменного об’єкта, інваріант якого порушено.
        ///
        /// (Type of the domain object whose invariant was violated.)
        /// </typeparam>
        /// <param name="ruleDescription">
        /// Опис порушеного інваріанта.
        ///
        /// (Description of the violated invariant.)
        /// </param>
        /// <returns>
        /// Сформоване діагностичне повідомлення.
        ///
        /// (Generated diagnostic message.)
        /// </returns>
        private static string BuildBrokenStateMessage<TEntity>(string ruleDescription)
        {
            return $"Critical invariant violation in type '{typeof(TEntity).Name}'. Broken rule: {ruleDescription}.";
        }
        #endregion
    }
}
