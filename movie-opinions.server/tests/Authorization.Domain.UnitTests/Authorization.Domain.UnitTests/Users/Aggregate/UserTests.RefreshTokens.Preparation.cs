using Authorization.Domain.UnitTests.TestSupport;
using Authorization.Domain.Users.Entities.UsersRefreshToken;
using static Authorization.Domain.UnitTests.TestSupport.DomainTestData;

namespace Authorization.Domain.UnitTests.Users.Aggregate
{
    public class UserRefreshTokenPreparationTests
    {
        [Fact]
        public void PrepareRefreshTokenTermination_MixedTokens_ReturnsSnapshotWithoutChangingStateOrQueues()
        {
            var user = WithTokens(User(), Time.AddMinutes(1), Time.AddDays(7));
            var tokens = user.RefreshTokens.ToArray();
            var before = new UserSnapshot(user);

            var prepared = user.PrepareRefreshTokenTermination(Time.AddMinutes(2));

            Assert.Equal(tokens, prepared);
            before.AssertUnchanged(user);
        }

        [Fact]
        public void PrepareRefreshTokenTermination_ReturnedArray_DoesNotExposeAggregateCollectionStorage()
        {
            var user = WithTokens(User(), Time.AddDays(7));
            var original = Assert.Single(user.RefreshTokens);
            var prepared = user.PrepareRefreshTokenTermination(Time);
            var array = Assert.IsType<UserRefreshToken[]>(prepared);

            array[0] = UserRefreshToken.Create(user.Id, Device("Other"), Ip(), Time);

            Assert.Same(original, Assert.Single(user.RefreshTokens));
            Assert.Empty(user.AggregateChanges);
            Assert.Empty(user.DomainEvents);
        }
    }
}
