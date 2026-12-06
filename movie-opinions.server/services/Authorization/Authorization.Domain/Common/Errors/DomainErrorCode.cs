using Authorization.Domain.Common.Errors.Interfaces;
using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;

namespace Authorization.Domain.Common.Errors
{
    /// <summary>
    /// Представляє незмінний типізований код очікуваної доменної помилки.
    ///
    /// (Represents an immutable, typed code of an expected domain failure.)
    /// </summary>
    public sealed class DomainErrorCode : IErrorCode
    {
        /// <inheritdoc/>
        public string Value { get; }

        /// <summary>
        /// Ініціалізує код значенням із доменного каталогу
        /// без нормалізації.
        ///
        /// (Initializes the code with a value from the domain catalog
        /// without normalization.)
        /// </summary>
        /// <param name="value">
        /// Рядкове значення доменного коду помилки.
        ///
        /// (The string value of the domain error code.)
        /// </param>
        internal DomainErrorCode(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw DomainDataInconsistencyException.Empty<DomainErrorCode>(
                    nameof(value),
                    OperationType.Create
                );
            }

            Value = value;
        }
    }
}
