using Authorization.Domain.UnitTests.TestSupport;
using Authorization.Domain.Users.DomainEvents.Actions;

namespace Authorization.Domain.UnitTests.Users.DomainEvents.Actions
{
    /// <summary>
    /// Перевіряє дані повідомлення та збереження часу операції.
    ///
    /// (Checks the message payload and preservation of the operation timestamp.)
    /// </summary>
    public class UserAccountDeletionConfirmedEventTests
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
            var argument1 = data.PendingAction.Id;
            var argument2 = data.User.Login;
            var argument3 = DomainTestData.Time.AddDays(30);
            var argument4 = occurredOn;

            var message = new UserAccountDeletionConfirmedEvent(argument0, argument1, argument2, argument3, argument4);

            Assert.Same(argument0, message.UserId);
            Assert.Same(argument1, message.UserPendingActionId);
            Assert.Same(argument2, message.Login);
            Assert.Equal(argument3, message.RestoreUntil);
            Assert.Equal(occurredOn, message.OccurredOn);
            Assert.Equal(occurredOn.Offset, message.OccurredOn.Offset);
        }
    }
}
