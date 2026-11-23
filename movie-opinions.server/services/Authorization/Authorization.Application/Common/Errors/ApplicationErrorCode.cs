using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Exceptions.Enums;

namespace Authorization.Application.Common.Errors
{
    /// <summary>
    /// Представляє незмінний типізований код очікуваної помилки Application.
    ///
    /// (Represents an immutable typed code for an expected application error.)
    /// </summary>
    public sealed class ApplicationErrorCode : IErrorCode
    {
        /// <inheritdoc/>
        public string Value { get; }

        /// <summary>
        /// Ініціалізує код непорожнім рядком без нормалізації значення.
        ///
        /// (Initializes the code with a non-blank string without normalizing its value.)
        /// </summary>
        /// <param name="value">
        /// Непорожнє рядкове значення коду.
        ///
        /// (The non-blank code string.)
        /// </param>
        /// <exception cref="ApplicationDataInconsistencyException">
        /// Значення відсутнє, порожнє або складається лише з пробільних символів.
        ///
        /// (The value is null, empty, or whitespace-only.)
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
