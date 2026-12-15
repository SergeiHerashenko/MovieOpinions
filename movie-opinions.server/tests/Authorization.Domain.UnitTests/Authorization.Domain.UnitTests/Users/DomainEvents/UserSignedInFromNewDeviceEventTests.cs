using Authorization.Domain.UnitTests.TestSupport;
using Authorization.Domain.Users.DomainEvents;

namespace Authorization.Domain.UnitTests.Users.DomainEvents
{
    /// <summary>
    /// Перевіряє дані повідомлення та збереження часу операції.
    ///
    /// (Checks the message payload and preservation of the operation timestamp.)
    /// </summary>
    public class UserSignedInFromNewDeviceEventTests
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
            var argument1 = data.User.Login;
            var argument2 = DomainTestData.Device();
            var argument3 = DomainTestData.Ip();
            var argument4 = occurredOn;

            var message = new UserSignedInFromNewDeviceEvent(
                argument0,
                argument1,
                argument2,
                argument3,
                argument4
            );

            Assert.Same(argument0, message.UserId);
            Assert.Same(argument1, message.Login);
            Assert.Same(argument2, message.DeviceInfo);
            Assert.Same(argument3, message.IpAddress);
            Assert.Equal(occurredOn, message.OccurredOn);
            Assert.Equal(occurredOn.Offset, message.OccurredOn.Offset);
        }
    }
}
