using Authorization.Domain.UnitTests.TestSupport;
using Authorization.Domain.Users.AggregateChanges.Action;

namespace Authorization.Domain.UnitTests.Users.AggregateChanges.Action
{
    /// <summary>
    /// Перевіряє дані повідомлення та збереження часу операції.
    ///
    /// (Checks the message payload and preservation of the operation timestamp.)
    /// </summary>
    public class UserPendingActionCreatedTests
    {
        [Theory]
        [InlineData(-5)]
        [InlineData(0)]
        [InlineData(2)]
        public void Constructor_ValidPayload_PreservesEveryArgumentAndTimestampOffset(int offset)
        {
            var data = new EventTestData();
            var occurredOn = DomainTestData.Time.AddMinutes(5).ToOffset(TimeSpan.FromHours(offset));
            var argument0 = data.PendingAction;
            var argument1 = occurredOn;

            var message = new UserPendingActionCreated(argument0, argument1);

            Assert.Same(argument0, message.UserPendingAction);
            Assert.Equal(argument1, message.Now);
            Assert.Equal(occurredOn, message.OccurredOn);
            Assert.Equal(occurredOn.Offset, message.OccurredOn.Offset);
        }
    }
}
