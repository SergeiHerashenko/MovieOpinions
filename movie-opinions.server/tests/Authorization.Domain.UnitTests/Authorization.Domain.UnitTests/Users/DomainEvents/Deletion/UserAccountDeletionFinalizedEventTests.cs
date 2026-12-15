using Authorization.Domain.UnitTests.TestSupport;
using Authorization.Domain.Users.DomainEvents.Deletion;

namespace Authorization.Domain.UnitTests.Users.DomainEvents.Deletion
{
    /// <summary>
    /// Перевіряє дані повідомлення та збереження часу операції.
    ///
    /// (Checks the message payload and preservation of the operation timestamp.)
    /// </summary>
    public class UserAccountDeletionFinalizedEventTests
    {
        [Theory]
        [InlineData(-5)]
        [InlineData(0)]
        [InlineData(2)]
        public void Constructor_ValidPayload_PreservesEveryArgumentAndTimestampOffset(int offset)
        {
            var data = new EventTestData();
            var occurredOn = DomainTestData.Time.AddMinutes(5).ToOffset(TimeSpan.FromHours(offset));
            var argument0 = data.User.Id;
            var argument1 = data.Deletion.Id;
            var argument2 = data.User.Login;
            var argument3 = occurredOn;

            var message = new UserAccountDeletionFinalizedEvent(argument0, argument1, argument2, argument3);

            Assert.Same(argument0, message.UserId);
            Assert.Same(argument1, message.UserDeletionId);
            Assert.Same(argument2, message.Login);
            Assert.Equal(occurredOn, message.OccurredOn);
            Assert.Equal(occurredOn.Offset, message.OccurredOn.Offset);
        }
    }
}
