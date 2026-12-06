using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Exceptions.Interfaces;

namespace Authorization.Domain.Common.Exceptions
{
    public sealed class DomainExceptionCode : IExceptionCode
    {
        public string Code { get; }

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
