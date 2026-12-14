using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Guard;
using Authorization.Domain.Common.Models;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Users.Contracts;
using Authorization.Domain.Users.Entities.UsersDeletion.Enums;
using Authorization.Domain.Users.Entities.UsersDeletion.Errors;
using Authorization.Domain.Users.Entities.UsersDeletion.ValueObjects;
using Authorization.Domain.Users.Entities.UsersDeletion.ValueObjects.DeletionReasons;
using Authorization.Domain.Users.ValueObjects;

namespace Authorization.Domain.Users.Entities.UsersDeletion
{
    /// <summary>
    /// Дочірня сутність агрегату User, яка представляє запис
    /// про видалення користувача та керує життєвим циклом цього запису.
    /// Підтримує переходи зі стану Deleted у Restored
    /// або PermanentlyDeleted.
    ///
    /// (Child entity of the User aggregate representing a user deletion record
    /// and managing its lifecycle. Supports transitions from Deleted
    /// to Restored or PermanentlyDeleted.)
    /// </summary>
    public sealed class UserDeletion : Entity<UserDeletionId>, IUserOwned
    {
        /// <summary>
        /// Тривалість періоду відновлення користувача після видалення,
        /// виражена в днях.
        ///
        /// (The duration of the user restoration period after deletion,
        /// expressed in days.)
        /// </summary>
        private const int RESTORATION_PERIOD_IN_DAYS = 30;

        #region Properties
        /// <summary>
        /// Ідентифікатор користувача, якому належить запис про видалення.
        ///
        /// (Identifier of the user that owns this deletion record.)
        /// </summary>
        public UserId UserId { get; }

        /// <summary>
        /// Знімок логіна користувача на момент створення запису про видалення.
        ///
        /// (Snapshot of the user's login when the deletion record was created.)
        /// </summary>
        public Login Login { get; }

        /// <summary>
        /// Нормалізована причина видалення користувача.
        ///
        /// (Normalized reason for deleting the user.)
        /// </summary>
        public DeletionReason Reason { get; }

        /// <summary>
        /// Момент завершення періоду відновлення.
        /// Користувача можна відновити лише до настання цього моменту.
        ///
        /// (The moment when the restoration period ends.
        /// The user can be restored only before this moment.)
        /// </summary>
        public DateTimeOffset RestoreUntil { get; }

        /// <summary>
        /// Час відновлення користувача або null, якщо відновлення не відбулося.
        ///
        /// (Time when the user was restored, or null if restoration did not occur.)
        /// </summary>
        public DateTimeOffset? RestoredAt { get; private set; }

        /// <summary>
        /// Поточний стан життєвого циклу видалення.
        ///
        /// (Current state of the deletion lifecycle.)
        /// </summary>
        public DeletionStatus Status { get; private set; }

        /// <summary>
        /// Час останньої зміни стану видалення.
        /// Для початкового стану Deleted має значення null.
        ///
        /// (Time of the most recent deletion-state transition.
        /// Null for the initial Deleted state.)
        /// </summary>
        public DateTimeOffset? UpdatedAt { get; private set; }

        /// <summary>
        /// Вказує, чи видалення облікового запису переведено в остаточний стан.
        ///
        /// (Indicates whether the account deletion has been finalized.)
        /// </summary>
        /// <remarks>
        /// Значення обчислюється за поточним статусом без зміни стану сутності.
        ///
        /// (The value is computed from the current status without modifying the entity.)
        /// </remarks>
        public bool IsPermanentlyDeleted => Status == DeletionStatus.PermanentlyDeleted;
        #endregion

        #region Creation
        /// <summary>
        /// Ініціалізує новий запис про видалення у стані Deleted
        /// та встановлює період відновлення.
        ///
        /// (Initializes a new deletion record in the Deleted state
        /// and establishes its restoration period.)
        /// </summary>
        /// <param name="userDeletionId">
        /// Ідентифікатор запису видалення користувача.
        ///
        /// (The user deletion record identifier.)
        /// </param>
        /// <param name="userId">
        /// Ідентифікатор користувача, якому мають належати дані.
        ///
        /// (The identifier of the user who must own the data.)
        /// </param>
        /// <param name="login">
        /// Логін, використаний у відповідній операції.
        ///
        /// (The login used by the corresponding operation.)
        /// </param>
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
        /// <exception cref="DomainDataInconsistencyException">
        /// Обчислений кінець строку дії виходить за допустимий діапазон DateTimeOffset.
        ///
        /// (The calculated deadline is outside the supported DateTimeOffset range.)
        /// </exception>
        private UserDeletion(
            UserDeletionId userDeletionId,
            UserId userId,
            Login login,
            DateTimeOffset now,
            DeletionReason reason)
            : base(userDeletionId, now)
        {
            if (DateTimeOffset.MaxValue - now < TimeSpan.FromDays(RESTORATION_PERIOD_IN_DAYS))
            {
                throw DomainDataInconsistencyException.ValueOutOfRange<UserDeletion>(
                    nameof(now),
                    now,
                    OperationType.Create
                );
            }

            UserId = userId;
            Login = login;
            Reason = reason;
            RestoreUntil = now.AddDays(RESTORATION_PERIOD_IN_DAYS);
            RestoredAt = null;
            Status = DeletionStatus.Deleted;
            UpdatedAt = null;
        }

        /// <summary>
        /// Створює новий запис про видалення користувача у стані Deleted,
        /// генерує його ідентифікатор та встановлює період відновлення.
        ///
        /// (Creates a new user deletion record in the Deleted state,
        /// generates its identifier, and establishes the restoration period.)
        /// </summary>
        /// <param name="userId">
        /// Ідентифікатор користувача.
        ///
        /// (The user identifier.)
        /// </param>
        /// <param name="login">
        /// Знімок логіна користувача на момент видалення.
        ///
        /// (A snapshot of the user login at the time of deletion.)
        /// </param>
        /// <param name="now">
        /// Час створення запису про видалення.
        ///
        /// (The deletion record creation time.)
        /// </param>
        /// <param name="reason">
        /// Нормалізована причина видалення.
        ///
        /// (The normalized deletion reason.)
        /// </param>
        /// <returns>
        /// Створений запис про видалення користувача.
        ///
        /// (The newly created user deletion record.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Обов’язковий доменний об’єкт відсутній або період відновлення не вміщується в
        /// допустимий діапазон DateTimeOffset після now.
        ///
        /// (A required domain object is missing, or the restoration period does not fit
        /// in the supported DateTimeOffset range after now.)
        /// </exception>
        internal static UserDeletion Create(UserId userId, Login login, DateTimeOffset now, DeletionReason reason)
        {
            DomainGuard.AgainstNull<UserDeletion>(
                OperationType.Create,
                (userId, nameof(userId)),
                (login, nameof(login)),
                (reason, nameof(reason))
            );

            return new UserDeletion(UserDeletionId.Create(), userId, login, now, reason);
        }
        #endregion

        #region Restoration
        /// <summary>
        /// Ініціалізує запис про видалення зі збережених значень,
        /// попередньо перевірених фабрикою Restore.
        ///
        /// (Initializes a deletion record from persisted values
        /// previously validated by the Restore factory.)
        /// </summary>
        /// <param name="userDeletionId">
        /// Ідентифікатор запису видалення користувача.
        ///
        /// (The user deletion record identifier.)
        /// </param>
        /// <param name="userId">
        /// Ідентифікатор користувача, якому мають належати дані.
        ///
        /// (The identifier of the user who must own the data.)
        /// </param>
        /// <param name="login">
        /// Логін, використаний у відповідній операції.
        ///
        /// (The login used by the corresponding operation.)
        /// </param>
        /// <param name="reason">
        /// Причина, що використовується відповідною операцією або діагностикою.
        ///
        /// (The reason used by the corresponding operation or diagnostic.)
        /// </param>
        /// <param name="createdAt">
        /// Збережений час створення відповідної сутності.
        ///
        /// (The persisted creation time of the corresponding entity.)
        /// </param>
        /// <param name="restoreUntil">
        /// Кінець періоду відновлення; у цей момент відновлення вже заборонене.
        ///
        /// (The end of the restoration period; restoration is already disallowed at this
        /// instant.)
        /// </param>
        /// <param name="restoredAt">
        /// Час відновлення або null, якщо запис не відновлювався.
        ///
        /// (The restoration time, or null if the record has not been restored.)
        /// </param>
        /// <param name="deletionStatus">
        /// Збережений статус запису видалення.
        ///
        /// (The persisted deletion record status.)
        /// </param>
        /// <param name="updatedAt">
        /// Час останньої зміни агрегату, включно з дочірніми сутностями, або null до
        /// першої зміни.
        ///
        /// (The last aggregate modification time, including child changes, or null before
        /// the first modification.)
        /// </param>
        private UserDeletion(
            UserDeletionId userDeletionId,
            UserId userId,
            Login login,
            DeletionReason reason,
            DateTimeOffset createdAt,
            DateTimeOffset restoreUntil,
            DateTimeOffset? restoredAt,
            DeletionStatus deletionStatus,
            DateTimeOffset? updatedAt)
            : base(userDeletionId, createdAt)
        {
            UserId = userId;
            Login = login;
            Reason = reason;
            RestoreUntil = restoreUntil;
            RestoredAt = restoredAt;
            Status = deletionStatus;
            UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Перевіряє збережений стан і відновлює
        /// запис про видалення користувача.
        ///
        /// (Validates the persisted state and restores
        /// the user deletion record.)
        /// </summary>
        /// <param name="userDeletionId">
        /// Збережений ідентифікатор запису про видалення.
        ///
        /// (The persisted deletion record identifier.)
        /// </param>
        /// <param name="userId">
        /// Ідентифікатор користувача.
        ///
        /// (The user identifier.)
        /// </param>
        /// <param name="login">
        /// Знімок логіна користувача на момент видалення.
        ///
        /// (A snapshot of the user login at the time of deletion.)
        /// </param>
        /// <param name="reason">
        /// Збережена причина видалення.
        ///
        /// (The persisted deletion reason.)
        /// </param>
        /// <param name="createdAt">
        /// Час створення запису про видалення.
        ///
        /// (The deletion record creation time.)
        /// </param>
        /// <param name="restoreUntil">
        /// Момент завершення періоду відновлення.
        ///
        /// (The moment when the restoration period ends.)
        /// </param>
        /// <param name="restoredAt">
        /// Час відновлення або null.
        ///
        /// (The restoration time, or null.)
        /// </param>
        /// <param name="deletionStatus">
        /// Збережений стан життєвого циклу видалення.
        ///
        /// (The persisted deletion lifecycle state.)
        /// </param>
        /// <param name="updatedAt">
        /// Час останнього переходу стану або null.
        ///
        /// (The time of the most recent state transition, or null.)
        /// </param>
        /// <returns>
        /// Відновлений запис про видалення користувача.
        ///
        /// (The restored user deletion record.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Виникає, якщо обов’язкові доменні об’єкти відсутні
        /// або статус не підтримується.
        ///
        /// (Thrown when required domain objects are missing
        /// or the status is unsupported.)
        /// </exception>
        /// <exception cref="DomainInvariantViolationException">
        /// Виникає, якщо часові значення або їх відповідність статусу
        /// утворюють неконсистентний стан.
        ///
        /// (Thrown when timestamp values or their relationship
        /// with the status form an inconsistent state.)
        /// </exception>
        public static UserDeletion Restore(
            UserDeletionId userDeletionId,
            UserId userId,
            Login login,
            DeletionReason reason,
            DateTimeOffset createdAt,
            DateTimeOffset restoreUntil,
            DateTimeOffset? restoredAt,
            DeletionStatus deletionStatus,
            DateTimeOffset? updatedAt)
        {
            DomainGuard.AgainstNull<UserDeletion>(
                OperationType.Restore,
                (userDeletionId, nameof(userDeletionId)),
                (userId, nameof(userId)),
                (login, nameof(login)),
                (reason, nameof(reason))
            );

            ValidateState(OperationType.Restore, deletionStatus, updatedAt, createdAt, restoreUntil, restoredAt);

            return new UserDeletion(
                userDeletionId,
                userId,
                login,
                reason,
                createdAt,
                restoreUntil,
                restoredAt,
                deletionStatus,
                updatedAt
            );
        }
        #endregion

        #region Behavior (Undelete)
        /// <summary>
        /// Перевіряє нижню часову межу й намагається відновити запис видалення.
        ///
        /// (Checks the lower time boundary and attempts to restore the deletion record.)
        /// </summary>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
        /// <returns>
        /// Успіх для Deleted за now менше RestoreUntil; інакше відповідна помилка
        /// відновлення.
        ///
        /// (Success for Deleted when now is before RestoreUntil; otherwise the
        /// corresponding restoration error.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Час операції передує дозволеній нижній межі або обов’язкові доменні дані
        /// відсутні чи некоректні.
        ///
        /// (The operation time precedes its allowed lower bound, or required domain data
        /// is missing or invalid.)
        /// </exception>
        internal Result Undelete(DateTimeOffset now)
        {
            DomainGuard.AgainstEarlierThan<UserDeletion>(
                OperationType.Update,
                (now, nameof(now)),
                (CreatedAt, nameof(CreatedAt))
            );

            return TryRestore(now);
        }

        /// <summary>
        /// За допустимого відновлення встановлює Restored, RestoredAt і UpdatedAt; за
        /// відмови стан не змінює.
        ///
        /// (When restoration is permitted, sets Restored, RestoredAt, and UpdatedAt; a
        /// rejection leaves state unchanged.)
        /// </summary>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
        /// <returns>
        /// Успіх або причина недоступного відновлення.
        ///
        /// (Success or the reason restoration is unavailable.)
        /// </returns>
        private Result TryRestore(DateTimeOffset now)
        {
            if (!CanBeRestored(now))
            {
                return Result.Failure(GetRestoreFailureReason());
            }

            Status = DeletionStatus.Restored;
            RestoredAt = now;
            UpdatedAt = now;

            return Result.Success();
        }

        /// <summary>
        /// Перевіряє визначеність статусу й допустимість відновлення: Deleted та now
        /// менше RestoreUntil.
        ///
        /// (Validates the status and tests restoration eligibility: Deleted and now
        /// before RestoreUntil.)
        /// </summary>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
        /// <returns>
        /// true, якщо відновлення дозволене; інакше false.
        ///
        /// (true when restoration is allowed; otherwise false.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Збережений статус не визначений у переліку.
        ///
        /// (The stored status is not declared in the enumeration.)
        /// </exception>
        private bool CanBeRestored(DateTimeOffset now)
        {
            DomainGuard.AgainstUndefinedEnum<UserDeletion>(
                OperationType.Update,
                (Status, nameof(Status))
            );

            return Status is DeletionStatus.Deleted && now < RestoreUntil;
        }

        /// <summary>
        /// Вибирає причину відмови відновлення за поточним статусом після невдалої
        /// перевірки допустимості.
        ///
        /// (Selects the restoration rejection reason from the current status after an
        /// unsuccessful eligibility check.)
        /// </summary>
        /// <returns>
        /// AlreadyRestored для Restored; RestorationPeriodExpired для інших випадків
        /// відмови.
        ///
        /// (AlreadyRestored for Restored; RestorationPeriodExpired for other rejection
        /// cases.)
        /// </returns>
        private Error GetRestoreFailureReason()
            => Status switch
            {
                DeletionStatus.Restored
                    => UserDeletionErrors.AlreadyRestored<UserDeletion>(),

                DeletionStatus.PermanentlyDeleted
                    => UserDeletionErrors.RestorationPeriodExpired<UserDeletion>(),

                _ => UserDeletionErrors.RestorationPeriodExpired<UserDeletion>()
            };
        #endregion

        #region Behavior (Try Mark As Permanently Deleted)
        /// <summary>
        /// Перевіряє нижню часову межу й намагається остаточно завершити видалення.
        ///
        /// (Checks the lower time boundary and attempts to finalize deletion.)
        /// </summary>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
        /// <returns>
        /// Успіх для Deleted за now не менше RestoreUntil; інакше відповідна помилка
        /// переходу.
        ///
        /// (Success for Deleted when now is at least RestoreUntil; otherwise the
        /// corresponding transition error.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Час операції передує дозволеній нижній межі або обов’язкові доменні дані
        /// відсутні чи некоректні.
        ///
        /// (The operation time precedes its allowed lower bound, or required domain data
        /// is missing or invalid.)
        /// </exception>
        internal Result MarkAsPermanentlyDeleted(DateTimeOffset now)
        {
            DomainGuard.AgainstEarlierThan<UserDeletion>(
                OperationType.Update,
                (now, nameof(now)),
                (CreatedAt, nameof(CreatedAt))
            );

            return TryMarkAsPermanentlyDeleted(now);
        }

        /// <summary>
        /// За допустимого переходу встановлює PermanentlyDeleted і UpdatedAt; за відмови
        /// стан не змінює.
        ///
        /// (When the transition is allowed, sets PermanentlyDeleted and UpdatedAt; a
        /// rejection leaves state unchanged.)
        /// </summary>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
        /// <returns>
        /// Успіх або причина недоступного остаточного видалення.
        ///
        /// (Success or the reason finalization is unavailable.)
        /// </returns>
        private Result TryMarkAsPermanentlyDeleted(DateTimeOffset now)
        {
            if (!CanBePermanentlyDeleted(now))
            {
                return Result.Failure(GetPermanentDeletionFailureReason());
            }

            Status = DeletionStatus.PermanentlyDeleted;
            UpdatedAt = now;

            return Result.Success();
        }

        /// <summary>
        /// Перевіряє визначеність статусу й умову остаточного видалення: Deleted та now
        /// не менше RestoreUntil.
        ///
        /// (Validates the status and tests finalization eligibility: Deleted and now at
        /// least RestoreUntil.)
        /// </summary>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
        /// <returns>
        /// true, якщо перехід дозволений; інакше false.
        ///
        /// (true when the transition is allowed; otherwise false.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Збережений статус не визначений у переліку.
        ///
        /// (The stored status is not declared in the enumeration.)
        /// </exception>
        private bool CanBePermanentlyDeleted(DateTimeOffset now)
        {
            DomainGuard.AgainstUndefinedEnum<UserDeletion>(
                OperationType.Update,
                (Status, nameof(Status))
            );

            return Status is DeletionStatus.Deleted && now >= RestoreUntil;
        }

        /// <summary>
        /// Вибирає причину відмови остаточного видалення за поточним статусом.
        ///
        /// (Selects the finalization rejection reason from the current status.)
        /// </summary>
        /// <returns>
        /// AlreadyRestored, AlreadyPermanentlyDeleted або CannotPermanentlyDeleted
        /// відповідно до стану.
        ///
        /// (AlreadyRestored, AlreadyPermanentlyDeleted, or CannotPermanentlyDeleted
        /// according to state.)
        /// </returns>
        private Error GetPermanentDeletionFailureReason()
            => Status switch
            {
                DeletionStatus.Restored
                    => UserDeletionErrors.AlreadyRestored<UserDeletion>(),

                DeletionStatus.PermanentlyDeleted
                    => UserDeletionErrors.AlreadyPermanentlyDeleted<UserDeletion>(),

                _ => UserDeletionErrors.CannotPermanentlyDeleted<UserDeletion>()
            };
        #endregion

        #region Validation
        /// <summary>
        /// Перевіряє консистентність збереженого стану запису про видалення.
        ///
        /// Контролює допустимість статусу, часову послідовність
        /// та узгодженість часових полів зі станом життєвого циклу.
        ///
        /// (Validates the consistency of a persisted deletion record state.
        ///
        /// Checks the status value, chronological order,
        /// and consistency between lifecycle timestamps and the status.)
        /// </summary>
        /// <param name="operationType">
        /// Операція, у межах якої перевіряється стан.
        ///
        /// (The operation during which the state is validated.)
        /// </param>
        /// <param name="deletionStatus">
        /// Стан життєвого циклу видалення.
        ///
        /// (The deletion lifecycle state.)
        /// </param>
        /// <param name="updatedAt">
        /// Час останнього переходу стану або null.
        ///
        /// (The time of the most recent state transition, or null.)
        /// </param>
        /// <param name="createdAt">
        /// Час створення запису про видалення.
        ///
        /// (The deletion record creation time.)
        /// </param>
        /// <param name="restoreUntil">
        /// Момент завершення періоду відновлення.
        ///
        /// (The moment when the restoration period ends.)
        /// </param>
        /// <param name="restoredAt">
        /// Час відновлення або null.
        ///
        /// (The restoration time, or null.)
        /// </param>
        /// <exception cref="DomainDataInconsistencyException">
        /// Виникає, якщо статус не підтримується.
        ///
        /// (Thrown when the status is unsupported.)
        /// </exception>
        /// <exception cref="DomainInvariantViolationException">
        /// Виникає, якщо часові значення або їх відповідність статусу
        /// утворюють неконсистентний стан.
        ///
        /// (Thrown when timestamp values or their relationship
        /// with the status form an inconsistent state.)
        /// </exception>
        private static void ValidateState(
            OperationType operationType,
            DeletionStatus deletionStatus,
            DateTimeOffset? updatedAt,
            DateTimeOffset createdAt,
            DateTimeOffset restoreUntil,
            DateTimeOffset? restoredAt)
        {
            DomainGuard.AgainstUndefinedEnum<UserDeletion>(
                operationType,
                (deletionStatus, nameof(deletionStatus))
            );

            if (restoreUntil <= createdAt)
            {
                throw DomainInvariantViolationException.BrokenState<UserDeletion>(
                    "RestoreUntil must be later than CreatedAt.",
                    new Dictionary<string, object?>
                    {
                        ["CreatedAt"] = createdAt,
                        ["RestoreUntil"] = restoreUntil
                    },
                    operationType
                );
            }

            if (updatedAt is not null && updatedAt < createdAt)
            {
                throw DomainInvariantViolationException.BrokenState<UserDeletion>(
                    $"Update time '{updatedAt}' cannot be less than creation time '{createdAt}'!",
                    new Dictionary<string, object?>
                    {
                        ["CreatedAt"] = createdAt,
                        ["UpdatedAt"] = updatedAt
                    },
                    operationType
                );
            }


            if (restoredAt is not null && restoredAt < createdAt)
            {
                throw DomainInvariantViolationException.BrokenState<UserDeletion>(
                   $"The recovery time '{restoredAt}' cannot be less than creation time '{createdAt}'!",
                   new Dictionary<string, object?>
                   {
                       ["RestoredAt"] = restoredAt,
                       ["CreatedAt"] = createdAt
                   },
                   operationType
               );
            }

            bool isValidState = deletionStatus switch
            {
                DeletionStatus.Deleted =>
                    updatedAt is null
                    && restoredAt is null,

                DeletionStatus.Restored =>
                    updatedAt is not null
                    && restoredAt is not null
                    && restoredAt.Value < restoreUntil
                    && updatedAt.Value == restoredAt.Value,

                DeletionStatus.PermanentlyDeleted =>
                    updatedAt is not null
                    && restoredAt is null
                    && updatedAt.Value >= restoreUntil,

                _ => false
            };

            if (!isValidState)
            {
                throw DomainInvariantViolationException.BrokenState<UserDeletion>(
                    $"Inconsistent state: fields '{nameof(deletionStatus)}' and '{nameof(updatedAt)}' " +
                    $"and '{nameof(restoredAt)}' are not consistent!",
                    new Dictionary<string, object?>
                    {
                        ["DeletionStatus"] = deletionStatus,
                        ["UpdatedAt"] = updatedAt,
                        ["RestoredAt"] = restoredAt,
                        ["CreatedAt"] = createdAt,
                        ["RestoreUntil"] = restoreUntil,
                    },
                    operationType
                );
            }
        }
        #endregion
    }
}
