using Authorization.Domain.Common.Models;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects;
using Authorization.Domain.Users.ValueObjects;

namespace Authorization.Domain.Users.DomainEvents.ResetPassword
{
    public sealed class UserResetPasswordConfirmedEvent : DomainEvent
    {
        public UserId UserId { get; }

        public UserPasswordResetId UserPasswordResetId { get; }

        public Login Login { get; }

        public UserResetPasswordConfirmedEvent(
            UserId userId,
            UserPasswordResetId userPasswordResetId,
            Login login,
            DateTimeOffset occurredOn)
            : base(occurredOn)
        {
            UserId = userId;
            UserPasswordResetId = userPasswordResetId;
            Login = login;
        }
    }
}
