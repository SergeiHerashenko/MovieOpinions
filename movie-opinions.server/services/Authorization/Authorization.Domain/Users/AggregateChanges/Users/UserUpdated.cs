using Authorization.Domain.Common.Models;
using Authorization.Domain.Users.Aggregate;

namespace Authorization.Domain.Users.AggregateChanges.Users
{
    public sealed class UserUpdated : AggregateChange
    {
        public User User { get; }

        public UserUpdated(User user, DateTimeOffset occurredOn)
            : base(occurredOn)
        {
            User = user;
        }
    }
}
