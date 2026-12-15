using Authorization.Domain.UnitTests.TestSupport;
using Authorization.Domain.Users.AggregateChanges.SessionRestriction;

namespace Authorization.Domain.UnitTests.Users.AggregateChanges.SessionRestriction
{
    /// <summary>
    /// Перевіряє дані повідомлення та збереження часу операції.
    ///
    /// (Checks the message payload and preservation of the operation timestamp.)
    /// </summary>
    public class UserRestrictionSessionUpdatedTests
    {
        [Theory]
        [InlineData(-5)]
        [InlineData(0)]
        [InlineData(2)]
        public void Constructor_ValidPayload_PreservesEveryArgumentAndTimestampOffset(int offset)
        {
            var data = new EventTestData();
            var occurredOn = DomainTestData.Time.AddMinutes(5).ToOffset(TimeSpan.FromHours(offset));
            var argument0 = data.Session;
            var argument1 = occurredOn;

            var message = new UserRestrictionSessionUpdated(argument0, argument1);

            Assert.Same(argument0, message.UserRestrictionSession);
            Assert.Equal(occurredOn, message.OccurredOn);
            Assert.Equal(occurredOn.Offset, message.OccurredOn.Offset);
        }
    }
}
