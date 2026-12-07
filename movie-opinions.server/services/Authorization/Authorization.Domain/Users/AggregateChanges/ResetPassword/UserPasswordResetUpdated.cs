using Authorization.Domain.Common.Models;
using Authorization.Domain.Users.Entities.UsersPasswordReset;

namespace Authorization.Domain.Users.AggregateChanges.ResetPassword
{
    public sealed class UserPasswordResetUpdated : AggregateChange
    {
        public UserPasswordReset UserPasswordReset { get; }

        public UserPasswordResetUpdated(UserPasswordReset userPasswordReset, DateTimeOffset occurredOn)
            : base(occurredOn)
        {
            UserPasswordReset = userPasswordReset;
        }
    }
}
