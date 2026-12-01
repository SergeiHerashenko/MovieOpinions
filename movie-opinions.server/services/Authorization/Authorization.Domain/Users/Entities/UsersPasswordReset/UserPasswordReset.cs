using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Guard;
using Authorization.Domain.Common.Models;
using Authorization.Domain.Results;
using Authorization.Domain.Users.Contracts;
using Authorization.Domain.Users.Entities.UsersPasswordReset.Enums;
using Authorization.Domain.Users.Entities.UsersPasswordReset.Errors;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects;
using Authorization.Domain.Users.Entities.UsersPendingAction;
using Authorization.Domain.Users.ValueObjects;

namespace Authorization.Domain.Users.Entities.UsersPasswordReset
{
    public sealed class UserPasswordReset : Entity<UserPasswordResetId>, IUserOwned
    {
        private const int EXPIRATION_TIME_IN_MINUTES = 30;

        #region Properties
        public UserId UserId { get; }

        public PasswordResetFlowToken PasswordResetFlowToken { get; }

        public DateTimeOffset ExpiresAt { get; }

        public DateTimeOffset? ConfirmationTime { get; private set; }

        public DateTimeOffset? ExpiredAt { get; private set; }

        public DateTimeOffset? CancelledTime { get; private set; }

        public ResetStatus Status { get; private set; }
        #endregion

        #region Creation
        private UserPasswordReset(
            UserPasswordResetId userPasswordResetId,
            UserId userId,
            PasswordResetFlowToken passwordResetFlowToken,
            DateTimeOffset now)
            : base(userPasswordResetId, now)
        {
            UserId = userId;
            PasswordResetFlowToken = passwordResetFlowToken;
            ExpiresAt = now.Add(TimeSpan.FromMinutes(EXPIRATION_TIME_IN_MINUTES));
            ConfirmationTime = null;
            ExpiredAt = null;
            CancelledTime = null;
            Status = ResetStatus.Active;
        }

        internal static UserPasswordReset Create(
            UserId userId,
            DateTimeOffset now)
        {
            DomainGuard.AgainstNull<UserPendingAction>(
                OperationType.Create,
                (userId, nameof(userId))
            );

            var resetPassword = new UserPasswordReset(
                UserPasswordResetId.Create(),
                userId,
                PasswordResetFlowToken.Create(),
                now
            );

            return resetPassword;
        }
        #endregion

        #region Restoration
        private UserPasswordReset(
            UserPasswordResetId userPasswordResetId,
            UserId userId,
            PasswordResetFlowToken passwordResetFlowToken,
            DateTimeOffset expiresAt,
            DateTimeOffset? confirmationTime,
            DateTimeOffset? expiredAt,
            DateTimeOffset? cancelledTime,
            ResetStatus status,
            DateTimeOffset createdAt)
            : base(userPasswordResetId, createdAt)
        {
            UserId = userId;
            PasswordResetFlowToken = passwordResetFlowToken;
            ExpiresAt = expiresAt;
            ConfirmationTime = confirmationTime;
            ExpiredAt = expiredAt;
            CancelledTime = cancelledTime;
            Status = status;
        }

        public static UserPasswordReset Restore(
            UserPasswordResetId userPasswordResetId,
            UserId userId,
            PasswordResetFlowToken passwordResetFlowToken,
            DateTimeOffset expiresAt,
            DateTimeOffset? confirmationTime,
            DateTimeOffset? expiredAt,
            DateTimeOffset? cancelledTime,
            ResetStatus status,
            DateTimeOffset createdAt)
        {
            DomainGuard.AgainstNull<UserPasswordReset>(
                OperationType.Restore,
                (userPasswordResetId, nameof(userPasswordResetId)),
                (userId, nameof(userId)),
                (passwordResetFlowToken, nameof(passwordResetFlowToken))
            );

            ValidateState(
                userPasswordResetId,
                status,
                expiresAt,
                confirmationTime,
                expiredAt,
                cancelledTime,
                createdAt
            );

            return new UserPasswordReset(
                userPasswordResetId,
                userId,
                passwordResetFlowToken,
                expiresAt,
                confirmationTime,
                expiredAt,
                cancelledTime,
                status,
                createdAt
            );
        }
        #endregion

        #region Queries
        public DateTimeOffset GetExpirationDate()
        {
            return ExpiresAt;
        }

        public bool IsActive(DateTimeOffset now)
        {
            return now >= CreatedAt
                && now < GetExpirationDate()
                && Status == ResetStatus.Active;
        }
        #endregion

        #region Behavior (Confirmation)
        internal Result ValidateConfirmation(
            PasswordResetFlowToken passwordResetFlowToken,
            DateTimeOffset now)
        {
            EnsureActiveState(now);

            if (now >= GetExpirationDate())
            {
                return Result.Failure(PasswordResetErrors.ExpiredReset<UserPasswordReset>());
            }

            return ValidateResetFlowToken(passwordResetFlowToken);
        }

        internal void MarkAsConfirmed(
            PasswordResetFlowToken passwordResetFlowToken,
            DateTimeOffset now)
        {
            var validationResult = ValidateConfirmation(
                passwordResetFlowToken,
                now
            );

            if (validationResult.IsFailure)
            {
                throw DomainInvalidOperationException.PreconditionFailed<UserPasswordReset>(
                    nameof(MarkAsConfirmed),
                    "A successfully validated password-reset confirmation.",
                    OperationType.Update,
                    context: new Dictionary<string, object>
                    {
                        ["PasswordResetId"] = Id.Value,
                        ["UserId"] = UserId.Value,
                        ["Status"] = Status,
                        ["ExpiresAt"] = ExpiresAt,
                        ["CurrentTime"] = now,
                        ["ValidationErrorCodes"] = validationResult.Errors
                            .Select(x => x.Code)
                            .ToArray()
                    }
                );
            }

            Status = ResetStatus.Confirmed;
            ConfirmationTime = now;
        }
        #endregion

        #region Behavior (Cancellation)
        internal Result ValidateCancellation(
            PasswordResetFlowToken passwordResetFlowToken,
            DateTimeOffset now)
        {
            EnsureActiveState(now);

            if (now >= GetExpirationDate())
            {
                return Result.Failure(PasswordResetErrors.ExpiredReset<UserPasswordReset>());
            }

            return ValidateResetFlowToken(passwordResetFlowToken);
        }

        internal void MarkAsCancelled(
            PasswordResetFlowToken passwordResetFlowToken,
            DateTimeOffset now)
        {
            var validationResult = ValidateCancellation(
                passwordResetFlowToken,
                now
            );

            if (validationResult.IsFailure)
            {
                throw DomainInvalidOperationException.PreconditionFailed<UserPasswordReset>(
                    nameof(MarkAsConfirmed),
                    "A successfully validated password-reset cancellation.",
                    OperationType.Update,
                    context: new Dictionary<string, object>
                    {
                        ["PasswordResetId"] = Id.Value,
                        ["UserId"] = UserId.Value,
                        ["Status"] = Status,
                        ["ExpiresAt"] = ExpiresAt,
                        ["CurrentTime"] = now,
                        ["ValidationErrorCodes"] = validationResult.Errors
                            .Select(x => x.Code)
                            .ToArray()
                    }
                );
            }

            Status = ResetStatus.Cancelled;
            CancelledTime = now;
        }
        #endregion

        #region Behavior (Expire)
        internal void ValidateCanExpire(DateTimeOffset now)
        {
            EnsureActiveState(now);

            if (now < GetExpirationDate())
            {
                throw DomainInvalidOperationException.PreconditionFailed<UserPasswordReset>(
                    nameof(MarkAsConfirmed),
                    "The password reset expiration time must be reached.",
                    OperationType.Update,
                    context: new Dictionary<string, object>
                    {
                        ["PasswordResetId"] = Id.Value,
                        ["UserId"] = UserId.Value,
                        ["ExpiresAt"] = ExpiresAt,
                        ["CurrentTime"] = now
                    }
                );
            }
        }

        internal void MarkAsExpired(DateTimeOffset now)
        {
            ValidateCanExpire(now);

            Status = ResetStatus.Expired;
            ExpiredAt = now;
        }
        #endregion

        #region Behavior
        private void EnsureActiveState(DateTimeOffset now)
        {
            DomainGuard.AgainstEarlierThan<UserPasswordReset>(
                OperationType.Update,
                (now, nameof(now)),
                (CreatedAt, nameof(CreatedAt))
            );

            DomainGuard.AgainstUndefinedEnum<UserPasswordReset>(
                OperationType.Update,
                (Status, nameof(Status))
            );

            if (Status != ResetStatus.Active)
            {
                throw DomainInvariantViolationException.BrokenState<UserPasswordReset>(
                    "Only a pending password reset can transition to another state.",
                    new Dictionary<string, object?>
                    {
                        ["PasswordResetFlowToken"] = Id.Value,
                        ["UserId"] = UserId.Value,
                        ["Status"] = Status,
                        ["ExpiresAt"] = ExpiresAt,
                        ["CurrentTime"] = now
                    },
                    OperationType.Update
                );
            }
        }

        private Result ValidateResetFlowToken(PasswordResetFlowToken passwordResetFlowToken)
        {
            DomainGuard.AgainstNull<UserPasswordReset>(
                OperationType.Update,
                (passwordResetFlowToken, nameof(passwordResetFlowToken))
            );

            if (passwordResetFlowToken != PasswordResetFlowToken)
            {
                return Result.Failure(PasswordResetFlowTokenErrors.ResetTokenMismatch<UserPasswordReset>());
            }

            return Result.Success();
        }
        #endregion

        #region Validation
        private static void ValidateState(
            UserPasswordResetId userPasswordResetId,
            ResetStatus status,
            DateTimeOffset expiresAt,
            DateTimeOffset? confirmationTime,
            DateTimeOffset? expiredAt,
            DateTimeOffset? cancelledTime,
            DateTimeOffset createdAt)
        {
            if (!Enum.IsDefined(status))
            {
                throw DomainDataInconsistencyException.UnsupportedDiscriminator<UserPasswordReset>(
                    nameof(status),
                    status
                );
            }

            if (expiresAt <= createdAt)
            {
                throw DomainInvariantViolationException.BrokenState<UserPasswordReset>(
                    $"The expiration time '{nameof(expiresAt)}' cannot be less than (or equal to) " +
                    $"the creation time '{nameof(createdAt)}'!",
                    new Dictionary<string, object?>
                    {
                        ["ExpiresAt"] = expiresAt,
                        ["CreatedAt"] = createdAt
                    }
                );
            }

            bool isValidState = (status, confirmationTime, expiredAt, cancelledTime) switch
            {
                (ResetStatus.Active, null, null, null) => true,

                (ResetStatus.Confirmed, not null, null, null) =>
                    confirmationTime.Value >= createdAt &&
                    confirmationTime.Value < expiresAt,

                (ResetStatus.Expired, null, not null, null) =>
                    expiredAt.Value >= expiresAt,

                (ResetStatus.Cancelled, null, null, not null) =>
                    cancelledTime.Value >= createdAt &&
                    cancelledTime.Value < expiresAt,

                _ => false
            };

            if (!isValidState)
            {
                throw DomainInvariantViolationException.BrokenState<UserPasswordReset>(
                    $"Dates conflict. ConfirmationTime: {confirmationTime?.ToString() ?? "null"}, " +
                    $"ExpiredAt: {expiredAt?.ToString() ?? "null"}",
                    new Dictionary<string, object?>
                    {
                        ["UserPasswordResetId"] = userPasswordResetId,
                        ["Status"] = status,
                        ["CreatedAt"] = createdAt,
                        ["ExpiresAt"] = expiresAt,
                        ["ConfirmationTime"] = confirmationTime,
                        ["ExpiredAt"] = expiredAt,
                        ["CancelledTime"] = cancelledTime
                    }
                );
            }
        }
        #endregion
    }
}
