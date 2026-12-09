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
        internal void ValidateCanComplete(DateTimeOffset now)
        {
            EnsureActiveRestrictionState(now, RestrictionStatus.Completed);
        }

        internal void MarkAsCompleted(DateTimeOffset now)
        {
            TransitionFromActive(RestrictionStatus.Completed, now);
        }
        #endregion

        #region Behavior (Revoke)
        internal void ValidateRevocation(DateTimeOffset now)
        {
            EnsureActiveRestrictionState(now, RestrictionStatus.Revoked);
        }

        internal void MarkAsRevoke(DateTimeOffset now)
        {
            TransitionFromActive(RestrictionStatus.Revoked, now);
        }
        #endregion

        #region Behavior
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

        #region Guard
        /// <summary>
        /// Перевіряє консистентність відновленого стану обмеження.
        ///
        /// (Validates the consistency of the restored restriction state.)
        /// </summary>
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
