using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Guard;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.AggregateChanges.Deletion;
using Authorization.Domain.Users.DomainEvents.Deletion;
using Authorization.Domain.Users.Entities.UsersDeletion;
using Authorization.Domain.Users.Entities.UsersDeletion.Errors;
using Authorization.Domain.Users.Entities.UsersDeletion.ValueObjects.DeletionReasons;

namespace Authorization.Domain.Users.Aggregate
{
    public partial class User
    {
        #region Behavior (Delete)
        /// <summary>
        /// Створює запис видалення користувача, попередньо припиняє всі refresh-токени,
        /// приєднує запис і накопичує зміни.
        ///
        /// (Creates a user deletion record, terminates all refresh tokens before
        /// attaching the record, and queues the changes.)
        /// </summary>
        /// <remarks>
        /// Сам метод не додає подію підтвердження видалення: її записує сценарій
        /// підтвердження відкладеної дії. Статус видалення та час оновлення агрегату
        /// змінюються після успішного припинення токенів.
        ///
        /// (This method does not add the deletion-confirmation event; the pending-action
        /// confirmation flow records it. The deletion state and aggregate modification
        /// time change after token termination succeeds.)
        /// </remarks>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
        /// <param name="reason">
        /// Причина, що використовується відповідною операцією або діагностикою.
        ///
        /// (The reason used by the corresponding operation or diagnostic.)
        /// </param>
        /// <returns>
        /// Успіх або помилка, якщо користувач уже видалений.
        ///
        /// (Success or an error when the user is already deleted.)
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

            RecordUserUpdate(now);

            return Result.Success();
        }
        #endregion

        #region Behavior (Undelete)
        /// <summary>
        /// Відновлює користувача, якщо запис видалення дозволяє відновлення; прибирає
        /// поточний запис, додає подію відновлення та зміни сутності й користувача.
        ///
        /// (Restores the user when the deletion record permits restoration; detaches the
        /// current record and records a restoration event and entity/user changes.)
        /// </summary>
        /// <remarks>
        /// Відновлення дозволене лише коли now менше RestoreUntil. Старі refresh-токени
        /// не відновлюються.
        ///
        /// (Restoration is allowed only when now is earlier than RestoreUntil. Previous
        /// refresh tokens are not restored.)
        /// </remarks>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
        /// <returns>
        /// Успіх або помилка відсутності видалення, попереднього відновлення чи
        /// завершення періоду відновлення.
        ///
        /// (Success or an error for a missing deletion, prior restoration, or an elapsed
        /// restoration period.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Час операції передує дозволеній нижній межі або обов’язкові доменні дані
        /// відсутні чи некоректні.
        ///
        /// (The operation time precedes its allowed lower bound, or required domain data
        /// is missing or invalid.)
        /// </exception>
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

            RecordUserUpdate(now);

            return Result.Success();
        }
        #endregion

        #region Behavior (Finalization)
        /// <summary>
        /// Переводить поточний запис видалення в PermanentlyDeleted після завершення
        /// періоду відновлення та записує відповідну подію й зміни.
        ///
        /// (Transitions the current deletion record to PermanentlyDeleted after the
        /// restoration period and records the corresponding event and changes.)
        /// </summary>
        /// <remarks>
        /// Межа now == RestoreUntil уже дозволяє остаточне видалення. Запис видалення
        /// залишається приєднаним до користувача.
        ///
        /// (The boundary now == RestoreUntil already permits finalization. The deletion
        /// record remains attached to the user.)
        /// </remarks>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
        /// <returns>
        /// Успіх або доменна помилка відсутності запису чи недозволеного переходу.
        ///
        /// (Success or a domain error for a missing record or a disallowed transition.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Час операції передує дозволеній нижній межі або обов’язкові доменні дані
        /// відсутні чи некоректні.
        ///
        /// (The operation time precedes its allowed lower bound, or required domain data
        /// is missing or invalid.)
        /// </exception>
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

            RecordUserUpdate(now);

            return Result.Success();
        }
        #endregion

        #region Queries
        /// <summary>
        /// Повертає поточний запис видалення без зміни агрегату.
        ///
        /// (Returns the current deletion record without changing the aggregate.)
        /// </summary>
        /// <returns>
        /// Приєднаний запис видалення або помилка UserNotDeleted.
        ///
        /// (The attached deletion record or a UserNotDeleted error.)
        /// </returns>
        public Result<UserDeletion> GetDeletion()
        {
            if (_deletion is null)
            {
                return Result<UserDeletion>.Failure(UserDeletionErrors.UserNotDeleted<User>());
            }

            return Result<UserDeletion>.Success(_deletion);
        }
        #endregion
    }
}
