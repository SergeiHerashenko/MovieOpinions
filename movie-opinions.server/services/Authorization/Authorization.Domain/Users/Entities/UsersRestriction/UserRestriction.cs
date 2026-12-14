using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Guard;
using Authorization.Domain.Common.Models;
using Authorization.Domain.Users.Contracts;
using Authorization.Domain.Users.Entities.UsersRestriction.Enums;
using Authorization.Domain.Users.Entities.UsersRestriction.ValueObjects;
using Authorization.Domain.Users.Entities.UsersRestriction.ValueObjects.RestrictionRules;
using Authorization.Domain.Users.Enums;
using Authorization.Domain.Users.ValueObjects;

namespace Authorization.Domain.Users.Entities.UsersRestriction
{
    /// <summary>
    /// Представляє окремий історичний факт накладення обмеження на користувача.
    /// Зберігає правило, тип, ініціатора та поточний стан обмеження.
    /// Загальний строк блокування визначається сесією обмежень.
    ///
    /// (Represents an individual historical fact of imposing a restriction on a user.
    /// Stores the rule, type, issuer, and current state of the restriction.
    /// The overall blocking period is determined by the restriction session.)
    /// </summary>
    public sealed class UserRestriction : Entity<UserRestrictionId>, IUserOwned
    {
        #region Properties
        /// <summary>
        /// Ідентифікатор користувача, на якого накладено обмеження.
        ///
        /// (Identifier of the user on whom the restriction was imposed.)
        /// </summary>
        public UserId UserId { get; }

        /// <summary>
        /// Правило, яке визначає назву та тривалість обмеження.
        ///
        /// (Rule defining the restriction name and duration.)
        /// </summary>
        public RestrictionRule RestrictionRule { get; }

        /// <summary>
        /// Тип накладеного обмеження.
        ///
        /// (Type of the imposed restriction.)
        /// </summary>
        public RestrictionType RestrictionType { get; }

        /// <summary>
        /// Необов’язкова причина накладення обмеження.
        ///
        /// (Optional reason for imposing the restriction.)
        /// </summary>
        public string? Reason { get; }

        // TODO: Після моделювання адміністраторів переглянути ImposedBy:
        // визначити, чи зберігати AdminId, знімок імені адміністратора
        // або обидва значення.

        /// <summary>
        /// Ім’я або позначення ініціатора накладення обмеження:
        /// адміністратора чи системи.
        ///
        /// (Name or designation of the restriction issuer:
        /// an administrator or the system.)
        /// </summary>
        public string ImposedBy { get; }

        /// <summary>
        /// Поточний стан обмеження.
        ///
        /// (Current state of the restriction.)
        /// </summary>
        public RestrictionStatus Status { get; private set; }

        /// <summary>
        /// Дата й час дострокового зняття обмеження.
        /// Має значення лише для стану Revoked.
        ///
        /// (Date and time when the restriction was revoked early.
        /// Has a value only when the restriction is in the Revoked state.)
        /// </summary>
        public DateTimeOffset? RevokedAt { get; private set; }
        #endregion

        #region Creation
        /// <summary>
        /// Заповнює нове активне обмеження та залишає RevokedAt порожнім.
        ///
        /// (Initializes a new active restriction with no RevokedAt value.)
        /// </summary>
        /// <param name="userRestrictionId">
        /// Ідентифікатор обмеження.
        ///
        /// (The restriction identifier.)
        /// </param>
        /// <param name="userId">
        /// Ідентифікатор користувача, якому мають належати дані.
        ///
        /// (The identifier of the user who must own the data.)
        /// </param>
        /// <param name="restrictionRule">
        /// Правило з назвою та тривалістю обмеження.
        ///
        /// (The rule containing the restriction name and duration.)
        /// </param>
        /// <param name="restrictionType">
        /// Тип обмеження або сесії обмежень.
        ///
        /// (The restriction or restriction session type.)
        /// </param>
        /// <param name="imposedBy">
        /// Позначення ініціатора обмеження.
        ///
        /// (The identifier or label of the restriction issuer.)
        /// </param>
        /// <param name="reason">
        /// Причина, що використовується відповідною операцією або діагностикою.
        ///
        /// (The reason used by the corresponding operation or diagnostic.)
        /// </param>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
        private UserRestriction(
            UserRestrictionId userRestrictionId,
            UserId userId,
            RestrictionRule restrictionRule,
            RestrictionType restrictionType,
            string imposedBy,
            string? reason,
            DateTimeOffset now)
            : base(userRestrictionId, now)
        {
            UserId = userId;
            RestrictionRule = restrictionRule;
            RestrictionType = restrictionType;
            Reason = reason;
            ImposedBy = imposedBy;
            Status = RestrictionStatus.Active;
            RevokedAt = null;
        }

        /// <summary>
        /// Перевіряє вхідні дані та створює нове активне обмеження користувача.
        ///
        /// (Validates the input and creates a new active user restriction.)
        /// </summary>
        /// <param name="userId">
        /// Ідентифікатор користувача, на якого накладається обмеження.
        ///
        /// (Identifier of the user on whom the restriction is imposed.)
        /// </param>
        /// <param name="restrictionType">
        /// Тип обмеження.
        ///
        /// (Type of restriction.)
        /// </param>
        /// <param name="restrictionRule">
        /// Правило, що визначає назву та тривалість обмеження.
        ///
        /// (Rule defining the restriction name and duration.)
        /// </param>
        /// <param name="imposedBy">
        /// Ім’я або позначення ініціатора накладення обмеження.
        ///
        /// (Name or designation of the restriction issuer.)
        /// </param>
        /// <param name="reason">
        /// Необов’язкова причина накладення обмеження.
        ///
        /// (Optional reason for imposing the restriction.)
        /// </param>
        /// <param name="now">
        /// Час створення обмеження.
        ///
        /// (Restriction creation time.)
        /// </param>
        /// <returns>
        /// Створене активне обмеження.
        ///
        /// (The newly created active restriction.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Виникає, якщо обов’язкові вхідні дані відсутні
        /// або тип обмеження не підтримується.
        ///
        /// (Thrown when required input values are missing
        /// or the restriction type is unsupported.)
        /// </exception>
        internal static UserRestriction Create(
            UserId userId,
            RestrictionType restrictionType,
            RestrictionRule restrictionRule,
            string imposedBy,
            string? reason,
            DateTimeOffset now)
        {
            DomainGuard.AgainstNull<UserRestriction>(
                OperationType.Create,
                (userId, nameof(userId)),
                (restrictionRule, nameof(restrictionRule))
            );

            DomainGuard.AgainstUndefinedEnum<UserRestriction>(
                OperationType.Create,
                (restrictionType, nameof(restrictionType))
            );

            if (string.IsNullOrWhiteSpace(imposedBy))
            {
                throw DomainDataInconsistencyException.Empty<UserRestriction>(
                    nameof(imposedBy),
                    OperationType.Create
                );
            }

            return new UserRestriction(
                UserRestrictionId.Create(),
                userId,
                restrictionRule,
                restrictionType,
                imposedBy,
                reason,
                now
            );
        }
        #endregion

        #region Restoration
        /// <summary>
        /// Зберігає підготовлені значення без повторної валідації; перевірки виконує
        /// відповідна фабрика.
        ///
        /// (Stores prepared values without revalidating them; the corresponding factory
        /// performs validation.)
        /// </summary>
        /// <param name="userRestrictionId">
        /// Ідентифікатор обмеження.
        ///
        /// (The restriction identifier.)
        /// </param>
        /// <param name="userId">
        /// Ідентифікатор користувача, якому мають належати дані.
        ///
        /// (The identifier of the user who must own the data.)
        /// </param>
        /// <param name="restrictionRule">
        /// Правило з назвою та тривалістю обмеження.
        ///
        /// (The rule containing the restriction name and duration.)
        /// </param>
        /// <param name="restrictionType">
        /// Тип обмеження або сесії обмежень.
        ///
        /// (The restriction or restriction session type.)
        /// </param>
        /// <param name="imposedBy">
        /// Позначення ініціатора обмеження.
        ///
        /// (The identifier or label of the restriction issuer.)
        /// </param>
        /// <param name="reason">
        /// Причина, що використовується відповідною операцією або діагностикою.
        ///
        /// (The reason used by the corresponding operation or diagnostic.)
        /// </param>
        /// <param name="restrictionStatus">
        /// Статус обмеження.
        ///
        /// (The restriction status.)
        /// </param>
        /// <param name="createdAt">
        /// Збережений час створення відповідної сутності.
        ///
        /// (The persisted creation time of the corresponding entity.)
        /// </param>
        /// <param name="revokedAt">
        /// Час відкликання або null, якщо відкликання не виконувалося.
        ///
        /// (The revocation time, or null if no revocation occurred.)
        /// </param>
        private UserRestriction(
            UserRestrictionId userRestrictionId,
            UserId userId,
            RestrictionRule restrictionRule,
            RestrictionType restrictionType,
            string imposedBy,
            string? reason,
            RestrictionStatus restrictionStatus,
            DateTimeOffset createdAt,
            DateTimeOffset? revokedAt)
            : base(userRestrictionId, createdAt)
        {
            UserId = userId;
            RestrictionType = restrictionType;
            RestrictionRule = restrictionRule;
            Reason = reason;
            ImposedBy = imposedBy;
            Status = restrictionStatus;
            RevokedAt = revokedAt;
        }

        /// <summary>
        /// Перевіряє збережені дані та відновлює стан обмеження користувача.
        ///
        /// (Validates persisted data and restores the user restriction state.)
        /// </summary>
        /// <param name="userRestrictionId">
        /// Збережений ідентифікатор обмеження.
        ///
        /// (The persisted restriction identifier.)
        /// </param>
        /// <param name="userId">
        /// Ідентифікатор користувача, якому належить обмеження.
        ///
        /// (Identifier of the user who owns the restriction.)
        /// </param>
        /// <param name="restrictionRule">
        /// Відновлене правило обмеження.
        ///
        /// (The restored restriction rule.)
        /// </param>
        /// <param name="restrictionType">
        /// Збережений тип обмеження.
        ///
        /// (The persisted restriction type.)
        /// </param>
        /// <param name="imposedBy">
        /// Збережене ім’я або позначення ініціатора накладення обмеження.
        ///
        /// (The persisted name or designation of the restriction issuer.)
        /// </param>
        /// <param name="reason">
        /// Збережена необов’язкова причина накладення обмеження.
        ///
        /// (The persisted optional reason for imposing the restriction.)
        /// </param>
        /// <param name="restrictionStatus">
        /// Збережений статус обмеження.
        ///
        /// (The persisted restriction status.)
        /// </param>
        /// <param name="createdAt">
        /// Збережений час створення обмеження.
        ///
        /// (The persisted restriction creation time.)
        /// </param>
        /// <param name="revokedAt">
        /// Збережений час дострокового зняття або null,
        /// якщо обмеження не перебуває у стані Revoked.
        ///
        /// (The persisted revocation time, or null
        /// when the restriction is not in the Revoked state.)
        /// </param>
        /// <returns>
        /// Відновлене обмеження користувача.
        ///
        /// (The restored user restriction.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Виникає, якщо обов’язкові збережені дані відсутні,
        /// значення переліків не підтримуються або час зняття
        /// передує часу створення обмеження.
        ///
        /// (Thrown when required persisted values are missing,
        /// enum values are unsupported, or the revocation time
        /// precedes the restriction creation time.)
        /// </exception>
        /// <exception cref="DomainInvariantViolationException">
        /// Виникає, якщо статус обмеження не узгоджується
        /// з наявністю часу дострокового зняття.
        ///
        /// (Thrown when the restriction status is inconsistent
        /// with the presence of a revocation timestamp.)
        /// </exception>
        public static UserRestriction Restore(
            UserRestrictionId userRestrictionId,
            UserId userId,
            RestrictionRule restrictionRule,
            RestrictionType restrictionType,
            string imposedBy,
            string? reason,
            RestrictionStatus restrictionStatus,
            DateTimeOffset createdAt,
            DateTimeOffset? revokedAt)
        {
            DomainGuard.AgainstNull<UserRestriction>(
                OperationType.Restore,
                (userRestrictionId, nameof(userRestrictionId)),
                (userId, nameof(userId)),
                (restrictionRule, nameof(restrictionRule))
            );

            if (string.IsNullOrWhiteSpace(imposedBy))
            {
                throw DomainDataInconsistencyException.Empty<UserRestriction>(
                    nameof(imposedBy),
                    OperationType.Restore
                );
            }

            ValidateState(restrictionType, restrictionStatus, createdAt, revokedAt, OperationType.Restore);

            return new UserRestriction(
                userRestrictionId,
                userId,
                restrictionRule,
                restrictionType,
                imposedBy,
                reason,
                restrictionStatus,
                createdAt,
                revokedAt
            );
        }
        #endregion

        #region Behavior (Complete)
        /// <summary>
        /// Перевіряє, що час не передує створенню та обмеження перебуває в Active для
        /// переходу в Completed.
        ///
        /// (Checks that time is not before creation and the restriction is Active before
        /// transitioning to Completed.)
        /// </summary>
        /// <remarks>
        /// Рішення про завершення за часом належить сценарію сесії з її сумарною
        /// тривалістю, а не цьому обмеженню.
        ///
        /// (The session flow decides when completion is due using its cumulative
        /// duration; this restriction does not decide that deadline.)
        /// </remarks>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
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
        internal void ValidateCanComplete(DateTimeOffset now)
        {
            EnsureActiveRestrictionState(now, RestrictionStatus.Completed);
        }

        /// <summary>
        /// Після перевірки активного стану переводить обмеження в Completed без
        /// встановлення RevokedAt.
        ///
        /// (After validating Active state, transitions the restriction to Completed
        /// without setting RevokedAt.)
        /// </summary>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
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
        internal void MarkAsCompleted(DateTimeOffset now)
        {
            TransitionFromActive(RestrictionStatus.Completed, now);
        }
        #endregion

        #region Behavior (Revoke)
        /// <summary>
        /// Без зміни стану перевіряє часову межу та Active перед відкликанням обмеження.
        ///
        /// (Without changing state, checks the time boundary and Active status before
        /// restriction revocation.)
        /// </summary>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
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
        internal void ValidateRevocation(DateTimeOffset now)
        {
            EnsureActiveRestrictionState(now, RestrictionStatus.Revoked);
        }

        /// <summary>
        /// Після перевірки активного стану встановлює Revoked і час RevokedAt.
        ///
        /// (After validating Active state, sets Revoked and the RevokedAt time.)
        /// </summary>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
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
        internal void MarkAsRevoke(DateTimeOffset now)
        {
            TransitionFromActive(RestrictionStatus.Revoked, now);
        }
        #endregion

        #region Helpers
        /// <summary>
        /// Перевіряє час відносно CreatedAt, визначеність поточного статусу та його
        /// відповідність Active.
        ///
        /// (Checks time against CreatedAt, validates the current status, and requires
        /// Active.)
        /// </summary>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
        /// <param name="restrictionStatus">
        /// Статус обмеження.
        ///
        /// (The restriction status.)
        /// </param>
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
        private void EnsureActiveRestrictionState(DateTimeOffset now, RestrictionStatus restrictionStatus)
        {
            DomainGuard.AgainstEarlierThan<UserRestriction>(
               OperationType.Update,
               (now, nameof(now)),
               (CreatedAt, nameof(CreatedAt))
            );

            DomainGuard.AgainstUndefinedEnum<UserRestriction>(
                OperationType.Update,
                (Status, nameof(Status))
            );

            if (Status == RestrictionStatus.Active)
            {
                return;
            }

            throw DomainInvariantViolationException.BrokenState<UserRestriction>(
                $"Only an active restriction can transition to the '{restrictionStatus.ToString()}' state.",
                new Dictionary<string, object?>
                {
                    ["RestrictionId"] = Id.Value,
                    ["RestrictionType"] = RestrictionType,
                    ["RestrictionStatus"] = Status
                },
                OperationType.Update
            );
        }

        /// <summary>
        /// Виконує дозволений перехід з Active: у Revoked із часом відкликання або у
        /// Completed.
        ///
        /// (Performs an allowed transition from Active: to Revoked with its revocation
        /// time, or to Completed.)
        /// </summary>
        /// <param name="targetStatus">
        /// Цільовий статус переходу.
        ///
        /// (The target transition status.)
        /// </param>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
        /// <exception cref="DomainDataInconsistencyException">
        /// Час операції передує CreatedAt, поточний статус не визначений або цільовий
        /// статус не є Revoked чи Completed.
        ///
        /// (The operation time precedes CreatedAt, the current status is undefined, or
        /// the target status is neither Revoked nor Completed.)
        /// </exception>
        /// <exception cref="DomainInvariantViolationException">
        /// Поточна сутність не перебуває у стані Active.
        ///
        /// (The current entity is not in the Active state.)
        /// </exception>
        private void TransitionFromActive(RestrictionStatus targetStatus, DateTimeOffset now)
        {
            EnsureActiveRestrictionState(now, targetStatus);

            switch (targetStatus)
            {
                case RestrictionStatus.Revoked:
                    Status = RestrictionStatus.Revoked;
                    RevokedAt = now;
                    break;

                case RestrictionStatus.Completed:
                    Status = RestrictionStatus.Completed;
                    break;

                default:
                    throw DomainDataInconsistencyException.ValueOutOfRange<UserRestriction>(
                        nameof(targetStatus),
                        targetStatus,
                        OperationType.Update
                    );
            }
        }
        #endregion

        #region Validation
        /// <summary>
        /// Перевіряє консистентність відновленого стану обмеження.
        ///
        /// (Validates the consistency of the restored restriction state.)
        /// </summary>
        /// <param name="restrictionType">
        /// Тип обмеження або сесії обмежень.
        ///
        /// (The restriction or restriction session type.)
        /// </param>
        /// <param name="restrictionStatus">
        /// Статус обмеження.
        ///
        /// (The restriction status.)
        /// </param>
        /// <param name="createdAt">
        /// Збережений час створення відповідної сутності.
        ///
        /// (The persisted creation time of the corresponding entity.)
        /// </param>
        /// <param name="revokedAt">
        /// Час відкликання або null, якщо відкликання не виконувалося.
        ///
        /// (The revocation time, or null if no revocation occurred.)
        /// </param>
        /// <param name="operationType">
        /// Тип доменної операції для діагностики.
        ///
        /// (The domain operation type used in diagnostics.)
        /// </param>
        private static void ValidateState(
            RestrictionType restrictionType,
            RestrictionStatus restrictionStatus,
            DateTimeOffset createdAt,
            DateTimeOffset? revokedAt,
            OperationType operationType)
        {
            DomainGuard.AgainstUndefinedEnum<UserRestriction>(
                operationType,
                (restrictionType, nameof(restrictionType)),
                (restrictionStatus, nameof(restrictionStatus))
            );

            if (revokedAt is not null)
            {
                DomainGuard.AgainstEarlierThan<UserRestriction>(
                    operationType,
                    (revokedAt.Value, nameof(revokedAt)),
                    (createdAt, nameof(createdAt))
                );
            }

            bool isValidState = (restrictionStatus, revokedAt) switch
            {
                (RestrictionStatus.Active, null) => true,
                (RestrictionStatus.Completed, null) => true,
                (RestrictionStatus.Revoked, not null) => true,
                _ => false
            };

            if (!isValidState)
            {
                throw DomainInvariantViolationException.BrokenState<UserRestriction>(
                    $"Inconsistent restriction state: " +
                    $"fields '{nameof(revokedAt)}' and '{nameof(restrictionStatus)}' are not consistent!",
                    new Dictionary<string, object?>
                    {
                        ["RestrictionStatus"] = restrictionStatus,
                        ["RevokedAt"] = revokedAt
                    },
                    operationType
                );
            }
        }
        #endregion
    }
}
