using Authorization.Domain.Common.Models.Interfaces;
using Authorization.Domain.Users.AggregateChanges.Users;

namespace Authorization.Domain.UnitTests.Common.Models
{
    public partial class EntityTests
    {
        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        public void AddOrReplace_RemovesAllMatchingChanges_PreservesOtherChangesAndDomainEvents(int duplicates)
        {
            var time = new DateTimeOffset(2026, 12, 14, 12, 0, 0, TimeSpan.Zero);
            var entity = new TestEntity(Guid.NewGuid(), time);
            var first = new TestAggregateChange(time);
            var last = new TestAggregateChange(time);
            var fact = new TestDomainEvent(time);
            var matching = Enumerable.Range(0, duplicates).Select(_ => new TestAggregateChange(time)).ToArray();

            entity.RegisterDomainEvent(fact);
            entity.RegisterAggregateChange(first);

            foreach (var change in matching)
            {
                entity.RegisterAggregateChange(change);
            }

            entity.RegisterAggregateChange(last);
            var replacement = new TestAggregateChange(time.AddMinutes(1));
            var checks = 0;

            entity.RegisterOrReplace(replacement, change =>
            {
                checks++;
                return matching.Any(value => ReferenceEquals(value, change));
            });

            Assert.Equal(duplicates + 2, checks);
            Assert.Equal(new IAggregateChange[] { first, last, replacement }, entity.AggregateChanges);
            Assert.Same(fact, Assert.Single(entity.DomainEvents));
        }

        [Fact]
        public void AddOrReplace_KeyPredicate_KeepsOtherKeysAndOtherChangeKinds()
        {
            var time = new DateTimeOffset(2026, 12, 14, 12, 0, 0, TimeSpan.Zero);
            var own = TestSupport.DomainTestData.User();
            var foreign = TestSupport.DomainTestData.User();
            var entity = new TestEntity(Guid.NewGuid(), time);
            var previous = new UserUpdated(own, time);
            var other = new UserUpdated(foreign, time);
            var created = new UserCreated(own, time);

            entity.RegisterAggregateChange(previous);
            entity.RegisterAggregateChange(other);
            entity.RegisterAggregateChange(created);

            var replacement = new UserUpdated(own, time.AddTicks(1));

            entity.RegisterOrReplace(replacement, change =>
                change is UserUpdated update && update.User.Id == own.Id);

            Assert.Equal(new IAggregateChange[] { other, created, replacement }, entity.AggregateChanges);
        }
    }
}
