using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Guard;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.AggregateChanges.ResetPassword;
using Authorization.Domain.Users.AggregateChanges.Users;
using Authorization.Domain.Users.Entities.UsersPasswordReset.Errors;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects;

namespace Authorization.Domain.Users.Aggregate
{
    public partial class User
    {
        public Result CancelledResetPassword(
            PasswordResetFlowToken passwordResetFlowToken,
            UserPasswordResetId userPasswordResetId,
            DateTimeOffset now)
        {
            DomainGuard.AgainstNull<User>(
                OperationType.Update,
                (passwordResetFlowToken, nameof(passwordResetFlowToken)),
                (userPasswordResetId, nameof(userPasswordResetId))
            );

            EnsureValidOperationTimestamp(now);

            var access = ProvideAccess(now);

            if (access.IsFailure)
            {
                return access;
            }

            var currentReset = _resetPassword;

            if (currentReset is null)
            {
                return Result.Failure(PasswordResetErrors.EmptyReset<User>());
            }

            if (currentReset.Id != userPasswordResetId)
            {
                return Result.Failure(PasswordResetErrors.NotFoundReset<User>());
            }

            var cancellationValidation = currentReset.ValidateCancellation(passwordResetFlowToken, now);

            if (cancellationValidation.IsFailure)
            {
                return cancellationValidation;
            }

            currentReset.MarkAsCancelled(passwordResetFlowToken, now);

            UpdatedAt = now;

            _resetPassword = null;

            AddAggregateChange(new UserPasswordResetUpdated(currentReset, now));

            AddAggregateChange(new UserUpdated(this, now));

            return Result.Success();
        }
    }
}
