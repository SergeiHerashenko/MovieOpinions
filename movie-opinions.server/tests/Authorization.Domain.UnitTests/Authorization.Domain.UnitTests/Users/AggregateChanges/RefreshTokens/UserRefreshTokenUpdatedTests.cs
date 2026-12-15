using Authorization.Domain.UnitTests.TestSupport;
using Authorization.Domain.Users.AggregateChanges.RefreshTokens;

namespace Authorization.Domain.UnitTests.Users.AggregateChanges.RefreshTokens
{
    /// <summary>
    /// Перевіряє дані повідомлення та збереження часу операції.
    ///
    /// (Checks the message payload and preservation of the operation timestamp.)
    /// </summary>
    public class UserRefreshTokenUpdatedTests
    {
        [Theory]
        [InlineData(-5)]
        [InlineData(0)]
        [InlineData(2)]
        public void Constructor_ValidPayload_PreservesEveryArgumentAndTimestampOffset(int offset)
        {
            var data = new EventTestData();
            var occurredOn = DomainTestData.Time.AddMinutes(5).ToOffset(TimeSpan.FromHours(offset));
            var argument0 = Domain.Users.Entities.UsersRefreshToken.ValueObjects.UserRefreshTokenId.Create();
            var argument1 = data.User.Id;
            var argument2 = Domain.Users.Entities.UsersRefreshToken.Enums.TokenStatus.Consumed;
            var argument3 = (DateTimeOffset?)DomainTestData.Time.AddMinutes(1);
            var argument4 = (DateTimeOffset?)null;
            var argument5 = occurredOn;

            var message = new UserRefreshTokenUpdated(argument0, argument1, argument2, argument3, argument4, argument5);

            Assert.Same(argument0, message.RefreshTokenId);
            Assert.Same(argument1, message.UserId);
            Assert.Equal(argument2, message.TokenStatus);
            Assert.Equal(argument3, message.ConsumedAt);
            Assert.Null(message.RevokedAt);
            Assert.Equal(argument5, message.Now);
            Assert.Equal(occurredOn, message.OccurredOn);
            Assert.Equal(occurredOn.Offset, message.OccurredOn.Offset);
        }
    }
}
