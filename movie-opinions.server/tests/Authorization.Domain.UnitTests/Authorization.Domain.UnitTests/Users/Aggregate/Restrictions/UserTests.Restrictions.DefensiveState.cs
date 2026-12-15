using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.UnitTests.TestSupport;
using Authorization.Domain.Users.Contracts;
using Authorization.Domain.Users.Entities.UsersRestriction;
using Authorization.Domain.Users.Entities.UsersRestriction.ValueObjects.RestrictionRules;
using Authorization.Domain.Users.Entities.UsersRestrictionSession;
using Authorization.Domain.Users.Enums;
using System.Reflection;
using static Authorization.Domain.UnitTests.TestSupport.DomainTestData;

namespace Authorization.Domain.UnitTests.Users.Aggregate.Restrictions
{
    /// <summary>
    /// Навмисно пошкоджений стан перевіряє захисні інваріанти перед виконанням команд.
    /// Такі fixture-стани не видаються за успішні сценарії відновлення.
    ///
    /// (Deliberately corrupted state checks defensive invariants before command execution.
    /// Such fixtures are not presented as successful restoration scenarios.)
    /// </summary>
    public class UserRestrictionDefensiveStateTests
    {
        [Theory]
        [InlineData("MissingSession", false)]
        [InlineData("MismatchedIds", false)]
        [InlineData("MissingSession", true)]
        [InlineData("MissingRestrictions", true)]
        [InlineData("MismatchedIds", true)]
        public void RemoveOrRevoke_InconsistentSessionGraph_ThrowsBeforeFurtherMutation(
            string damage,
            bool wholeSession)
        {
            var user = User();

            var inputs = Enumerable.Range(0, 2).Select(_ => new RestrictionData
            {
                RestrictionType = RestrictionType.ChatMute,
                RestrictionRule = RestrictionRule.Create("Test", 10).Value,
                ImposedBy = "Test"
            }).ToArray();

            Assert.True(user.AddRestrictions(inputs, Time).IsSuccess);

            user = Reload(user);

            var target = user.Restrictions.First();
            var session = Assert.Single(user.RestrictionSessions);

            if (damage == "MissingSession")
            {
                var list = (List<UserRestrictionSession>)user.GetType()
                    .GetField("_restrictionSessions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(user)!;
                list.Clear();
            }
            else if (damage == "MissingRestrictions")
            {
                var list = (List<UserRestriction>)user.GetType()
                    .GetField("_restrictions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(user)!;
                list.Clear();
            }
            else
            {
                session.RemoveRestrictions(new[] { target }, Time.AddMinutes(1));
            }
            var before = new UserSnapshot(user);

            Assert.Throws<DomainInvariantViolationException>(
                () => wholeSession
                    ? user.RevokeRestrictionSession(RestrictionType.ChatMute, Time.AddMinutes(1))
                    : user.RemoveRestrictions(new[] { target.Id }, Time.AddMinutes(1))
            );

            before.AssertUnchanged(user);
        }
    }
}
