using Authorization.Application.Services.AccessServices.Models.Interfaces;
using Authorization.Domain.Common.Models;

namespace Authorization.Application.Services.AccessServices.Models
{
    public sealed class DeletedUserDetails<TId> : IUserAccessDetails<TId>
    {
        public TId UserId { get; }

        public DateTimeOffset RestoreUntil { get; }

        internal DeletedUserDetails(TId userId, DateTimeOffset restoreUntil)
        {
            UserId = userId;
            RestoreUntil = restoreUntil;
        }
    }

    public static class DeletedUserDetails
    {
        public static DeletedUserDetails<TId> Create<TId>(
            StronglyTypedId<TId> aggregateId,
            DateTimeOffset restoreUntil)
        {
            return new(aggregateId.Value, restoreUntil);
        }
    }
}
