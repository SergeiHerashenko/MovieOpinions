using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Application.Services.AccessServices.Models.Interfaces;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Results;

namespace Authorization.Application.Services.AccessServices.Models
{
    public sealed class AccessCheckResult<TId>
    {
        public Result OperationResult { get; }

        public IAccessDetails<TId> Details { get; }

        private AccessCheckResult(Result operationResult, IAccessDetails<TId> details)
        {
            if (operationResult is null)
            {
                throw ApplicationDataInconsistencyException.Empty<AccessCheckResult<TId>>(
                    nameof(operationResult),
                    OperationType.Create
                );
            }

            if (details is null)
            {
                throw ApplicationDataInconsistencyException.Empty<AccessCheckResult<TId>>(
                    nameof(details),
                    OperationType.Create
                );
            }

            OperationResult = operationResult;
            Details = details;
        }

        public static AccessCheckResult<TId> Allowed()
            => new(Result.Success(), NoAccessDetails<TId>.Instance);

        public static AccessCheckResult<TId> Denied(Error error)
            => new(Result.Failure(error), NoAccessDetails<TId>.Instance);

        public static AccessCheckResult<TId> Denied(Error error, IAccessDetails<TId> details)
            => new(Result.Failure(error), details);

        public static AccessCheckResult<TId> Denied(IEnumerable<Error> errors)
            => new(Result.Failure(errors), NoAccessDetails<TId>.Instance);

        public static AccessCheckResult<TId> Denied(IEnumerable<Error> errors, IAccessDetails<TId> details)
            => new(Result.Failure(errors), details);
    }
}
