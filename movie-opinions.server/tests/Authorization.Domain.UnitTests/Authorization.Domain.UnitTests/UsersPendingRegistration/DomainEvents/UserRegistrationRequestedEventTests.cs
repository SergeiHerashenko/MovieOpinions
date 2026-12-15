using Authorization.Domain.UnitTests.TestSupport;
using Authorization.Domain.UsersPendingRegistration.DomainEvents;

namespace Authorization.Domain.UnitTests.UsersPendingRegistration.DomainEvents
{
    /// <summary>
    /// Перевіряє дані повідомлення та збереження часу операції.
    ///
    /// (Checks the message payload and preservation of the operation timestamp.)
    /// </summary>
    public class UserRegistrationRequestedEventTests
    {
        [Theory]
        [InlineData(-5)]
        [InlineData(0)]
        [InlineData(2)]
        public void Constructor_ValidPayload_PreservesEveryArgumentAndTimestampOffset(int offset)
        {
            var data = new EventTestData();
            var occurredOn = DomainTestData.Time.AddMinutes(5).ToOffset(TimeSpan.FromHours(offset));
            var argument0 = data.Registration.Id;
            var argument1 = data.User.Login;
            var argument2 = occurredOn;

            var message = new UserRegistrationRequestedEvent(argument0, argument1, argument2);

            Assert.Same(argument0, message.PendingRegistrationId);
            Assert.Same(argument1, message.Login);
            Assert.Equal(occurredOn, message.OccurredOn);
            Assert.Equal(occurredOn.Offset, message.OccurredOn.Offset);
        }
    }
}
