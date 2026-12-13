using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Guard;

namespace Authorization.Domain.Users.Aggregate
{
    public partial class User
    {
        private void EnsureValidOperationTimestamp(DateTimeOffset now)
        {
            DomainGuard.AgainstEarlierThan<User>(
                OperationType.Update,
                (now, nameof(now)),
                (CreatedAt, nameof(CreatedAt))
            );

            if (UpdatedAt is not null)
            {
                DomainGuard.AgainstEarlierThan<User>(
                    OperationType.Update,
                    (now, nameof(now)),
                    (UpdatedAt.Value, nameof(UpdatedAt))
                );
            }

            if (LastLoginAt is not null)
            {
                DomainGuard.AgainstEarlierThan<User>(
                    OperationType.Update,
                    (now, nameof(now)),
                    (LastLoginAt.Value, nameof(LastLoginAt))
                );
            }
        }
    }
}
