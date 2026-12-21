using Authorization.Application.Services.AccessServices.Models.Interfaces;
using Authorization.Domain.Common.Models;

namespace Authorization.Application.Services.AccessServices.Models
{
    public sealed class PermanentlyDeletedUserDetails<TId> : IUserAccessDetails<TId>
    {
        public TId UserId { get; }

        internal PermanentlyDeletedUserDetails(TId userId)
        {
            UserId = userId;
        }
    }

    public static class PermanentlyDeletedUserDetails
    {
        public static PermanentlyDeletedUserDetails<TId> Create<TId>(StronglyTypedId<TId> aggregateId)
        {
            return new(aggregateId.Value);
        }
    }
}
