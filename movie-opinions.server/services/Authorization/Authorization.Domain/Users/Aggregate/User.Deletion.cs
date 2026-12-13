using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Guard;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.AggregateChanges.Deletion;
using Authorization.Domain.Users.AggregateChanges.Users;
using Authorization.Domain.Users.DomainEvents.Deletion;
using Authorization.Domain.Users.Entities.UsersDeletion;
using Authorization.Domain.Users.Entities.UsersDeletion.Errors;
using Authorization.Domain.Users.Entities.UsersDeletion.ValueObjects.DeletionReasons;

namespace Authorization.Domain.Users.Aggregate
{
    public partial class User
    {
        public Result Delete(DateTimeOffset now, DeletionReason reason)
        {
            DomainGuard.AgainstNull<User>(
                OperationType.Update,
                (reason, nameof(reason))
            );

            EnsureValidOperationTimestamp(now);

            if (IsDeleted)
            {
                return Result.Failure(UserDeletionErrors.UserAlreadyDeleted<User>());
            }

            var deletion = UserDeletion.Create(Id, Login, now, reason);

            TerminateAllRefreshToken(now);

            _deletion = deletion;

            AddAggregateChange(new UserDeletionCreated(deletion, now));

            UpdatedAt = now;

            AddAggregateChange(new UserUpdated(this, now));

            return Result.Success();
        }

        public Result Undelete(DateTimeOffset now)
        {
            EnsureValidOperationTimestamp(now);

            var deletion = _deletion;

            if (deletion is null)
            {
                return Result.Failure(UserDeletionErrors.UserNotDeleted<User>());
            }

            var result = deletion.Undelete(now);

            if (result.IsFailure)
            {
                return result;
            }

            _deletion = null;

            AddDomainEvent(new UserAccountRestoredEvent(Id, deletion.Id, deletion.Login, now));

            AddAggregateChange(new UserDeletionUpdated(deletion, now));

            UpdatedAt = now;

            AddAggregateChange(new UserUpdated(this, now));

            return Result.Success();
        }

        public Result TryFinalizeDeletion(DateTimeOffset now)
        {
            EnsureValidOperationTimestamp(now);

            var deletion = _deletion;

            if (deletion is null)
            {
                return Result.Failure(UserDeletionErrors.UserNotDeleted<User>());
            }

            var tryDeletion = deletion.MarkAsPermanentlyDeleted(now);

            if (tryDeletion.IsFailure)
            {
                return Result.Failure(tryDeletion.Errors);
            }

            AddDomainEvent(new UserAccountDeletionFinalizedEvent(Id, deletion.Id, deletion.Login, now));

            AddAggregateChange(new UserDeletionUpdated(deletion, now));

            UpdatedAt = now;

            AddAggregateChange(new UserUpdated(this, now));

            return Result.Success();
        }

        public Result<UserDeletion> GetDeletion()
        {
            if (_deletion is null)
            {
                return Result<UserDeletion>.Failure(UserDeletionErrors.UserNotDeleted<User>());
            }

            return Result<UserDeletion>.Success(_deletion);
        }
    }
}
