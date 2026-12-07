using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.AggregateChanges.ResetPassword;
using Authorization.Domain.Users.AggregateChanges.Users;
using Authorization.Domain.Users.DomainEvents.ResetPassword;
using Authorization.Domain.Users.Entities.UsersPasswordReset;
using Authorization.Domain.Users.Entities.UsersPasswordReset.Errors;

namespace Authorization.Domain.Users.Aggregate
{
    public partial class User
    {
        public Result<UserPasswordReset> RequestPasswordReset(DateTimeOffset now)
        {
            EnsureValidOperationTimestamp(now);

            var access = ProvideAccess(now);

            if (access.IsFailure)
            {
                return Result<UserPasswordReset>.Failure(access.Errors);
            }

            var requestResult = SchedulePasswordReset(now);

            if (requestResult.IsFailure)
            {
                return Result<UserPasswordReset>.Failure(requestResult.Errors);
            }

            var resetPassword = requestResult.Value;

            AddDomainEvent(new UserResetPasswordRequestEvent(Id, Login, now));

            UpdatedAt = now;

            AddAggregateChange(new UserUpdated(this, now));

            return Result<UserPasswordReset>.Success(resetPassword);
        }

        private Result<UserPasswordReset> SchedulePasswordReset(DateTimeOffset now)
        {
            var planResult = PreparePasswordResetRequestPlan(now);

            if (planResult.IsFailure)
            {
                return Result<UserPasswordReset>.Failure(planResult.Errors);
            }

            var plan = planResult.Value;

            plan.Apply(this, now);

            plan.RecordAggregateChanges(this, now);

            return Result<UserPasswordReset>.Success(plan.PasswordReset);
        }

        private Result<PasswordResetRequestPlan> PreparePasswordResetRequestPlan(DateTimeOffset now)
        {
            var currentResetPassword = _resetPassword;

            if (currentResetPassword is null)
            {
                var newReset = UserPasswordReset.Create(Id, now);

                return Result<PasswordResetRequestPlan>.Success(new CreateResetPasswordPlan(newReset));
            }

            if (currentResetPassword.IsActive(now))
            {
                return Result<PasswordResetRequestPlan>.Failure(PasswordResetErrors.AlreadyExistsReset<User>());
            }

            currentResetPassword.ValidateCanExpire(now);

            var replacementReset = UserPasswordReset.Create(Id, now);

            return Result<PasswordResetRequestPlan>.Success(
                new ReplaceExpiredResetPasswordPlan(replacementReset, currentResetPassword)
            );
        }

        private abstract class PasswordResetRequestPlan
        {
            public UserPasswordReset PasswordReset { get; }

            protected PasswordResetRequestPlan(UserPasswordReset passwordReset)
            {
                PasswordReset = passwordReset;
            }

            public abstract void Apply(User user, DateTimeOffset now);

            public abstract void RecordAggregateChanges(User user, DateTimeOffset now);
        }

        private sealed class CreateResetPasswordPlan : PasswordResetRequestPlan
        {
            public CreateResetPasswordPlan(UserPasswordReset passwordReset)
                : base(passwordReset) { }

            public override void Apply(User user, DateTimeOffset now)
            {
                user.SetResetPassword(PasswordReset);
            }

            public override void RecordAggregateChanges(User user, DateTimeOffset now)
            {
                user.AddAggregateChange(new UserPasswordResetCreated(PasswordReset, now));
            }
        }

        private sealed class ReplaceExpiredResetPasswordPlan : PasswordResetRequestPlan
        {
            public UserPasswordReset ExpiredResetPassword { get; }

            public ReplaceExpiredResetPasswordPlan(
                UserPasswordReset newResetPassword,
                UserPasswordReset expiredResetPassword)
                : base(newResetPassword)
            {
                ExpiredResetPassword = expiredResetPassword;
            }

            public override void Apply(User user, DateTimeOffset now)
            {
                ExpiredResetPassword.MarkAsExpired(now);

                user.SetResetPassword(PasswordReset);
            }

            public override void RecordAggregateChanges(User user, DateTimeOffset now)
            {
                user.AddAggregateChange(new UserPasswordResetUpdated(ExpiredResetPassword, now));

                user.AddAggregateChange(new UserPasswordResetCreated(PasswordReset, now));
            }
        }
    }
}
