using Authorization.Domain.Common.Models;
using Authorization.Domain.Users.Entities.UsersPasswordReset;

namespace Authorization.Domain.Users.AggregateChanges.ResetPassword
{
    public sealed class UserPasswordResetCreated : AggregateChange
    {
        public UserPasswordReset UserPasswordReset { get; }

        public UserPasswordResetCreated(UserPasswordReset userPasswordReset, DateTimeOffset occurredOn)
            : base(occurredOn)
        {
            UserPasswordReset = userPasswordReset;
        }
    }
}
