using Authorization.Domain.UnitTests.TestSupport;
using Authorization.Domain.UsersPendingRegistration.AggregateChanges;

namespace Authorization.Domain.UnitTests.UsersPendingRegistration.AggregateChanges
{
    /// <summary>
    /// Перевіряє дані повідомлення та збереження часу операції.
    ///
    /// (Checks the message payload and preservation of the operation timestamp.)
    /// </summary>
    public class UserPendingRegistrationCreatedTests
    {
        [Theory]
        [InlineData(-5)]
        [InlineData(0)]
        [InlineData(2)]
        public void Constructor_ValidPayload_PreservesEveryArgumentAndTimestampOffset(int offset)
        {
            var data = new EventTestData();
            var occurredOn = DomainTestData.Time.AddMinutes(5).ToOffset(TimeSpan.FromHours(offset));
            var argument0 = data.Registration;
            var argument1 = occurredOn;

            var message = new UserPendingRegistrationCreated(argument0, argument1);

            Assert.Same(argument0, message.UserPendingRegistration);
            Assert.Equal(occurredOn, message.OccurredOn);
            Assert.Equal(occurredOn.Offset, message.OccurredOn.Offset);
        }
    }
}
