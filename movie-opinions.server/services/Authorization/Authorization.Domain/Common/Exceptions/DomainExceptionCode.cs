using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Exceptions.Interfaces;

namespace Authorization.Domain.Common.Exceptions
{
    /// <summary>
    /// Типізований незмінний діагностичний код внутрішнього винятку.
    ///
    /// (An immutable typed diagnostic code for an internal exception.)
    /// </summary>
    public sealed class DomainExceptionCode : IExceptionCode
    {
        /// <summary>
        /// Рядкове значення коду винятку.
        ///
        /// (The string value of the exception code.)
        /// </summary>
        public string Code { get; }

        /// <summary>
        /// Перевіряє наявність рядкового коду й зберігає його без нормалізації.
        ///
        /// (Checks that a string code is present and stores it without normalization.)
        /// </summary>
        /// <param name="code">
        /// Код винятку.
        ///
        /// (The exception code.)
        /// </param>
        /// <exception cref="DomainDataInconsistencyException">
        /// Код відсутній, порожній або складається лише з пробільних символів.
        ///
        /// (The code is null, empty, or whitespace-only.)
        /// </exception>
        internal DomainExceptionCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                throw DomainDataInconsistencyException.Empty<DomainExceptionCode>(
                    nameof(code),
                    OperationType.Create
                );
            }

            Code = code;
        }
    }
}
