using Authorization.Domain.UnitTests.TestSupport;
using Authorization.Domain.Users.DomainEvents.Actions;

namespace Authorization.Domain.UnitTests.Users.DomainEvents.Actions
{
    /// <summary>
    /// Перевіряє дані повідомлення та збереження часу операції.
    ///
    /// (Checks the message payload and preservation of the operation timestamp.)
    /// </summary>
    public class UserAccountDeletionRequestedEventTests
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
            var argument3 = data.PendingAction.ConfirmationToken;
            var argument4 = DomainTestData.Time.AddHours(1);
            var argument5 = occurredOn;

            var message = new UserAccountDeletionRequestedEvent(
                argument0,
                argument1,
                argument2,
                argument3,
                argument4,
                argument5
            );

            Assert.Same(argument0, message.UserId);
            Assert.Same(argument1, message.UserPendingActionId);
            Assert.Same(argument2, message.Login);
            Assert.Same(argument3, message.ConfirmationFlowToken);
            Assert.Equal(argument4, message.ExpiresAt);
            Assert.Equal(occurredOn, message.OccurredOn);
            Assert.Equal(occurredOn.Offset, message.OccurredOn.Offset);
        }
    }
}
