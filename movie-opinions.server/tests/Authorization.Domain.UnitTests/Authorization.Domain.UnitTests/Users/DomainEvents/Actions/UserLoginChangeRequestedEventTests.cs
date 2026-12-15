using Authorization.Domain.UnitTests.TestSupport;
using Authorization.Domain.Users.DomainEvents.Actions;

namespace Authorization.Domain.UnitTests.Users.DomainEvents.Actions
{
    /// <summary>
    /// Перевіряє дані повідомлення та збереження часу операції.
    ///
    /// (Checks the message payload and preservation of the operation timestamp.)
    /// </summary>
    public class UserLoginChangeRequestedEventTests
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
            var argument2 = data.CurrentLogin;
            var argument3 = data.RequestedLogin;
            var argument4 = data.PendingAction.ConfirmationToken;
            var argument5 = DomainTestData.Time.AddHours(1);
            var argument6 = occurredOn;

            var message = new UserLoginChangeRequestedEvent(
                argument0,
                argument1,
                argument2,
                argument3,
                argument4,
                argument5,
                argument6
            );

            Assert.Same(argument0, message.UserId);
            Assert.Same(argument1, message.UserPendingActionId);
            Assert.Same(argument2, message.CurrentLogin);
            Assert.Same(argument3, message.RequestedLogin);
            Assert.Same(argument4, message.ConfirmationFlowToken);
            Assert.Equal(argument5, message.ExpiresAt);
            Assert.Equal(occurredOn, message.OccurredOn);
            Assert.Equal(occurredOn.Offset, message.OccurredOn.Offset);
        }
    }
}
