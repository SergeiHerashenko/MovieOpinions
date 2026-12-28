using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Guard;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects.PasswordUser;
using Authorization.Domain.Users.AggregateChanges.ResetPassword;
using Authorization.Domain.Users.DomainEvents.ResetPassword;
using Authorization.Domain.Users.Entities.UsersPasswordReset.Errors;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.PasswordResetFlowTokens;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.UserPasswordResetIds;
using Authorization.Domain.Users.Errors;

namespace Authorization.Domain.Users.Aggregate
{
    public partial class User
    {
        /// <summary>
        /// Підтверджує поточне скидання пароля після перевірки доступу, ідентифікатора,
        /// токена, строку дії та відповідності нового пароля хешу.
        ///
        /// (Confirms the current password reset after checking access, identifier, token,
        /// lifetime, and correspondence between the new plain password and hash.)
        /// </summary>
        /// <remarks>
        /// Перед зміною пароля перевіряє й припиняє всі refresh-токени. Після зміни
        /// підтверджує та прибирає запит, додає подію підтвердження, оновлення запиту й
        /// користувача. Окрема відкладена дія залишається без змін.
        ///
        /// (Validates and terminates all refresh tokens before changing the password.
        /// Afterwards confirms and detaches the reset and records the confirmation event
        /// and reset/user updates. A separate pending action is preserved.)
        /// </remarks>
        /// <param name="passwordResetFlowToken">
        /// Токен процесу скидання пароля.
        ///
        /// (The password reset flow token.)
        /// </param>
        /// <param name="userPasswordResetId">
        /// Ідентифікатор запиту скидання пароля.
        ///
        /// (The password reset request identifier.)
        /// </param>
        /// <param name="newPlainPassword">
        /// Новий пароль у відкритому вигляді для перевірки відповідності хешам.
        ///
        /// (The new plain password used to check the hashes.)
        /// </param>
        /// <param name="newPassword">
        /// Підготовлений хеш нового пароля.
        ///
        /// (The prepared hash of the new password.)
        /// </param>
        /// <param name="verifier">
        /// Функція перевірки відкритого пароля щодо хешу; має бути детермінованою для
        /// переданих значень.
        ///
        /// (The plain-password/hash verifier; it must be deterministic for the supplied
        /// values.)
        /// </param>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
        /// <returns>
        /// Успіх після зміни пароля; інакше помилка доступу, перевірки запиту або
        /// NoUpdateNeeded для поточного пароля.
        ///
        /// (Success after changing the password; otherwise an access/request validation
        /// error or NoUpdateNeeded when the password matches the current one.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Час операції передує дозволеній нижній межі або обов’язкові доменні дані
        /// відсутні чи некоректні.
        ///
        /// (The operation time precedes its allowed lower bound, or required domain data
        /// is missing or invalid.)
        /// </exception>
        /// <exception cref="DomainInvariantViolationException">
        /// Поточна сутність не перебуває у стані Active.
        ///
        /// (The current entity is not in the Active state.)
        /// </exception>
        /// <exception cref="DomainInvalidOperationException">
        /// Переданий хеш не відповідає відкритому новому паролю або порушено передумови
        /// внутрішнього переходу.
        ///
        /// (The supplied hash does not match the new plain password, or an internal
        /// transition precondition is violated.)
        /// </exception>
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

            _resetPassword = null;

            AddDomainEvent(new UserResetPasswordConfirmedEvent(Id, userPasswordResetId, Login, now));

            AddAggregateChange(new UserPasswordResetUpdated(currentReset, now));

            RecordUserUpdate(now);

            return Result.Success();
        }
    }
}
