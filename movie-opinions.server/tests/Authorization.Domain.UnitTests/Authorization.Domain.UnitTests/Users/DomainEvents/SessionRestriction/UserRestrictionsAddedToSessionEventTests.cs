using Authorization.Domain.UnitTests.TestSupport;
using Authorization.Domain.Users.DomainEvents.SessionRestriction;

namespace Authorization.Domain.UnitTests.Users.DomainEvents.SessionRestriction
{
    /// <summary>
    /// Перевіряє дані повідомлення та збереження часу операції.
    ///
    /// (Checks the message payload and preservation of the operation timestamp.)
    /// </summary>
    public class UserRestrictionsAddedToSessionEventTests
    {
        [Theory]
        [InlineData(-5)]
        [InlineData(0)]
        [InlineData(2)]
        public void Constructor_ValidPayload_PreservesEveryArgumentAndTimestampOffset(int offset)
        {
            var data = new EventTestData();
            var occurredOn = DomainTestData.Time.AddMinutes(5).ToOffset(TimeSpan.FromHours(offset));
            var argument0 = data.Session.Id;
            var argument1 = data.User.Login;
            var argument2 = data.Descriptions;
            var argument3 = Domain.Users.Enums.RestrictionType.ChatMute;
            var argument4 = data.Session.TotalBlockedMinutes;
            var argument5 = occurredOn;

            var message = new UserRestrictionsAddedToSessionEvent(
                argument0,
                argument1,
                argument2,
                argument3,
                argument4,
                argument5
            );

            Assert.Same(argument0, message.UserRestrictionSessionId);
            Assert.Same(argument1, message.Login);
            Assert.Same(argument2, message.RestrictionDescriptions);
            Assert.Equal(argument3, message.RestrictionType);
            Assert.Equal(argument4, message.TotalBlockedMinutes);
            Assert.Equal(occurredOn, message.OccurredOn);
            Assert.Equal(occurredOn.Offset, message.OccurredOn.Offset);
        }
    }
}
