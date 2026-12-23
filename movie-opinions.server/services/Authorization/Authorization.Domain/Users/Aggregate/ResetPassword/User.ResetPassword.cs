using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.AggregateChanges.ResetPassword;
using Authorization.Domain.Users.DomainEvents.ResetPassword;
using Authorization.Domain.Users.Entities.UsersPasswordReset;
using Authorization.Domain.Users.Entities.UsersPasswordReset.Errors;

namespace Authorization.Domain.Users.Aggregate
{
    public partial class User
    {
        #region Behavior (Request)
        /// <summary>
        /// Після перевірки доступу створює запит скидання пароля або замінює поточний
        /// запит із завершеним строком; записує подію запиту й оновлення користувача.
        ///
        /// (After checking access, creates a password reset request or replaces the
        /// current elapsed request; records the request event and a user update.)
        /// </summary>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
        /// <returns>
        /// Новий запит або помилка доступу чи наявності чинного запиту.
        ///
        /// (The new request or an access/existing-active-request error.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Час операції передує дозволеній нижній межі або обов’язкові доменні дані
        /// відсутні чи некоректні.
        ///
        /// (The operation time precedes its allowed lower bound, or required domain data
        /// is missing or invalid.)
        /// </exception>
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

            AddDomainEvent(new UserResetPasswordRequestEvent(resetPassword.Id, Id, Login, now));

            RecordUserUpdate(now);

            return Result<UserPasswordReset>.Success(resetPassword);
        }
        #endregion

        #region Request Preparation
        /// <summary>
        /// Готує та застосовує план створення або заміни скидання пароля, після чого
        /// записує зміни дочірніх сутностей.
        ///
        /// (Prepares and applies a password reset creation/replacement plan, then records
        /// the child entity changes.)
        /// </summary>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
        /// <returns>
        /// Новий запит або помилка підготовки плану без його застосування.
        ///
        /// (The new request or a preparation error without applying the plan.)
        /// </returns>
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

        /// <summary>
        /// Готує створення запиту, відмовляє за наявності чинного або готує заміну
        /// простроченого; стан агрегату не змінює.
        ///
        /// (Prepares a new request, rejects an existing unexpired request, or prepares
        /// replacement of an elapsed one without modifying aggregate state.)
        /// </summary>
        /// <remarks>
        /// Новий запит створюється до зміни попереднього, щоб невдала підготовка не
        /// завершила старий запит частково.
        ///
        /// (The new request is created before changing the previous one, so failed
        /// preparation does not partially expire the old request.)
        /// </remarks>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
        /// <returns>
        /// Підготовлений план або помилка AlreadyExistsReset.
        ///
        /// (A prepared plan or an AlreadyExistsReset error.)
        /// </returns>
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
        #endregion

        #region Request Plans
        /// <summary>
        /// План створення або заміни скидання пароля з окремими етапами зміни стану та
        /// запису AggregateChanges.
        ///
        /// (A password reset creation/replacement plan separating state application from
        /// recording AggregateChanges.)
        /// </summary>
        private abstract class PasswordResetRequestPlan
        {
            /// <summary>
            /// Новий запит, який план приєднає до користувача.
            ///
            /// (The new request that the plan will attach to the user.)
            /// </summary>
            public UserPasswordReset PasswordReset { get; }

            /// <summary>
            /// Зберігає підготовлений запит скидання пароля.
            ///
            /// (Stores the prepared password reset request.)
            /// </summary>
            /// <param name="passwordReset">
            /// Поточний запит скидання пароля.
            ///
            /// (The current password reset request.)
            /// </param>
            protected PasswordResetRequestPlan(UserPasswordReset passwordReset)
            {
                PasswordReset = passwordReset;
            }

            /// <summary>
            /// Застосовує попередньо перевірений план до стану користувача.
            ///
            /// (Applies the validated plan to user state.)
            /// </summary>
            /// <param name="user">
            /// Агрегат користувача, до якого застосовується підготовлена операція.
            ///
            /// (The user aggregate to which the prepared operation applies.)
            /// </param>
            /// <param name="now">
            /// Час операції, переданий викликачем; для сценарію слід використовувати один і
            /// той самий момент UTC.
            ///
            /// (The caller-supplied operation time; use the same UTC instant throughout the
            /// operation.)
            /// </param>
            public abstract void Apply(User user, DateTimeOffset now);

            /// <summary>
            /// Записує зміни дочірніх сутностей після застосування плану.
            ///
            /// (Records child entity changes after applying the plan.)
            /// </summary>
            /// <param name="user">
            /// Агрегат користувача, до якого застосовується підготовлена операція.
            ///
            /// (The user aggregate to which the prepared operation applies.)
            /// </param>
            /// <param name="now">
            /// Час операції, переданий викликачем; для сценарію слід використовувати один і
            /// той самий момент UTC.
            ///
            /// (The caller-supplied operation time; use the same UTC instant throughout the
            /// operation.)
            /// </param>
            public abstract void RecordAggregateChanges(User user, DateTimeOffset now);
        }

        /// <summary>
        /// План додавання запиту скидання пароля за відсутності поточного запиту.
        ///
        /// (A plan that adds a password reset request when no current request exists.)
        /// </summary>
        private sealed class CreateResetPasswordPlan : PasswordResetRequestPlan
        {
            /// <summary>
            /// Зберігає новий запит для подальшого приєднання.
            ///
            /// (Stores the new request for subsequent attachment.)
            /// </summary>
            /// <param name="passwordReset">
            /// Поточний запит скидання пароля.
            ///
            /// (The current password reset request.)
            /// </param>
            public CreateResetPasswordPlan(UserPasswordReset passwordReset)
                : base(passwordReset) { }

            /// <summary>
            /// Встановлює підготовлений запит як поточний без запису подій або
            /// AggregateChanges.
            ///
            /// (Attaches the prepared request as current without recording events or
            /// AggregateChanges.)
            /// </summary>
            /// <param name="user">
            /// Агрегат користувача, до якого застосовується підготовлена операція.
            ///
            /// (The user aggregate to which the prepared operation applies.)
            /// </param>
            /// <param name="now">
            /// Час операції, переданий викликачем; для сценарію слід використовувати один і
            /// той самий момент UTC.
            ///
            /// (The caller-supplied operation time; use the same UTC instant throughout the
            /// operation.)
            /// </param>
            public override void Apply(User user, DateTimeOffset now)
            {
                user.SetResetPassword(PasswordReset);
            }

            /// <summary>
            /// Записує UserPasswordResetCreated для вже приєднаного запиту.
            ///
            /// (Records UserPasswordResetCreated for the already attached request.)
            /// </summary>
            /// <param name="user">
            /// Агрегат користувача, до якого застосовується підготовлена операція.
            ///
            /// (The user aggregate to which the prepared operation applies.)
            /// </param>
            /// <param name="now">
            /// Час операції, переданий викликачем; для сценарію слід використовувати один і
            /// той самий момент UTC.
            ///
            /// (The caller-supplied operation time; use the same UTC instant throughout the
            /// operation.)
            /// </param>
            public override void RecordAggregateChanges(User user, DateTimeOffset now)
            {
                user.AddAggregateChange(new UserPasswordResetCreated(PasswordReset, now));
            }
        }

        /// <summary>
        /// План прострочення попереднього запиту й заміни його новим.
        ///
        /// (A plan that expires the previous request and replaces it with a new one.)
        /// </summary>
        private sealed class ReplaceExpiredResetPasswordPlan : PasswordResetRequestPlan
        {
            /// <summary>
            /// Попередній запит, який буде переведено в Expired.
            ///
            /// (The previous request that will transition to Expired.)
            /// </summary>
            public UserPasswordReset ExpiredResetPassword { get; }

            /// <summary>
            /// Зберігає новий та попередній запити для узгодженої заміни.
            ///
            /// (Stores the new and previous requests for a consistent replacement.)
            /// </summary>
            /// <param name="newResetPassword">
            /// Новий запит скидання пароля для встановлення в агрегаті.
            ///
            /// (The new password reset request to attach to the aggregate.)
            /// </param>
            /// <param name="expiredResetPassword">
            /// Попередній запит із завершеним строком дії.
            ///
            /// (The previous request whose lifetime has elapsed.)
            /// </param>
            public ReplaceExpiredResetPasswordPlan(
                UserPasswordReset newResetPassword,
                UserPasswordReset expiredResetPassword)
                : base(newResetPassword)
            {
                ExpiredResetPassword = expiredResetPassword;
            }

            /// <summary>
            /// Позначає попередній запит простроченим і встановлює новий як поточний.
            ///
            /// (Marks the previous request expired and attaches the new request as current.)
            /// </summary>
            /// <param name="user">
            /// Агрегат користувача, до якого застосовується підготовлена операція.
            ///
            /// (The user aggregate to which the prepared operation applies.)
            /// </param>
            /// <param name="now">
            /// Час операції, переданий викликачем; для сценарію слід використовувати один і
            /// той самий момент UTC.
            ///
            /// (The caller-supplied operation time; use the same UTC instant throughout the
            /// operation.)
            /// </param>
            public override void Apply(User user, DateTimeOffset now)
            {
                ExpiredResetPassword.MarkAsExpired(now);

                user.SetResetPassword(PasswordReset);
            }

            /// <summary>
            /// Записує оновлення простроченого запиту та створення нового в цьому порядку.
            ///
            /// (Records the expired request update followed by the new request creation.)
            /// </summary>
            /// <param name="user">
            /// Агрегат користувача, до якого застосовується підготовлена операція.
            ///
            /// (The user aggregate to which the prepared operation applies.)
            /// </param>
            /// <param name="now">
            /// Час операції, переданий викликачем; для сценарію слід використовувати один і
            /// той самий момент UTC.
            ///
            /// (The caller-supplied operation time; use the same UTC instant throughout the
            /// operation.)
            /// </param>
            public override void RecordAggregateChanges(User user, DateTimeOffset now)
            {
                user.AddAggregateChange(new UserPasswordResetUpdated(ExpiredResetPassword, now));

                user.AddAggregateChange(new UserPasswordResetCreated(PasswordReset, now));
            }
        }
        #endregion
    }
}
