using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Users.Entities.UsersDeletion;
using Authorization.Domain.Users.Entities.UsersDeletion.Enums;

namespace Authorization.Domain.UnitTests.Users.Entities.UsersDeletion
{
    public partial class UserDeletionTests
    {
        public static IEnumerable<object[]> FinalizationCases()
        {
            foreach (var status in Enum.GetValues<DeletionStatus>())
            {
                foreach (var point in new[] { -1, 0, 1, 2, 3 })
                {
                    yield return new object[] { status, point };
                }
            }
        }

        [Theory]
        [MemberData(nameof(FinalizationCases))]
        public void MarkAsPermanentlyDeleted_StatusAndDeadline_FinalizesOnlyEligibleDeletedRecord(
            DeletionStatus status,
            int point)
        {
            var value = status switch
            {
                DeletionStatus.Deleted => RestoreDeleted(),
                DeletionStatus.Restored => RestoreRestored(T1),
                _ => RestorePermanentlyDeleted(D)
            };
            var now = point switch
            {
                -1 => T0.AddTicks(-1),
                0 => T0,
                1 => D.AddTicks(-1),
                2 => D,
                _ => D.AddTicks(1)
            };
            var before = (value.Status, value.UpdatedAt, value.RestoredAt);

            if (point == -1)
            {
                Assert.Throws<DomainDataInconsistencyException>(() => value.MarkAsPermanentlyDeleted(now));
                Assert.Equal(before, (value.Status, value.UpdatedAt, value.RestoredAt));
                return;
            }

            var result = value.MarkAsPermanentlyDeleted(now);
            var expected = status == DeletionStatus.Deleted && point >= 2;

            Assert.Equal(expected, result.IsSuccess);

            if (expected)
            {
                Assert.Equal(DeletionStatus.PermanentlyDeleted, value.Status);
                Assert.Equal(now, value.UpdatedAt);
                Assert.Null(value.RestoredAt);

                var restored = UserDeletion.Restore(
                    value.Id,
                    value.UserId,
                    value.Login,
                    value.Reason,
                    value.CreatedAt,
                    value.RestoreUntil,
                    value.RestoredAt,
                    value.Status,
                    value.UpdatedAt
                );

                Assert.Equal(value.Status, restored.Status);
                Assert.Equal(value.UpdatedAt, restored.UpdatedAt);
            }
            else
            {
                Assert.Equal(before, (value.Status, value.UpdatedAt, value.RestoredAt));

                var suffix = status switch
                {
                    DeletionStatus.Restored => "ALREADY_RESTORED",
                    DeletionStatus.PermanentlyDeleted => "ALREADY_PERMANENTLYDELETED",
                    _ => "CANNOT_PERMANENTLY_DELETED"
                };

                Assert.EndsWith(suffix, Assert.Single(result.Errors).Code);
            }
            Assert.Empty(value.DomainEvents);
            Assert.Empty(value.AggregateChanges);
        }
    }
}
