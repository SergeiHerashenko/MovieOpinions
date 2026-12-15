using Authorization.Domain.UnitTests.TestSupport;
using Authorization.Domain.UsersPendingRegistration.AggregateChanges;

namespace Authorization.Domain.UnitTests.UsersPendingRegistration.AggregateChanges
{
    /// <summary>
    /// Перевіряє дані повідомлення та збереження часу операції.
    ///
    /// (Checks the message payload and preservation of the operation timestamp.)
    /// </summary>
    public class UserPendingRegistrationUpdatedTests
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
            var argument1 = data.Password;
            var argument2 = data.Registration.RegistrationFlowToken;
            var argument3 = DomainTestData.Time.AddHours(1);
            var argument4 = (DateTimeOffset?)DomainTestData.Time.AddMinutes(2);
            var argument5 = Domain.UsersPendingRegistration.Enums.PendingRegistrationStatus.Completed;
            var argument6 = occurredOn;

            var message = new UserPendingRegistrationUpdated(
                argument0,
                argument1,
                argument2,
                argument3,
                argument4,
                argument5,
                argument6
            );

            Assert.Same(argument0, message.UserPendingRegistrationId);
            Assert.Same(argument1, message.Password);
            Assert.Same(argument2, message.RegistrationFlowToken);
            Assert.Equal(argument3, message.ExpiresAt);
            Assert.Equal(argument4, message.CompletedTime);
            Assert.Equal(argument5, message.Status);
            Assert.Equal(occurredOn, message.OccurredOn);
            Assert.Equal(occurredOn.Offset, message.OccurredOn.Offset);
        }
    }
}
