using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Domain.Common.Errors.Interfaces;
using Authorization.Domain.Common.Exceptions.Enums;

namespace Authorization.Application.Common.Errors
{
    public sealed class ApplicationErrorCode : IErrorCode
    {
        /// <inheritdoc/>
        public string Value { get; }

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
