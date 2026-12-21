using Authorization.Application.Services.AccessServices.Models.Interfaces;
using Authorization.Domain.Common.Errors;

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
                Details = details;
            }
        }

        public sealed class DeniedResponse : AccessAwareResponse<TId, TSuccess>
        {
            public IReadOnlyCollection<Error> Errors { get; }

            public IAccessDetails<TId> Details { get; }

            internal DeniedResponse(IReadOnlyCollection<Error> errors, IAccessDetails<TId> details)
            {
                Errors = errors;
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
