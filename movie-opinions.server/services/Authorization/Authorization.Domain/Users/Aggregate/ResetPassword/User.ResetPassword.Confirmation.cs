using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Guard;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects.PasswordUser;
using Authorization.Domain.Users.AggregateChanges.ResetPassword;
using Authorization.Domain.Users.AggregateChanges.Users;
using Authorization.Domain.Users.DomainEvents.ResetPassword;
using Authorization.Domain.Users.Entities.UsersPasswordReset.Errors;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects;
using Authorization.Domain.Users.Errors;

namespace Authorization.Domain.Users.Aggregate
{
    public partial class User
    {
        public Result ConfirmResetPassword(
            PasswordResetFlowToken passwordResetFlowToken,
            UserPasswordResetId userPasswordResetId,
            PlainPassword newPlainPassword,
            Password newPassword,
            Func<PlainPassword, PasswordHash, bool> verifier,
            DateTimeOffset now)
        {
            DomainGuard.AgainstNull<User>(
                OperationType.Update,
                (passwordResetFlowToken, nameof(passwordResetFlowToken)),
                (userPasswordResetId, nameof(userPasswordResetId)),
                (newPlainPassword, nameof(newPlainPassword)),
                (newPassword, nameof(newPassword)),
                (verifier, nameof(verifier))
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

            var confirmValidation = currentReset.ValidateConfirmation(passwordResetFlowToken, now);

            if (confirmValidation.IsFailure)
            {
                return confirmValidation;
            }

            var newPasswordMatchesPlainPassword = newPassword.Matches(newPlainPassword, verifier);

            if (!newPasswordMatchesPlainPassword)
            {
                throw DomainInvalidOperationException.PreconditionFailed<User>(
                    nameof(ConfirmResetPassword),
                    "The supplied password hash must correspond to the supplied plain password.",
                    OperationType.Update,
                    context: new Dictionary<string, object>
                    {
                        ["UserId"] = Id.Value
                    }
                );
            }

            var matchesCurrentPassword = Password.Matches(newPlainPassword, verifier);

            if (matchesCurrentPassword)
            {
                return Result.Failure(DomainUserErrors.NoUpdateNeeded<User>());
            }

            TerminateAllRefreshToken(now);

            Password = newPassword;

            currentReset.MarkAsConfirmed(passwordResetFlowToken, now);

            UpdatedAt = now;

            _resetPassword = null;

            AddDomainEvent(new UserResetPasswordConfirmedEvent(Id, userPasswordResetId, Login, now));

            AddAggregateChange(new UserPasswordResetUpdated(currentReset, now));

            AddAggregateChange(new UserUpdated(this, now));

            return Result.Success();
        }
    }
}
