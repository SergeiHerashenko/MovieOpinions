using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Exceptions.Interfaces;
using System.Collections.ObjectModel;

namespace Authorization.Domain.Common.Exceptions
{
    /// <summary>
    /// Базовий клас структурованих внутрішніх винятків
    /// із типізованим діагностичним кодом.
    ///
    /// Зберігає код, категорію, повідомлення, діагностичний контекст
    /// та початковий виняток, якщо він переданий.
    ///
    /// (Base class for structured internal exceptions
    /// with a strongly typed diagnostic code.
    ///
    /// Stores the code, category, message, diagnostic context,
    /// and the original exception when supplied.)
    /// </summary>
    /// <typeparam name="TExceptionCode">
    /// Тип діагностичного коду, що реалізує IExceptionCode.
    ///
    /// (Diagnostic code type implementing IExceptionCode.)
    /// </typeparam>
    public abstract class BaseException<TExceptionCode> : Exception
        where TExceptionCode : IExceptionCode
    {
        #region Properties
        /// <summary>
        /// Типізований діагностичний код винятку.
        ///
        /// (Strongly typed diagnostic exception code.)
        /// </summary>
        public TExceptionCode ExceptionCode { get; }

        /// <summary>
        /// Семантична категорія винятку для централізованої обробки.
        ///
        /// (Semantic exception category for centralized handling.)
        /// </summary>
        public ExceptionType ExceptionType { get; }

        /// <summary>
        /// Діагностичний контекст, скопійований під час створення винятку.
        ///
        /// (Diagnostic context copied when the exception is created.)
        /// </summary>
        /// <remarks>
        /// Склад словника захищений від зовнішніх змін.
        /// Об’єкти, що зберігаються як значення, глибоко не копіюються.
        ///
        /// (The dictionary contents are protected against external modification.
        /// Objects stored as values are not deep-copied.)
        /// </remarks>
        public IReadOnlyDictionary<string, object> Context { get; }
        #endregion

        /// <summary>
        /// Перевіряє аргументи та ініціалізує структурований внутрішній виняток.
        ///
        /// (Validates the arguments and initializes a structured internal exception.)
        /// </summary>
        /// <param name="exceptionCode">
        /// Типізований код із непорожнім рядковим представленням.
        ///
        /// (Strongly typed code with a non-blank string representation.)
        /// </param>
        /// <param name="exceptionType">
        /// Визначене значення категорії винятку.
        ///
        /// (Defined exception category value.)
        /// </param>
        /// <param name="message">
        /// Непорожній внутрішній опис для діагностики.
        ///
        /// (Non-blank internal diagnostic description.)
        /// </param>
        /// <param name="context">
        /// Додатковий діагностичний контекст для копіювання.
        /// Якщо передано null, створюється порожній контекст.
        ///
        /// (Additional diagnostic context to copy.
        /// An empty context is created when null is supplied.)
        /// </param>
        /// <param name="innerException">
        /// Початковий виняток, що спричинив поточний, або null.
        ///
        /// (Original exception that caused the current exception, or null.)
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Код винятку або повідомлення дорівнює null.
        ///
        /// (The exception code or message is null.)
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Рядкове представлення коду відсутнє, порожнє
        /// чи складається лише з пробілів, або повідомлення порожнє
        /// чи складається лише з пробілів.
        ///
        /// (The code's string representation is null, empty,
        /// or whitespace-only, or the message is empty or whitespace-only.)
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Категорія не є визначеним значенням ExceptionType.
        ///
        /// (The category is not a defined ExceptionType value.)
        /// </exception>
        protected BaseException(
            TExceptionCode exceptionCode,
            ExceptionType exceptionType,
            string message,
            IReadOnlyDictionary<string, object>? context = null,
            Exception? innerException = null)
            : base(message, innerException)
        {
            ArgumentNullException.ThrowIfNull(exceptionCode);

            if (string.IsNullOrWhiteSpace(exceptionCode.Code))
            {
                throw new ArgumentException(
                    "The exception code must contain a non-blank value.",
                    nameof(exceptionCode)
                );
            }

            if (!Enum.IsDefined(exceptionType))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(exceptionType),
                    exceptionType,
                    "The exception category must be a defined ExceptionType value."
                );
            }

            ArgumentException.ThrowIfNullOrWhiteSpace(message);

            ExceptionCode = exceptionCode;
            ExceptionType = exceptionType;

            var contextSnapshot = context is null
                ? new Dictionary<string, object>()
                : new Dictionary<string, object>(context);

            Context = new ReadOnlyDictionary<string, object>(contextSnapshot);
        }
    }
}
