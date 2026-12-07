using Authorization.Domain.Common.Models;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Users.ValueObjects;

namespace Authorization.Domain.Users.DomainEvents.ResetPassword
{
    public sealed class UserResetPasswordRequestEvent : DomainEvent
    {
        public UserId UserId { get; }

        public Login Login { get; }

        public UserResetPasswordRequestEvent(UserId userId, Login login, DateTimeOffset occurredOn)
            : base(occurredOn)
        {
            UserId = userId;
            Login = login;
        }
    }
}
