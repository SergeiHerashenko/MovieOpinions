using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Exceptions.Interfaces;

namespace Authorization.Application.Common.Exceptions
{
    /// <summary>
    /// Представляє типізований код внутрішнього винятку прикладного шару.
    ///
    /// (Represents a typed internal application-layer exception code.)
    /// </summary>
    public sealed class ApplicationExceptionCode : IExceptionCode
    {
        /// <summary>
        /// Текстове значення коду винятку.
        ///
        /// (The textual exception-code value.)
        /// </summary>
        public string Code { get; }

        /// <summary>
        /// Створює код винятку з непорожнього рядка.
        ///
        /// (Creates an exception code from a non-blank string.)
        /// </summary>
        /// <param name="code">
        /// Текстовий код винятку.
        ///
        /// (The textual exception code.)
        /// </param>
        /// <exception cref="ApplicationDataInconsistencyException">
        /// Код відсутній або складається лише з пробільних символів.
        ///
        /// (The code is missing or whitespace-only.)
        /// </exception>
        internal ApplicationExceptionCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                throw ApplicationDataInconsistencyException.Empty<ApplicationExceptionCode>(
                    nameof(code),
                    OperationType.Create
                );
            }

            Code = code;
        }
    }
}
