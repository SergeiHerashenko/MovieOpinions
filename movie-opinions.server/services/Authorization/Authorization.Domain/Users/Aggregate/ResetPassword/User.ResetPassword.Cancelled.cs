using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Guard;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.AggregateChanges.ResetPassword;
using Authorization.Domain.Users.Entities.UsersPasswordReset.Errors;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.PasswordResetFlowTokens;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.UserPasswordResetIds;

namespace Authorization.Domain.Users.Aggregate
{
    public partial class User
    {
        /// <summary>
        /// Перевіряє доступ, ідентифікатор і токен поточного скидання пароля, позначає
        /// його скасованим та прибирає з агрегату; записує зміни.
        ///
        /// (Checks access and the identifier and token of the current password reset,
        /// cancels and detaches it, and records the changes.)
        /// </summary>
        /// <remarks>
        /// За очікуваної відмови запит не скасовується і не прострочується автоматично.
        ///
        /// (An expected failure neither cancels nor automatically expires the request.)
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
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
        /// <returns>
        /// Успіх або помилка доступу, відсутності запиту, невідповідності ідентифікатора
        /// чи токена або завершення строку дії.
        ///
        /// (Success or an access, missing-request, identifier/token mismatch, or
        /// expiration error.)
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

            _resetPassword = null;

            AddAggregateChange(new UserPasswordResetUpdated(currentReset, now));

            RecordUserUpdate(now);

            return Result.Success();
        }
    }
}
