using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Exceptions.Interfaces;

namespace Authorization.Application.Common.Exceptions
{
    public sealed class ApplicationExceptionCode : IExceptionCode
    {
        public string Code { get; }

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
