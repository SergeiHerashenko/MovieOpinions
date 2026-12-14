using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Common.ValueObjects.PasswordUser;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.Users.Entities.UsersDeletion;
using Authorization.Domain.Users.Entities.UsersDeletion.ValueObjects.DeletionReasons;
using Authorization.Domain.Users.Entities.UsersPasswordReset;
using Authorization.Domain.Users.Entities.UsersPendingAction;
using Authorization.Domain.Users.Entities.UsersPendingAction.Actions;
using Authorization.Domain.Users.Entities.UsersRestriction;
using Authorization.Domain.Users.Entities.UsersRestriction.ValueObjects.RestrictionRules;
using Authorization.Domain.Users.Entities.UsersRestrictionSession;
using Authorization.Domain.Users.Enums;
using Authorization.Domain.UsersPendingRegistration;

namespace Authorization.Domain.UnitTests.TestSupport
{
    /// <summary>
    /// Надає різні коректні значення для незалежної перевірки полів повідомлень.
    ///
    /// (Provides distinct valid values for independent message payload assertions.)
    /// </summary>
    internal sealed class EventTestData
    {
        internal User User { get; }
        internal Login PreviousLogin { get; }
        internal Login CurrentLogin { get; }
        internal Login RequestedLogin { get; }
        internal Password Password { get; }
        internal UserDeletion Deletion { get; }
        internal UserPendingAction PendingAction { get; }
        internal UserPasswordReset PasswordReset { get; }
        internal UserPendingRegistration Registration { get; }
        internal UserRestriction Restriction { get; }
        internal UserRestrictionSession Session { get; }
        internal IReadOnlyCollection<UserRestriction> Restrictions { get; }
        internal IReadOnlyCollection<(RestrictionRule Rule, string? Reason)> Descriptions { get; }

        internal EventTestData()
        {
            var time = DomainTestData.Time;
            User = DomainTestData.User();
            PreviousLogin = DomainTestData.Login("previous@example.com");
            CurrentLogin = DomainTestData.Login("current@example.com");
            RequestedLogin = DomainTestData.Login("requested@example.com");
            Password = DomainTestData.Password(DomainTestData.NewPlain);
            Deletion = UserDeletion.Create(User.Id, User.Login, time, DeletionReason.Create("Test").Value);
            PendingAction = UserPendingAction.Create(User.Id, ChangeLoginAction.Create(RequestedLogin), time);
            PasswordReset = UserPasswordReset.Create(User.Id, time);
            Registration = UserPendingRegistration.Create(User.Login, Password, time);
            Restriction = UserRestriction.Create(User.Id, RestrictionType.ChatMute,
                RestrictionRule.Create("Test", 60).Value, "Test", null, time);
            Restrictions = new[] { Restriction };
            Descriptions = new[] { (Restriction.RestrictionRule, (string?)"Reason") };
            Session = UserRestrictionSession.Create(User.Id, Restrictions, time);
        }
    }
}
