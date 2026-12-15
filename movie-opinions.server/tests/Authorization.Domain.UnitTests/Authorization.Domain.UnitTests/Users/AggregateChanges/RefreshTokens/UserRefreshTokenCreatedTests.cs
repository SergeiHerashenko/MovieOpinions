using Authorization.Domain.UnitTests.TestSupport;
using Authorization.Domain.Users.AggregateChanges.RefreshTokens;

namespace Authorization.Domain.UnitTests.Users.AggregateChanges.RefreshTokens
{
    /// <summary>
    /// Перевіряє дані повідомлення та збереження часу операції.
    ///
    /// (Checks the message payload and preservation of the operation timestamp.)
    /// </summary>
    public class UserRefreshTokenCreatedTests
    {
        [Theory]
        [InlineData(-5)]
        [InlineData(0)]
        [InlineData(2)]
        public void Constructor_ValidPayload_PreservesEveryArgumentAndTimestampOffset(int offset)
        {
            var data = new EventTestData();
            var occurredOn = DomainTestData.Time.AddMinutes(5).ToOffset(TimeSpan.FromHours(offset));
            var argument0 = Domain.Users.Entities.UsersRefreshToken.UserRefreshToken.Create(
                    data.User.Id, DomainTestData.Device(), DomainTestData.Ip(), DomainTestData.Time);
            var argument1 = occurredOn;

            var message = new UserRefreshTokenCreated(argument0, argument1);

            Assert.Same(argument0, message.UserRefreshToken);
            Assert.Equal(occurredOn, message.OccurredOn);
            Assert.Equal(occurredOn.Offset, message.OccurredOn.Offset);
        }
    }
}
