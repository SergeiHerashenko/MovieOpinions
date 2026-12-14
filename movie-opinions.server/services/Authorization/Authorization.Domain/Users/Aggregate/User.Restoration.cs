using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Guard;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Common.ValueObjects.PasswordUser;
using Authorization.Domain.Users.Contracts;
using Authorization.Domain.Users.Entities.UsersDeletion;
using Authorization.Domain.Users.Entities.UsersDeletion.Enums;
using Authorization.Domain.Users.Entities.UsersPasswordReset;
using Authorization.Domain.Users.Entities.UsersPasswordReset.Enums;
using Authorization.Domain.Users.Entities.UsersPendingAction;
using Authorization.Domain.Users.Entities.UsersPendingAction.Enums;
using Authorization.Domain.Users.Entities.UsersRefreshToken;
using Authorization.Domain.Users.Entities.UsersRefreshToken.Enums;
using Authorization.Domain.Users.Entities.UsersRestriction;
using Authorization.Domain.Users.Entities.UsersRestriction.Enums;
using Authorization.Domain.Users.Entities.UsersRestrictionSession;
using Authorization.Domain.Users.Enums;
using Authorization.Domain.Users.ValueObjects;

namespace Authorization.Domain.Users.Aggregate
{
    public partial class User
    {
        /// <summary>
        /// Поріг системного бану: третя невдала перевірка пароля.
        ///
        /// (The system-ban threshold: the third failed password verification.)
        /// </summary>
        private const int MAX_FAILED_ATTEMPTS = 3;

        #region Restoration
        /// <summary>
        /// Заповнює агрегат перевіреним станом зі сховища
        /// без створення доменних подій.
        ///
        /// (Populates the aggregate from validated stored state
        /// without recording domain events.)
        /// </summary>
        /// <param name="userId">
        /// Ідентифікатор користувача, якому мають належати дані.
        ///
        /// (The identifier of the user who must own the data.)
        /// </param>
        /// <param name="createdAt">
        /// Збережений час створення відповідної сутності.
        ///
        /// (The persisted creation time of the corresponding entity.)
        /// </param>
        /// <param name="login">
        /// Логін, використаний у відповідній операції.
        ///
        /// (The login used by the corresponding operation.)
        /// </param>
        /// <param name="password">
        /// Доменне представлення хешованого пароля.
        ///
        /// (The domain representation of the hashed password.)
        /// </param>
        /// <param name="role">
        /// Збережена роль користувача.
        ///
        /// (The persisted user role.)
        /// </param>
        /// <param name="updatedAt">
        /// Час останньої зміни агрегату, включно з дочірніми сутностями, або null до
        /// першої зміни.
        ///
        /// (The last aggregate modification time, including child changes, or null before
        /// the first modification.)
        /// </param>
        /// <param name="lastLoginAt">
        /// Час останнього успішного входу або null, якщо входу ще не було.
        ///
        /// (The last successful sign-in time, or null if no sign-in has occurred.)
        /// </param>
        /// <param name="failedPasswordAttempts">
        /// Лічильник невдалих перевірок пароля до застосування системного бану.
        ///
        /// (The failed password verification count before a system ban is applied.)
        /// </param>
        /// <param name="restrictions">
        /// Обмеження, що перевіряються або обробляються.
        ///
        /// (The restrictions to validate or process.)
        /// </param>
        /// <param name="restrictionSessions">
        /// Поточні сесії обмежень агрегату.
        ///
        /// (The current aggregate restriction sessions.)
        /// </param>
        /// <param name="refreshTokens">
        /// Поточні refresh-токени агрегату зі збереженим статусом Active.
        ///
        /// (The current aggregate refresh tokens with persisted Active status.)
        /// </param>
        /// <param name="pendingAction">
        /// Поточна відкладена дія або null, якщо її немає.
        ///
        /// (The current pending action, or null if absent.)
        /// </param>
        /// <param name="deletion">
        /// Запис видалення користувача.
        ///
        /// (The user deletion record.)
        /// </param>
        /// <param name="userPasswordReset">
        /// Поточний запит скидання пароля.
        ///
        /// (The current password reset request.)
        /// </param>
        private User(
            UserId userId,
            DateTimeOffset createdAt,
            Login login,
            Password password,
            Role role,
            DateTimeOffset? updatedAt,
            DateTimeOffset? lastLoginAt,
            int failedPasswordAttempts,
            IEnumerable<UserRestriction> restrictions,
            IEnumerable<UserRestrictionSession> restrictionSessions,
            IEnumerable<UserRefreshToken> refreshTokens,
            UserPendingAction? pendingAction,
            UserDeletion? deletion,
            UserPasswordReset? userPasswordReset)
            : base(userId, createdAt)
        {
            Login = login;
            Password = password;
            Role = role;
            UpdatedAt = updatedAt;
            LastLoginAt = lastLoginAt;
            FailedPasswordAttempts = failedPasswordAttempts;
            _restrictionSessions = restrictionSessions.ToList();
            _restrictions = restrictions.ToList();
            _refreshTokens = refreshTokens.ToList();
            _deletion = deletion;
            _action = pendingAction;
            _resetPassword = userPasswordReset;
        }

        /// <summary>
        /// Перевіряє переданий стан і відновлює агрегат користувача
        /// зі збережених даних.
        ///
        /// Перевіряє базові значення, часові межі, належність
        /// пов’язаних об’єктів користувачу та узгодженість
        /// обмежень із відповідними сесіями.
        ///
        /// Не створює доменних подій.
        ///
        /// (Validates the supplied state and restores the user aggregate
        /// from stored data.
        ///
        /// Checks core values, timestamp boundaries, ownership
        /// of related objects, and consistency between restrictions
        /// and their corresponding sessions.
        ///
        /// Does not record domain events.)
        /// </summary>
        /// <param name="userId">
        /// Збережений ідентифікатор користувача.
        ///
        /// (Stored user identifier.)
        /// </param>
        /// <param name="createdAt">
        /// Час створення користувача.
        ///
        /// (User creation time.)
        /// </param>
        /// <param name="login">
        /// Збережений логін користувача.
        ///
        /// (Stored user login.)
        /// </param>
        /// <param name="password">
        /// Збережений пароль у вигляді хешу.
        ///
        /// (Stored password represented by its hash.)
        /// </param>
        /// <param name="role">
        /// Збережена роль користувача.
        ///
        /// (Stored user role.)
        /// </param>
        /// <param name="updatedAt">
        /// Час останнього оновлення користувача, якщо він є.
        ///
        /// (Last user update time, if present.)
        /// </param>
        /// <param name="lastLoginAt">
        /// Час останнього входу користувача, якщо він є.
        ///
        /// (Last user login time, if present.)
        /// </param>
        /// <param name="failedPasswordAttempts">
        /// Збережена кількість невдалих спроб введення пароля.
        ///
        /// (Stored number of failed password attempts.)
        /// </param>
        /// <param name="restrictions">
        /// Активні обмеження користувача.
        ///
        /// (Active user restrictions.)
        /// </param>
        /// <param name="restrictionSessions">
        /// Сесії обмежень користувача.
        ///
        /// (User restriction sessions.)
        /// </param>
        /// <param name="refreshTokens">
        /// Refresh-токени користувача з активним статусом.
        ///
        /// (User refresh tokens with an active status.)
        /// </param>
        /// <param name="pendingAction">
        /// Поточна незавершена дія або null, якщо вона відсутня.
        ///
        /// (Current pending action, or null when no action is present.)
        /// </param>
        /// <param name="deletion">
        /// Запис про виконане видалення або null, якщо він відсутній.
        ///
        /// (Completed deletion record, or null when no record is present.)
        /// </param>
        /// <returns>
        /// Відновлений агрегат користувача.
        ///
        /// (Restored user aggregate.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Виникає, якщо обов’язкове збережене значення відсутнє,
        /// роль не підтримується, кількість невдалих спроб виходить
        /// за допустимі межі, пов’язаний об’єкт був створений
        /// раніше за користувача або час оновлення користувача передує
        /// відомій даті створення чи оновлення пов’язаної сутності.
        ///
        /// (Thrown when a required stored value is missing,
        /// the role is unsupported, the failed password attempt count
        /// is outside the allowed range, a related object was created
        /// before the user, or the user update time precedes a known
        /// creation or update timestamp of a related entity.)
        /// </exception>
        /// <exception cref="DomainInvariantViolationException">
        /// Виникає, якщо часові позначки користувача неузгоджені,
        /// необхідний час оновлення відсутній або пов’язані об’єкти
        /// порушують вимоги до складу колекцій, належності користувачу,
        /// статусів чи взаємної узгодженості.
        ///
        /// (Thrown when user timestamps are inconsistent,
        /// a required update timestamp is missing, or related objects
        /// violate requirements for collection contents, ownership,
        /// statuses, or mutual consistency.)
        /// </exception>
        /// <param name="userPasswordReset">
        /// Поточний запит скидання пароля.
        ///
        /// (The current password reset request.)
        /// </param>
        /// <remarks>
        /// Відновлення не додає DomainEvents або AggregateChanges. Поточні дочірні записи
        /// зі статусом Active можуть мати завершений за часом строк; доступ визначається
        /// окремими часовими перевірками.
        ///
        /// (Restoration adds no DomainEvents or AggregateChanges. Current child records
        /// with Active status may have an elapsed lifetime; separate time checks
        /// determine access.)
        /// </remarks>
        public static User Restore(
            UserId userId,
            DateTimeOffset createdAt,
            Login login,
            Password password,
            Role role,
            DateTimeOffset? updatedAt,
            DateTimeOffset? lastLoginAt,
            int failedPasswordAttempts,
            IEnumerable<UserRestriction> restrictions,
            IEnumerable<UserRestrictionSession> restrictionSessions,
            IEnumerable<UserRefreshToken> refreshTokens,
            UserPendingAction? pendingAction,
            UserDeletion? deletion,
            UserPasswordReset? userPasswordReset)
        {
            DomainGuard.AgainstNull<User>(
                OperationType.Restore,
                (userId, nameof(userId)),
                (login, nameof(login)),
                (password, nameof(password)),
                (restrictions, nameof(restrictions)),
                (restrictionSessions, nameof(restrictionSessions)),
                (refreshTokens, nameof(refreshTokens))
            );

            var restrictionData = restrictions.ToArray();
            var restrictionSessionData = restrictionSessions.ToArray();
            var refreshTokenData = refreshTokens.ToArray();

            ValidateCoreState(role, failedPasswordAttempts);

            ValidateUserTimestamps(createdAt, updatedAt, lastLoginAt);

            ValidateRestrictions(userId, createdAt, restrictionData);

            ValidateRestrictionSessions(userId, createdAt, restrictionSessionData);

            ValidateRestrictionConsistency(restrictionData, restrictionSessionData);

            ValidateRefreshTokens(userId, createdAt, refreshTokenData);

            ValidatePendingAction(userId, createdAt, pendingAction);

            ValidateDeletion(userId, createdAt, deletion);

            ValidatePasswordReset(userId, createdAt, userPasswordReset);

            ValidateDeletedUserConsistency(
                userId,
                login,
                lastLoginAt,
                refreshTokenData,
                pendingAction,
                deletion,
                userPasswordReset
            );

            ValidateRefreshTokensAgainstBan(userId, restrictionSessionData, refreshTokenData);

            ValidateAggregateUpdateConsistency(
                userId,
                updatedAt,
                failedPasswordAttempts,
                restrictionData,
                restrictionSessionData,
                refreshTokenData,
                pendingAction,
                deletion,
                userPasswordReset
            );

            ValidateActivitiesAgainstCurrentBan(
                userId,
                lastLoginAt,
                restrictionSessionData,
                pendingAction,
                userPasswordReset
            );

            return new User(
                userId,
                createdAt,
                login,
                password,
                role,
                updatedAt,
                lastLoginAt,
                failedPasswordAttempts,
                restrictionData,
                restrictionSessionData,
                refreshTokenData,
                pendingAction,
                deletion,
                userPasswordReset
            );
        }
        #endregion

        #region Validation
        /// <summary>
        /// Перевіряє визначеність ролі та межі лічильника невдалих спроб: від нуля
        /// включно до порогу бану невключно.
        ///
        /// (Validates that the role is defined and the failed-attempt count is at least
        /// zero and below the ban threshold.)
        /// </summary>
        /// <param name="role">
        /// Збережена роль користувача.
        ///
        /// (The persisted user role.)
        /// </param>
        /// <param name="failedPasswordAttempts">
        /// Лічильник невдалих перевірок пароля до застосування системного бану.
        ///
        /// (The failed password verification count before a system ban is applied.)
        /// </param>
        /// <exception cref="DomainDataInconsistencyException">
        /// Роль не визначена в enum або лічильник виходить за допустимі межі.
        ///
        /// (The role is undefined or the count is outside the allowed range.)
        /// </exception>
        private static void ValidateCoreState(Role role, int failedPasswordAttempts)
        {
            DomainGuard.AgainstUndefinedEnum<User>(
                OperationType.Restore,
                (role, nameof(role))
            );

            if (failedPasswordAttempts is < 0 or >= MAX_FAILED_ATTEMPTS)
            {
                throw DomainDataInconsistencyException.ValueOutOfRange<User>(
                    nameof(failedPasswordAttempts),
                    failedPasswordAttempts,
                    OperationType.Restore,
                    context: new Dictionary<string, object>
                    {
                        ["FailedPasswordAttempts"] = failedPasswordAttempts,
                        ["MaximumFailedPasswordAttempts"] = MAX_FAILED_ATTEMPTS
                    }
                );
            }
        }

        /// <summary>
        /// Перевіряє порядок часових позначок користувача: CreatedAt, LastLoginAt і
        /// UpdatedAt та наявність UpdatedAt після входу.
        ///
        /// (Validates ordering of the user timestamps CreatedAt, LastLoginAt, and
        /// UpdatedAt, including the required update time after sign-in.)
        /// </summary>
        /// <param name="createdAt">
        /// Збережений час створення відповідної сутності.
        ///
        /// (The persisted creation time of the corresponding entity.)
        /// </param>
        /// <param name="updatedAt">
        /// Час останньої зміни агрегату, включно з дочірніми сутностями, або null до
        /// першої зміни.
        ///
        /// (The last aggregate modification time, including child changes, or null before
        /// the first modification.)
        /// </param>
        /// <param name="lastLoginAt">
        /// Час останнього успішного входу або null, якщо входу ще не було.
        ///
        /// (The last successful sign-in time, or null if no sign-in has occurred.)
        /// </param>
        /// <exception cref="DomainInvariantViolationException">
        /// Збережені дані порушують перевірювану узгодженість агрегату.
        ///
        /// (Persisted data violates the aggregate consistency being checked.)
        /// </exception>
        private static void ValidateUserTimestamps(
            DateTimeOffset createdAt,
            DateTimeOffset? updatedAt,
            DateTimeOffset? lastLoginAt)
        {
            if (updatedAt is not null && updatedAt < createdAt)
            {
                throw DomainInvariantViolationException.BrokenState<User>(
                    "UpdatedAt must not be earlier than CreatedAt.",
                    new Dictionary<string, object?>
                    {
                        ["UpdatedAt"] = updatedAt,
                        ["CreatedAt"] = createdAt
                    },
                    OperationType.Restore
                );
            }

            if (lastLoginAt is not null && lastLoginAt < createdAt)
            {
                throw DomainInvariantViolationException.BrokenState<User>(
                    "LastLoginAt must not be earlier than CreatedAt.",
                    new Dictionary<string, object?>
                    {
                        ["LastLoginAt"] = lastLoginAt,
                        ["CreatedAt"] = createdAt
                    },
                    OperationType.Restore
                );
            }

            if (lastLoginAt is not null && updatedAt is null)
            {
                throw DomainInvariantViolationException.BrokenState<User>(
                    "UpdatedAt must be set when LastLoginAt is set.",
                    new Dictionary<string, object?>
                    {
                        ["CreatedAt"] = createdAt,
                        ["UpdatedAt"] = updatedAt,
                        ["LastLoginAt"] = lastLoginAt
                    },
                    OperationType.Restore
                );
            }

            if (lastLoginAt is not null && updatedAt < lastLoginAt)
            {
                throw DomainInvariantViolationException.BrokenState<User>(
                    "UpdatedAt must not be earlier than LastLoginAt.",
                    new Dictionary<string, object?>
                    {
                        ["UpdatedAt"] = updatedAt,
                        ["LastLoginAt"] = lastLoginAt
                    },
                    OperationType.Restore
                );
            }
        }

        /// <summary>
        /// Перевіряє непорожність елементів, відсутність дублікатів, належність
        /// користувачу, час створення та статус Active поточних обмежень.
        ///
        /// (Validates non-null entries, uniqueness, ownership, creation times, and Active
        /// status of current restrictions.)
        /// </summary>
        /// <param name="userId">
        /// Ідентифікатор користувача, якому мають належати дані.
        ///
        /// (The identifier of the user who must own the data.)
        /// </param>
        /// <param name="userCreatedAt">
        /// Збережений час створення відповідної сутності.
        ///
        /// (The persisted creation time of the corresponding entity.)
        /// </param>
        /// <param name="restrictions">
        /// Обмеження, що перевіряються або обробляються.
        ///
        /// (The restrictions to validate or process.)
        /// </param>
        /// <exception cref="DomainDataInconsistencyException">
        /// Збережений час порушує перевірювану нижню часову межу.
        ///
        /// (A persisted timestamp violates the checked lower time boundary.)
        /// </exception>
        /// <exception cref="DomainInvariantViolationException">
        /// Збережені дані порушують перевірювану узгодженість агрегату.
        ///
        /// (Persisted data violates the aggregate consistency being checked.)
        /// </exception>
        private static void ValidateRestrictions(
            UserId userId,
            DateTimeOffset userCreatedAt,
            IReadOnlyCollection<UserRestriction> restrictions)
        {
            var nullRestrictionCount = restrictions.Count(x => x is null);

            if (nullRestrictionCount > 0)
            {
                throw DomainInvariantViolationException.BrokenState<User>(
                    "The active restriction collection contains null elements.",
                    new Dictionary<string, object?>
                    {
                        ["UserId"] = userId.Value,
                        ["RestrictionCount"] = restrictions.Count,
                        ["NullRestrictionCount"] = nullRestrictionCount
                    },
                    OperationType.Restore
                );
            }

            var duplicateRestrictionIds = restrictions
                .GroupBy(x => x.Id)
                .Where(group => group.Count() > 1)
                .Select(group => group.Key.Value)
                .ToArray();

            if (duplicateRestrictionIds.Length > 0)
            {
                throw DomainInvariantViolationException.BrokenState<User>(
                    "The active restriction collection contains duplicate identifiers.",
                    new Dictionary<string, object?>
                    {
                        ["UserId"] = userId.Value,
                        ["RestrictionCount"] = restrictions.Count,
                        ["DuplicateRestrictionIds"] = duplicateRestrictionIds
                    },
                    OperationType.Restore
                );
            }

            foreach (var restriction in restrictions)
            {
                EnsureOwnedByUser(
                    userId,
                    restriction
                );

                if (restriction.Status != RestrictionStatus.Active)
                {
                    throw DomainInvariantViolationException.BrokenState<User>(
                        "Only active restrictions can be restored in the user's active restriction collection.",
                        new Dictionary<string, object?>
                        {
                            ["UserId"] = userId.Value,
                            ["RestrictionId"] = restriction.Id.Value,
                            ["RestrictionType"] = restriction.RestrictionType,
                            ["ExpectedRestrictionStatus"] = RestrictionStatus.Active,
                            ["ActualRestrictionStatus"] = restriction.Status
                        },
                        OperationType.Restore
                    );
                }

                DomainGuard.AgainstEarlierThan<User>(
                    OperationType.Restore,
                    (restriction.CreatedAt, nameof(restriction.CreatedAt)),
                    (userCreatedAt, nameof(userCreatedAt))
                );
            }
        }

        /// <summary>
        /// Перевіряє непорожність елементів, унікальність ідентифікаторів і типів,
        /// належність та час створення сесій обмежень.
        ///
        /// (Validates non-null entries, unique identifiers and types, ownership, and
        /// creation times of restriction sessions.)
        /// </summary>
        /// <param name="userId">
        /// Ідентифікатор користувача, якому мають належати дані.
        ///
        /// (The identifier of the user who must own the data.)
        /// </param>
        /// <param name="userCreatedAt">
        /// Збережений час створення відповідної сутності.
        ///
        /// (The persisted creation time of the corresponding entity.)
        /// </param>
        /// <param name="restrictionSessions">
        /// Поточні сесії обмежень агрегату.
        ///
        /// (The current aggregate restriction sessions.)
        /// </param>
        /// <exception cref="DomainDataInconsistencyException">
        /// Збережений час порушує перевірювану нижню часову межу.
        ///
        /// (A persisted timestamp violates the checked lower time boundary.)
        /// </exception>
        /// <exception cref="DomainInvariantViolationException">
        /// Збережені дані порушують перевірювану узгодженість агрегату.
        ///
        /// (Persisted data violates the aggregate consistency being checked.)
        /// </exception>
        private static void ValidateRestrictionSessions(
            UserId userId,
            DateTimeOffset userCreatedAt,
            IReadOnlyCollection<UserRestrictionSession> restrictionSessions)
        {
            var nullSessionCount = restrictionSessions.Count(x => x is null);

            if (nullSessionCount > 0)
            {
                throw DomainInvariantViolationException.BrokenState<User>(
                    "The restriction session collection contains null elements.",
                    new Dictionary<string, object?>
                    {
                        ["UserId"] = userId.Value,
                        ["RestrictionSessionCount"] = restrictionSessions.Count,
                        ["NullRestrictionSessionCount"] = nullSessionCount
                    },
                    OperationType.Restore
                );
            }

            var duplicateSessionIds = restrictionSessions
                .GroupBy(x => x.Id)
                .Where(group => group.Count() > 1)
                .Select(group => group.Key.Value)
                .ToArray();

            if (duplicateSessionIds.Length > 0)
            {
                throw DomainInvariantViolationException.BrokenState<User>(
                    "The restriction session collection contains duplicate identifiers.",
                    new Dictionary<string, object?>
                    {
                        ["UserId"] = userId.Value,
                        ["RestrictionSessionCount"] = restrictionSessions.Count,
                        ["DuplicateRestrictionSessionIds"] = duplicateSessionIds
                    },
                    OperationType.Restore
                );
            }

            var duplicateSessionTypes = restrictionSessions
                .GroupBy(x => x.RestrictionType)
                .Where(group => group.Count() > 1)
                .Select(group => group.Key)
                .ToArray();

            if (duplicateSessionTypes.Length > 0)
            {
                throw DomainInvariantViolationException.BrokenState<User>(
                    "The user contains more than one restriction session of the same type.",
                    new Dictionary<string, object?>
                    {
                        ["UserId"] = userId.Value,
                        ["DuplicateRestrictionTypes"] = duplicateSessionTypes,
                        ["RestrictionSessionCount"] = restrictionSessions.Count
                    },
                    OperationType.Restore
                );
            }

            foreach (var session in restrictionSessions)
            {
                EnsureOwnedByUser(
                    userId,
                    session
                );

                DomainGuard.AgainstEarlierThan<User>(
                    OperationType.Restore,
                    (session.CreatedAt, nameof(session.CreatedAt)),
                    (userCreatedAt, nameof(userCreatedAt))
                );
            }
        }

        /// <summary>
        /// Зіставляє поточні обмеження із сесіями: типи, точний набір ідентифікаторів,
        /// суму тривалостей та часові межі створення обмежень.
        ///
        /// (Matches current restrictions to sessions by type, exact identifier set,
        /// duration sum, and restriction creation time boundaries.)
        /// </summary>
        /// <param name="restrictions">
        /// Обмеження, що перевіряються або обробляються.
        ///
        /// (The restrictions to validate or process.)
        /// </param>
        /// <param name="restrictionSessions">
        /// Поточні сесії обмежень агрегату.
        ///
        /// (The current aggregate restriction sessions.)
        /// </param>
        /// <exception cref="DomainInvariantViolationException">
        /// Збережені дані порушують перевірювану узгодженість агрегату.
        ///
        /// (Persisted data violates the aggregate consistency being checked.)
        /// </exception>
        private static void ValidateRestrictionConsistency(
            IReadOnlyCollection<UserRestriction> restrictions,
            IReadOnlyCollection<UserRestrictionSession> restrictionSessions)
        {
            var restrictionsByType = restrictions
                .GroupBy(x => x.RestrictionType)
                .ToDictionary(
                    group => group.Key,
                    group => group.ToArray()
                );

            var sessionsByType = restrictionSessions
                .ToDictionary(x => x.RestrictionType);

            var restrictionTypes = restrictionsByType.Keys.ToHashSet();
            var sessionTypes = sessionsByType.Keys.ToHashSet();

            if (!restrictionTypes.SetEquals(sessionTypes))
            {
                throw DomainInvariantViolationException.BrokenState<User>(
                    "The active restriction types do not exactly match " +
                    "the restriction session types.",
                    new Dictionary<string, object?>
                    {
                        ["RestrictionTypes"] = restrictionTypes.ToArray(),
                        ["SessionTypes"] = sessionTypes.ToArray(),
                        ["RestrictionTypesWithoutSession"] = restrictionTypes
                            .Except(sessionTypes)
                            .ToArray(),
                        ["SessionTypesWithoutRestrictions"] = sessionTypes
                            .Except(restrictionTypes)
                            .ToArray()
                    },
                    OperationType.Restore
                );
            }

            foreach (var (restrictionType, restrictionGroup) in restrictionsByType)
            {
                var session = sessionsByType[restrictionType];

                var restrictionIds = restrictionGroup
                    .Select(x => x.Id)
                    .ToArray();

                if (!session.ContainsExactly(restrictionIds))
                {
                    throw DomainInvariantViolationException.BrokenState<User>(
                        "The restriction session identifiers do not exactly match " +
                        "the active restrictions of its type.",
                        new Dictionary<string, object?>
                        {
                            ["SessionId"] = session.Id.Value,
                            ["RestrictionType"] = restrictionType,
                            ["AggregateRestrictionIds"] = restrictionIds
                                .Select(x => x.Value)
                                .ToArray(),
                            ["SessionRestrictionIds"] = session.ActiveRestrictionIds
                                .Select(x => x.Value)
                                .ToArray()
                        },
                        OperationType.Restore
                    );
                }

                var expectedTotalBlockedMinutes = restrictionGroup
                    .Sum(x => x.RestrictionRule.DurationMinutes);

                if (session.TotalBlockedMinutes != expectedTotalBlockedMinutes)
                {
                    throw DomainInvariantViolationException.BrokenState<User>(
                        "The restriction session total blocked duration does not match " +
                        "the duration of its active restrictions.",
                        new Dictionary<string, object?>
                        {
                            ["SessionId"] = session.Id.Value,
                            ["RestrictionType"] = restrictionType,
                            ["ExpectedTotalBlockedMinutes"] = expectedTotalBlockedMinutes,
                            ["ActualTotalBlockedMinutes"] = session.TotalBlockedMinutes,
                            ["RestrictionCount"] = restrictionGroup.Length
                        },
                        OperationType.Restore
                    );
                }

                var restrictionsCreatedBeforeSession = restrictionGroup
                    .Where(x => x.CreatedAt < session.CreatedAt)
                    .ToArray();

                if (restrictionsCreatedBeforeSession.Length > 0)
                {
                    throw DomainInvariantViolationException.BrokenState<User>(
                        "A restriction cannot be created before the session " +
                        "to which it belongs.",
                        new Dictionary<string, object?>
                        {
                            ["SessionId"] = session.Id.Value,
                            ["RestrictionType"] = restrictionType,
                            ["SessionCreatedAt"] = session.CreatedAt,
                            ["InvalidRestrictionIds"] = restrictionsCreatedBeforeSession
                                .Select(x => x.Id.Value)
                                .ToArray(),
                            ["InvalidRestrictionCreatedAtValues"] = restrictionsCreatedBeforeSession
                                .Select(x => x.CreatedAt)
                                .ToArray()
                        },
                        OperationType.Restore
                    );
                }

                var sessionExpiresAt = session.GetExpirationDate();

                var restrictionsCreatedAtOrAfterSessionEnd = restrictionGroup
                    .Where(restriction => restriction.CreatedAt >= sessionExpiresAt)
                    .ToArray();

                if (restrictionsCreatedAtOrAfterSessionEnd.Length > 0)
                {
                    throw DomainInvariantViolationException.BrokenState<User>(
                        "A current restriction cannot be created at or after " +
                        "its session's expiration time.",
                        new Dictionary<string, object?>
                        {
                            ["SessionId"] = session.Id.Value,
                            ["RestrictionType"] = session.RestrictionType,
                            ["SessionCreatedAt"] = session.CreatedAt,
                            ["SessionExpiresAt"] = sessionExpiresAt,
                            ["InvalidRestrictionIds"] =
                                restrictionsCreatedAtOrAfterSessionEnd
                                    .Select(restriction => restriction.Id.Value)
                                    .ToArray(),
                            ["InvalidRestrictionCreatedAtValues"] =
                                restrictionsCreatedAtOrAfterSessionEnd
                                    .Select(restriction => restriction.CreatedAt)
                                    .ToArray()
                        },
                        OperationType.Restore
                    );
                }
            }
        }

        /// <summary>
        /// Перевіряє, що останній вхід і створення поточної дії або скидання пароля не
        /// припадають строго всередину періоду поточного бану.
        ///
        /// (Checks that the last sign-in and creation of the current action or password
        /// reset do not fall strictly inside the current ban period.)
        /// </summary>
        /// <param name="userId">
        /// Ідентифікатор користувача, якому мають належати дані.
        ///
        /// (The identifier of the user who must own the data.)
        /// </param>
        /// <param name="lastLoginAt">
        /// Час останнього успішного входу або null, якщо входу ще не було.
        ///
        /// (The last successful sign-in time, or null if no sign-in has occurred.)
        /// </param>
        /// <param name="restrictionSessions">
        /// Поточні сесії обмежень агрегату.
        ///
        /// (The current aggregate restriction sessions.)
        /// </param>
        /// <param name="pendingAction">
        /// Поточна відкладена дія або null, якщо її немає.
        ///
        /// (The current pending action, or null if absent.)
        /// </param>
        /// <param name="passwordReset">
        /// Поточний запит скидання пароля.
        ///
        /// (The current password reset request.)
        /// </param>
        /// <exception cref="DomainInvariantViolationException">
        /// Збережені дані порушують перевірювану узгодженість агрегату.
        ///
        /// (Persisted data violates the aggregate consistency being checked.)
        /// </exception>
        private static void ValidateActivitiesAgainstCurrentBan(
            UserId userId,
            DateTimeOffset? lastLoginAt,
            IReadOnlyCollection<UserRestrictionSession> restrictionSessions,
            UserPendingAction? pendingAction,
            UserPasswordReset? passwordReset)
        {
            var ban = restrictionSessions
                .FirstOrDefault(x => x.RestrictionType == RestrictionType.Ban);

            if (ban is null)
            {
                return;
            }

            var banEnd = ban.GetExpirationDate();

            // Перевіряє потрапляння строго всередину бану; null і обидві часові межі не входять до інтервалу.
            // (Tests whether a timestamp falls strictly inside the ban; null and both boundaries are excluded.)
            bool OccurredInsideBan(DateTimeOffset? timestamp) =>
                timestamp is not null && timestamp.Value > ban.CreatedAt && timestamp.Value < banEnd;

            if (!OccurredInsideBan(lastLoginAt) &&
                !OccurredInsideBan(pendingAction?.CreatedAt) &&
                !OccurredInsideBan(passwordReset?.CreatedAt))
            {
                return;
            }

            throw DomainInvariantViolationException.BrokenState<User>(
                "Successful login and new user requests cannot occur inside a ban interval.",
                new Dictionary<string, object?>
                {
                    ["UserId"] = userId.Value,
                    ["BanSessionId"] = ban.Id.Value,
                    ["BanCreatedAt"] = ban.CreatedAt,
                    ["BanExpiresAt"] = banEnd,
                    ["LastLoginAt"] = lastLoginAt,
                    ["PendingActionCreatedAt"] = pendingAction?.CreatedAt,
                    ["PasswordResetCreatedAt"] = passwordReset?.CreatedAt
                },
                OperationType.Restore
            );
        }

        /// <summary>
        /// Перевіряє склад поточних refresh-токенів: елементи, унікальність, належність,
        /// час створення та збережений статус Active.
        ///
        /// (Validates current refresh token entries, uniqueness, ownership, creation
        /// times, and persisted Active status.)
        /// </summary>
        /// <param name="userId">
        /// Ідентифікатор користувача, якому мають належати дані.
        ///
        /// (The identifier of the user who must own the data.)
        /// </param>
        /// <param name="userCreatedAt">
        /// Збережений час створення відповідної сутності.
        ///
        /// (The persisted creation time of the corresponding entity.)
        /// </param>
        /// <param name="refreshTokens">
        /// Поточні refresh-токени агрегату зі збереженим статусом Active.
        ///
        /// (The current aggregate refresh tokens with persisted Active status.)
        /// </param>
        /// <exception cref="DomainDataInconsistencyException">
        /// Збережений час порушує перевірювану нижню часову межу.
        ///
        /// (A persisted timestamp violates the checked lower time boundary.)
        /// </exception>
        /// <exception cref="DomainInvariantViolationException">
        /// Збережені дані порушують перевірювану узгодженість агрегату.
        ///
        /// (Persisted data violates the aggregate consistency being checked.)
        /// </exception>
        private static void ValidateRefreshTokens(
            UserId userId,
            DateTimeOffset userCreatedAt,
            IReadOnlyCollection<UserRefreshToken> refreshTokens)
        {
            var nullRefreshTokens = refreshTokens.Count(x => x is null);

            if (nullRefreshTokens > 0)
            {
                throw DomainInvariantViolationException.BrokenState<User>(
                    "The refresh token collection contains null elements.",
                    new Dictionary<string, object?>
                    {
                        ["UserId"] = userId.Value,
                        ["RefreshTokenCount"] = refreshTokens.Count,
                        ["NullRefreshTokenCount"] = nullRefreshTokens
                    },
                    OperationType.Restore
                );
            }

            var duplicateRefreshTokenIds = refreshTokens
                .GroupBy(x => x.Id)
                .Where(group => group.Count() > 1)
                .Select(group => group.Key.Value)
                .ToArray();

            if (duplicateRefreshTokenIds.Length > 0)
            {
                throw DomainInvariantViolationException.BrokenState<User>(
                    "The 'RefreshToken' collection contains duplicate identifiers.",
                    new Dictionary<string, object?>
                    {
                        ["UserId"] = userId.Value,
                        ["RefreshTokenCount"] = refreshTokens.Count,
                        ["DuplicateRefreshTokenIds"] = duplicateRefreshTokenIds
                    },
                    OperationType.Restore
                );
            }

            var duplicateRefreshTokenRecordIds = refreshTokens
                .GroupBy(x => x.RefreshToken)
                .Where(group => group.Skip(1).Any())
                .SelectMany(group => group.Select(x => x.Id.Value))
                .ToArray();

            if (duplicateRefreshTokenRecordIds.Length > 0)
            {
                throw DomainInvariantViolationException.BrokenState<User>(
                    "The refresh token collection contains duplicate token values.",
                    new Dictionary<string, object?>
                    {
                        ["UserId"] = userId.Value,
                        ["RefreshTokenCount"] = refreshTokens.Count,
                        ["AffectedRefreshTokenIds"] = duplicateRefreshTokenRecordIds
                    },
                    OperationType.Restore
                );
            }

            foreach (var refreshToken in refreshTokens)
            {
                EnsureOwnedByUser(
                    userId,
                    refreshToken
                );

                if (refreshToken.TokenStatus != TokenStatus.Active)
                {
                    throw DomainInvariantViolationException.BrokenState<User>(
                        "Only active refresh tokens can be restored as part of the user aggregate.",
                        new Dictionary<string, object?>
                        {
                            ["UserId"] = userId.Value,
                            ["RefreshTokenId"] = refreshToken.Id.Value,
                            ["RefreshTokenStatus"] = refreshToken.TokenStatus
                        },
                        OperationType.Restore
                    );
                }

                DomainGuard.AgainstEarlierThan<User>(
                    OperationType.Restore,
                    (refreshToken.CreatedAt, nameof(refreshToken.CreatedAt)),
                    (userCreatedAt, nameof(userCreatedAt))
                );
            }
        }

        /// <summary>
        /// Для наявної поточної дії перевіряє належність користувачу, час створення й
        /// збережений статус Active.
        ///
        /// (For an existing current action, validates user ownership, creation time, and
        /// persisted Active status.)
        /// </summary>
        /// <param name="userId">
        /// Ідентифікатор користувача, якому мають належати дані.
        ///
        /// (The identifier of the user who must own the data.)
        /// </param>
        /// <param name="userCreatedAt">
        /// Збережений час створення відповідної сутності.
        ///
        /// (The persisted creation time of the corresponding entity.)
        /// </param>
        /// <param name="pendingAction">
        /// Поточна відкладена дія або null, якщо її немає.
        ///
        /// (The current pending action, or null if absent.)
        /// </param>
        /// <exception cref="DomainDataInconsistencyException">
        /// Збережений час порушує перевірювану нижню часову межу.
        ///
        /// (A persisted timestamp violates the checked lower time boundary.)
        /// </exception>
        /// <exception cref="DomainInvariantViolationException">
        /// Збережені дані порушують перевірювану узгодженість агрегату.
        ///
        /// (Persisted data violates the aggregate consistency being checked.)
        /// </exception>
        private static void ValidatePendingAction(
            UserId userId,
            DateTimeOffset userCreatedAt,
            UserPendingAction? pendingAction)
        {
            if (pendingAction is not null)
            {
                EnsureOwnedByUser(
                    userId,
                    pendingAction
                );

                if (pendingAction.Status != ActionStatus.Active)
                {
                    throw DomainInvariantViolationException.BrokenState<User>(
                        "Only active pending action can be restored as part of the user aggregate.",
                        new Dictionary<string, object?>
                        {
                            ["UserId"] = userId.Value,
                            ["PendingActionId"] = pendingAction.Id.Value,
                            ["PendingActionStatus"] = pendingAction.Status
                        },
                        OperationType.Restore
                    );
                }

                DomainGuard.AgainstEarlierThan<User>(
                    OperationType.Restore,
                    (pendingAction.CreatedAt, nameof(pendingAction.CreatedAt)),
                    (userCreatedAt, nameof(userCreatedAt))
                );
            }
        }

        /// <summary>
        /// Для наявного запису видалення перевіряє належність користувачу, час створення
        /// та допустимість збереженого стану видалення.
        ///
        /// (For an existing deletion record, validates user ownership, creation time, and
        /// the allowed persisted deletion state.)
        /// </summary>
        /// <param name="userId">
        /// Ідентифікатор користувача, якому мають належати дані.
        ///
        /// (The identifier of the user who must own the data.)
        /// </param>
        /// <param name="userCreatedAt">
        /// Збережений час створення відповідної сутності.
        ///
        /// (The persisted creation time of the corresponding entity.)
        /// </param>
        /// <param name="userDeletion">
        /// Запис видалення користувача.
        ///
        /// (The user deletion record.)
        /// </param>
        /// <exception cref="DomainDataInconsistencyException">
        /// Збережений час порушує перевірювану нижню часову межу.
        ///
        /// (A persisted timestamp violates the checked lower time boundary.)
        /// </exception>
        /// <exception cref="DomainInvariantViolationException">
        /// Збережені дані порушують перевірювану узгодженість агрегату.
        ///
        /// (Persisted data violates the aggregate consistency being checked.)
        /// </exception>
        private static void ValidateDeletion(UserId userId, DateTimeOffset userCreatedAt, UserDeletion? userDeletion)
        {
            if (userDeletion is not null)
            {
                EnsureOwnedByUser(
                    userId,
                    userDeletion
                );

                DomainGuard.AgainstEarlierThan<User>(
                    OperationType.Restore,
                    (userDeletion.CreatedAt, nameof(userDeletion.CreatedAt)),
                    (userCreatedAt, nameof(userCreatedAt))
                );

                if (userDeletion.Status == DeletionStatus.Restored)
                {
                    throw DomainInvariantViolationException.BrokenState<User>(
                        "A restored deletion record cannot be attached " +
                        "as the user's current deletion.",
                        new Dictionary<string, object?>
                        {
                            ["UserId"] = userId.Value,
                            ["DeletionId"] = userDeletion.Id.Value,
                            ["DeletionStatus"] = userDeletion.Status
                        },
                        OperationType.Restore
                    );
                }
            }
        }

        /// <summary>
        /// Для наявного поточного скидання пароля перевіряє належність користувачу, час
        /// створення та збережений статус Active.
        ///
        /// (For an existing current password reset, validates user ownership, creation
        /// time, and persisted Active status.)
        /// </summary>
        /// <param name="userId">
        /// Ідентифікатор користувача, якому мають належати дані.
        ///
        /// (The identifier of the user who must own the data.)
        /// </param>
        /// <param name="userCreatedAt">
        /// Збережений час створення відповідної сутності.
        ///
        /// (The persisted creation time of the corresponding entity.)
        /// </param>
        /// <param name="userPasswordReset">
        /// Поточний запит скидання пароля.
        ///
        /// (The current password reset request.)
        /// </param>
        /// <exception cref="DomainDataInconsistencyException">
        /// Збережений час порушує перевірювану нижню часову межу.
        ///
        /// (A persisted timestamp violates the checked lower time boundary.)
        /// </exception>
        /// <exception cref="DomainInvariantViolationException">
        /// Збережені дані порушують перевірювану узгодженість агрегату.
        ///
        /// (Persisted data violates the aggregate consistency being checked.)
        /// </exception>
        private static void ValidatePasswordReset(
            UserId userId,
            DateTimeOffset userCreatedAt,
            UserPasswordReset? userPasswordReset)
        {
            if (userPasswordReset is not null)
            {
                EnsureOwnedByUser(userId, userPasswordReset);

                DomainGuard.AgainstEarlierThan<User>(
                    OperationType.Restore,
                    (userPasswordReset.CreatedAt, nameof(userPasswordReset.CreatedAt)),
                    (userCreatedAt, nameof(userCreatedAt))
                );

                if (userPasswordReset.Status != ResetStatus.Active)
                {
                    throw DomainInvariantViolationException.BrokenState<User>(
                        "Only active password reset records can be restored as part of the user aggregate.",
                        new Dictionary<string, object?>
                        {
                            ["UserId"] = userId.Value,
                            ["ResetPasswordId"] = userPasswordReset.Id.Value,
                            ["ResetStatus"] = userPasswordReset.Status
                        },
                        OperationType.Restore
                    );
                }
            }
        }

        /// <summary>
        /// Перевіряє узгодженість видаленого користувача: знімок логіна, відсутність
        /// поточних токенів і часові межі входу, дії та скидання пароля щодо видалення.
        ///
        /// (Validates a deleted user: the login snapshot, absence of current tokens, and
        /// sign-in/action/password-reset time boundaries relative to deletion.)
        /// </summary>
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
        /// <param name="lastLoginAt">
        /// Час останнього успішного входу або null, якщо входу ще не було.
        ///
        /// (The last successful sign-in time, or null if no sign-in has occurred.)
        /// </param>
        /// <param name="refreshTokens">
        /// Поточні refresh-токени агрегату зі збереженим статусом Active.
        ///
        /// (The current aggregate refresh tokens with persisted Active status.)
        /// </param>
        /// <param name="pendingAction">
        /// Поточна відкладена дія або null, якщо її немає.
        ///
        /// (The current pending action, or null if absent.)
        /// </param>
        /// <param name="deletion">
        /// Запис видалення користувача.
        ///
        /// (The user deletion record.)
        /// </param>
        /// <param name="passwordReset">
        /// Поточний запит скидання пароля.
        ///
        /// (The current password reset request.)
        /// </param>
        /// <exception cref="DomainInvariantViolationException">
        /// Збережені дані порушують перевірювану узгодженість агрегату.
        ///
        /// (Persisted data violates the aggregate consistency being checked.)
        /// </exception>
        private static void ValidateDeletedUserConsistency(
            UserId userId,
            Login login,
            DateTimeOffset? lastLoginAt,
            IReadOnlyCollection<UserRefreshToken> refreshTokens,
            UserPendingAction? pendingAction,
            UserDeletion? deletion,
            UserPasswordReset? passwordReset)
        {
            if (deletion is null)
            {
                return;
            }

            var hasActivityAfterDeletion =
                (lastLoginAt is not null && lastLoginAt.Value > deletion.CreatedAt) ||
                (pendingAction is not null && pendingAction.CreatedAt > deletion.CreatedAt) ||
                (passwordReset is not null && passwordReset.CreatedAt > deletion.CreatedAt);

            if (refreshTokens.Count == 0 && deletion.Login == login && !hasActivityAfterDeletion)
            {
                return;
            }

            throw DomainInvariantViolationException.BrokenState<User>(
                "The current deletion must be consistent with the user's login, sessions, and activity timestamps.",
                new Dictionary<string, object?>
                {
                    ["UserId"] = userId.Value,
                    ["DeletionId"] = deletion.Id.Value,
                    ["DeletionCreatedAt"] = deletion.CreatedAt,
                    ["RefreshTokenCount"] = refreshTokens.Count,
                    ["LoginMatchesDeletionSnapshot"] = deletion.Login == login,
                    ["LastLoginAt"] = lastLoginAt,
                    ["PendingActionCreatedAt"] = pendingAction?.CreatedAt,
                    ["PasswordResetCreatedAt"] = passwordReset?.CreatedAt
                },
                OperationType.Restore
            );
        }

        /// <summary>
        /// Перевіряє належність дочірньої сутності очікуваному користувачу.
        ///
        /// (Validates that a child entity belongs to the expected user.)
        /// </summary>
        /// <typeparam name="TEntity">
        /// Тип дочірньої сутності, що містить ідентифікатор власника.
        ///
        /// (The child entity type that exposes its owner identifier.)
        /// </typeparam>
        /// <param name="expectedUserId">
        /// Ідентифікатор користувача, якому мають належати дані.
        ///
        /// (The identifier of the user who must own the data.)
        /// </param>
        /// <param name="entity">
        /// Дочірня сутність, належність якої перевіряється.
        ///
        /// (The child entity whose ownership is being checked.)
        /// </param>
        /// <exception cref="DomainInvariantViolationException">
        /// Збережені дані порушують перевірювану узгодженість агрегату.
        ///
        /// (Persisted data violates the aggregate consistency being checked.)
        /// </exception>
        private static void EnsureOwnedByUser<TEntity>(UserId expectedUserId, TEntity entity)
            where TEntity : IUserOwned
        {
            if (entity.UserId == expectedUserId)
            {
                return;
            }

            throw DomainInvariantViolationException.BrokenState<User>(
                $"A '{typeof(TEntity).Name}' belonging to another user cannot " +
                "be restored as part of this aggregate.",
                new Dictionary<string, object?>
                {
                    ["EntityType"] = typeof(TEntity).Name,
                    ["ExpectedUserId"] = expectedUserId.Value,
                    ["ActualUserId"] = entity.UserId.Value
                },
                OperationType.Restore
            );
        }

        /// <summary>
        /// Перевіряє, що поточні refresh-токени за наявності сесії Ban створені не раніше
        /// завершення її строку.
        ///
        /// (When a Ban session exists, checks that current refresh tokens were created no
        /// earlier than its expiration time.)
        /// </summary>
        /// <param name="userId">
        /// Ідентифікатор користувача, якому мають належати дані.
        ///
        /// (The identifier of the user who must own the data.)
        /// </param>
        /// <param name="restrictionSessions">
        /// Поточні сесії обмежень агрегату.
        ///
        /// (The current aggregate restriction sessions.)
        /// </param>
        /// <param name="refreshTokens">
        /// Поточні refresh-токени агрегату зі збереженим статусом Active.
        ///
        /// (The current aggregate refresh tokens with persisted Active status.)
        /// </param>
        /// <exception cref="DomainInvariantViolationException">
        /// Збережені дані порушують перевірювану узгодженість агрегату.
        ///
        /// (Persisted data violates the aggregate consistency being checked.)
        /// </exception>
        private static void ValidateRefreshTokensAgainstBan(
            UserId userId,
            IReadOnlyCollection<UserRestrictionSession> restrictionSessions,
            IReadOnlyCollection<UserRefreshToken> refreshTokens)
        {
            var banSession = restrictionSessions
                .FirstOrDefault(session => session.RestrictionType == RestrictionType.Ban);

            if (banSession is null)
            {
                return;
            }

            var banExpiresAt = banSession.GetExpirationDate();

            foreach (var refreshToken in refreshTokens)
            {
                if (refreshToken.CreatedAt >= banExpiresAt)
                    continue;

                throw DomainInvariantViolationException.BrokenState<User>(
                    "A current refresh token must have been created " +
                    "at or after the attached ban session's expiration time.",
                    new Dictionary<string, object?>
                    {
                        ["UserId"] = userId.Value,
                        ["BanSessionId"] = banSession.Id.Value,
                        ["BanSessionCreatedAt"] = banSession.CreatedAt,
                        ["BanSessionExpiresAt"] = banExpiresAt,
                        ["RefreshTokenId"] = refreshToken.Id.Value,
                        ["RefreshTokenCreatedAt"] = refreshToken.CreatedAt
                    },
                    OperationType.Restore
                );
            }
        }

        /// <summary>
        /// Перевіряє наявність UpdatedAt після змін агрегату та його узгодженість із
        /// часом поточних дочірніх сутностей, зокрема оновленням запису видалення.
        ///
        /// (Checks that UpdatedAt exists after aggregate changes and is consistent with
        /// current child timestamps, including the deletion record update time.)
        /// </summary>
        /// <param name="userId">
        /// Ідентифікатор користувача, якому мають належати дані.
        ///
        /// (The identifier of the user who must own the data.)
        /// </param>
        /// <param name="userUpdatedAt">
        /// Час останньої зміни агрегату, включно з дочірніми сутностями, або null до
        /// першої зміни.
        ///
        /// (The last aggregate modification time, including child changes, or null before
        /// the first modification.)
        /// </param>
        /// <param name="failedPasswordAttempts">
        /// Лічильник невдалих перевірок пароля до застосування системного бану.
        ///
        /// (The failed password verification count before a system ban is applied.)
        /// </param>
        /// <param name="restrictions">
        /// Обмеження, що перевіряються або обробляються.
        ///
        /// (The restrictions to validate or process.)
        /// </param>
        /// <param name="restrictionSessions">
        /// Поточні сесії обмежень агрегату.
        ///
        /// (The current aggregate restriction sessions.)
        /// </param>
        /// <param name="refreshTokens">
        /// Поточні refresh-токени агрегату зі збереженим статусом Active.
        ///
        /// (The current aggregate refresh tokens with persisted Active status.)
        /// </param>
        /// <param name="pendingAction">
        /// Поточна відкладена дія або null, якщо її немає.
        ///
        /// (The current pending action, or null if absent.)
        /// </param>
        /// <param name="deletion">
        /// Запис видалення користувача.
        ///
        /// (The user deletion record.)
        /// </param>
        /// <param name="userPasswordReset">
        /// Поточний запит скидання пароля.
        ///
        /// (The current password reset request.)
        /// </param>
        /// <exception cref="DomainDataInconsistencyException">
        /// Збережений час порушує перевірювану нижню часову межу.
        ///
        /// (A persisted timestamp violates the checked lower time boundary.)
        /// </exception>
        /// <exception cref="DomainInvariantViolationException">
        /// Збережені дані порушують перевірювану узгодженість агрегату.
        ///
        /// (Persisted data violates the aggregate consistency being checked.)
        /// </exception>
        private static void ValidateAggregateUpdateConsistency(
            UserId userId,
            DateTimeOffset? userUpdatedAt,
            int failedPasswordAttempts,
            IReadOnlyCollection<UserRestriction> restrictions,
            IReadOnlyCollection<UserRestrictionSession> restrictionSessions,
            IReadOnlyCollection<UserRefreshToken> refreshTokens,
            UserPendingAction? pendingAction,
            UserDeletion? deletion,
            UserPasswordReset? userPasswordReset)
        {
            var requiresUpdateAt =
                failedPasswordAttempts > 0 ||
                restrictions.Count > 0 ||
                restrictionSessions.Count > 0 ||
                refreshTokens.Count > 0 ||
                pendingAction is not null ||
                deletion is not null ||
                userPasswordReset is not null;

            if (!requiresUpdateAt)
            {
                return;
            }

            if (userUpdatedAt is null)
            {
                throw DomainInvariantViolationException.BrokenState<User>(
                    "User.UpdatedAt must be set when the aggregate contains " +
                    "related state or recorded failed password attempts.",
                    new Dictionary<string, object?>
                    {
                        ["UserId"] = userId.Value,
                        ["UserUpdatedAt"] = userUpdatedAt,
                        ["FailedPasswordAttempts"] = failedPasswordAttempts,
                        ["RestrictionCount"] = restrictions.Count,
                        ["RestrictionSessionCount"] = restrictionSessions.Count,
                        ["RefreshTokenCount"] = refreshTokens.Count,
                        ["PendingActionId"] = pendingAction?.Id.Value,
                        ["DeletionId"] = deletion?.Id.Value
                    },
                    OperationType.Restore
                );
            }

            var aggregateUpdatedAt = userUpdatedAt.Value;

            foreach (var restriction in restrictions)
            {
                DomainGuard.AgainstEarlierThan<User>(
                    OperationType.Restore,
                    (aggregateUpdatedAt, nameof(aggregateUpdatedAt)),
                    (restriction.CreatedAt, nameof(restriction.CreatedAt))
                );
            }

            foreach (var session in restrictionSessions)
            {
                DomainGuard.AgainstEarlierThan<User>(
                    OperationType.Restore,
                    (aggregateUpdatedAt, nameof(aggregateUpdatedAt)),
                    (session.CreatedAt, nameof(session.CreatedAt))
                );
            }

            foreach (var refreshToken in refreshTokens)
            {
                DomainGuard.AgainstEarlierThan<User>(
                    OperationType.Restore,
                    (aggregateUpdatedAt, nameof(aggregateUpdatedAt)),
                    (refreshToken.CreatedAt, nameof(refreshToken.CreatedAt))
                );
            }

            if (pendingAction is not null)
            {
                DomainGuard.AgainstEarlierThan<User>(
                    OperationType.Restore,
                    (aggregateUpdatedAt, nameof(aggregateUpdatedAt)),
                    (pendingAction.CreatedAt, nameof(pendingAction.CreatedAt))
                );
            }

            if (deletion is not null)
            {
                DomainGuard.AgainstEarlierThan<User>(
                    OperationType.Restore,
                    (aggregateUpdatedAt, nameof(aggregateUpdatedAt)),
                    (deletion.CreatedAt, nameof(deletion.CreatedAt))
                );

                if (deletion.UpdatedAt is not null)
                {
                    DomainGuard.AgainstEarlierThan<User>(
                        OperationType.Restore,
                        (aggregateUpdatedAt, nameof(aggregateUpdatedAt)),
                        (deletion.UpdatedAt.Value, nameof(deletion.UpdatedAt))
                    );
                }
            }

            if (userPasswordReset is not null)
            {
                DomainGuard.AgainstEarlierThan<User>(
                    OperationType.Restore,
                    (aggregateUpdatedAt, nameof(aggregateUpdatedAt)),
                    (userPasswordReset.CreatedAt, nameof(userPasswordReset.CreatedAt))
                );
            }
        }
        #endregion
    }
}
