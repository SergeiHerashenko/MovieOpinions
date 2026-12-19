using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Domain.Common.Errors.Interfaces;
using Authorization.Domain.Common.Exceptions.Enums;

namespace Authorization.Application.Common.Errors
{
    /// <summary>
    /// Представляє типізований код очікуваної помилки прикладного шару.
    ///
    /// (Represents a typed expected application-layer error code.)
    /// </summary>
    public sealed class ApplicationErrorCode : IErrorCode
    {
        /// <inheritdoc/>
        public string Value { get; }

        /// <summary>
        /// Створює код помилки з непорожнього рядкового значення.
        ///
        /// (Creates an error code from a non-blank string.)
        /// </summary>
        /// <param name="value">
        /// Текстове значення коду помилки.
        ///
        /// (The textual error-code value.)
        /// </param>
        /// <exception cref="ApplicationDataInconsistencyException">
        /// Значення коду відсутнє або складається лише з пробільних символів.
        ///
        /// (The code is missing or whitespace-only.)
        /// </exception>
        internal ApplicationErrorCode(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw ApplicationDataInconsistencyException.Empty<ApplicationErrorCode>(
                    nameof(value),
                    OperationType.Create
                );
            }

            Value = value;
        }
    }
}
