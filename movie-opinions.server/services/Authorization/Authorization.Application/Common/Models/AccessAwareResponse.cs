using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Application.Services.AccessServices.Models.Interfaces;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Exceptions.Enums;

namespace Authorization.Application.Common.Models
{
    public abstract class AccessAwareResponse<TId, TSuccess>
    {
        private AccessAwareResponse() { }

        public sealed class SuccessResponse : AccessAwareResponse<TId, TSuccess>
        {
            public TSuccess Details { get; }

            internal SuccessResponse(TSuccess details)
            {
                if (details is null)
                {
                    throw ApplicationDataInconsistencyException.Empty<SuccessResponse>(
                        nameof(details),
                        OperationType.Create
                    );
                }

                Details = details;
            }
        }

        public sealed class DeniedResponse : AccessAwareResponse<TId, TSuccess>
        {
            public IReadOnlyCollection<Error> Errors { get; }

            public IAccessDetails<TId> Details { get; }

            internal DeniedResponse(IReadOnlyCollection<Error> errors, IAccessDetails<TId> details)
            {
                if (errors is null || errors.Count == 0)
                {
                    throw ApplicationDataInconsistencyException.Empty<DeniedResponse>(
                        nameof(errors),
                        OperationType.Create
                    );
                }

                if (errors.Any(error => error is null))
                {
                    throw ApplicationDataInconsistencyException.Empty<DeniedResponse>(
                        nameof(errors),
                        OperationType.Create,
                        "The error collection contains a null entry."
                    );
                }

                if (details is null)
                {
                    throw ApplicationDataInconsistencyException.Empty<DeniedResponse>(
                        nameof(details),
                        OperationType.Create
                    );
                }

                Errors = Array.AsReadOnly(errors.ToArray());
                Details = details;
            }
        }

        public static AccessAwareResponse<TId, TSuccess> Success(TSuccess success)
            => new SuccessResponse(success);

        public static AccessAwareResponse<TId, TSuccess> Denied(
            IReadOnlyCollection<Error> errors,
            IAccessDetails<TId> details)
            => new DeniedResponse(errors, details);
    }
}
