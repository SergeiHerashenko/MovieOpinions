using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Guard;
using Authorization.Domain.Common.Models;
using Authorization.Domain.Users.Contracts;
using Authorization.Domain.Users.Entities.UsersRestriction;
using Authorization.Domain.Users.Entities.UsersRestriction.Enums;
using Authorization.Domain.Users.Entities.UsersRestriction.ValueObjects;
using Authorization.Domain.Users.Entities.UsersRestrictionSession.Enums;
using Authorization.Domain.Users.Entities.UsersRestrictionSession.ValueObjects;
using Authorization.Domain.Users.Enums;
using Authorization.Domain.Users.ValueObjects;

namespace Authorization.Domain.Users.Entities.UsersRestrictionSession
{
    /// <summary>
    /// Представляє активну сесію накопичених обмежень одного типу
    /// для конкретного користувача.
    /// Зберігає унікальні ідентифікатори активних обмежень
    /// та їхню сумарну тривалість.
    ///
    /// (Represents an active session of accumulated restrictions
    /// of one type for a specific user.
    /// Stores unique identifiers of active restrictions
    /// and their total duration.)
    /// </summary>
    public sealed class UserRestrictionSession : Entity<UserRestrictionSessionId>, IUserOwned
    {
        #region Properties
        /// <summary>
        /// Ідентифікатор користувача, якому належить сесія обмежень.
        ///
        /// (Identifier of the user who owns the restriction session.)
        /// </summary>
        public UserId UserId { get; }

        /// <summary>
        /// Ідентифікатори обмежень у поточному складі сесії без дублікатів.
        ///
        /// (The unique restriction identifiers currently belonging to the session.)
        /// </summary>
        private readonly HashSet<UserRestrictionId> _activeRestrictionIds = new();

        /// <summary>
        /// Унікальні ідентифікатори обмежень, які зараз входять до сесії.
        ///
        /// (Unique identifiers of restrictions currently included in the session.)
        /// </summary>
        public IReadOnlyCollection<UserRestrictionId> ActiveRestrictionIds => _activeRestrictionIds.ToArray();

        /// <summary>
        /// Тип усіх обмежень, що входять до цієї сесії.
        ///
        /// (Type shared by all restrictions included in this session.)
        /// </summary>
        public RestrictionType RestrictionType { get; }

        /// <summary>
        /// Загальна накопичена тривалість активних обмежень у хвилинах.
        ///
        /// (Total accumulated duration of active restrictions in minutes.)
        /// </summary>
        public int TotalBlockedMinutes { get; private set; }
        #endregion

        #region Constructor
        /// <summary>
        /// Заповнює сесію перевіреними значеннями та копіює ідентифікатори в її власну
        /// множину.
        ///
        /// (Initializes the session with validated values and copies the identifiers into
        /// its own set.)
        /// </summary>
        /// <param name="userRestrictionSessionId">
        /// Ідентифікатор сесії обмежень.
        ///
        /// (The restriction session identifier.)
        /// </param>
        /// <param name="userId">
        /// Ідентифікатор користувача, якому мають належати дані.
        ///
        /// (The identifier of the user who must own the data.)
        /// </param>
        /// <param name="userRestrictionIds">
        /// Ідентифікатори обмежень, до яких належить перевірка або повідомлення.
        ///
        /// (The restriction identifiers relevant to the validation or message.)
        /// </param>
        /// <param name="restrictionType">
        /// Тип обмеження або сесії обмежень.
        ///
        /// (The restriction or restriction session type.)
        /// </param>
        /// <param name="totalBlockedMinutes">
        /// Тривалість обмеження у хвилинах.
        ///
        /// (The restriction duration in minutes.)
        /// </param>
        /// <param name="createdAt">
        /// Збережений час створення відповідної сутності.
        ///
        /// (The persisted creation time of the corresponding entity.)
        /// </param>
        private UserRestrictionSession(
            UserRestrictionSessionId userRestrictionSessionId,
            UserId userId,
            IReadOnlyCollection<UserRestrictionId> userRestrictionIds,
            RestrictionType restrictionType,
            int totalBlockedMinutes,
            DateTimeOffset createdAt)
            : base(userRestrictionSessionId, createdAt)
        {
            UserId = userId;
            _activeRestrictionIds.UnionWith(userRestrictionIds);
            RestrictionType = restrictionType;
            TotalBlockedMinutes = totalBlockedMinutes;
        }
        #endregion

        #region Creation
        /// <summary>
        /// Створює сесію з початкового непорожнього набору обмежень,
        /// що належать власнику сесії та мають однаковий тип.
        ///
        /// (Creates a session from an initial non-empty collection of restrictions
        /// that belong to the session owner and have the same type.)
        /// </summary>
        /// <param name="userId">
        /// Ідентифікатор власника сесії.
        ///
        /// (The identifier of the session owner.)
        /// </param>
        /// <param name="userRestrictions">
        /// Початковий набір активних обмежень.
        ///
        /// (The initial collection of active restrictions.)
        /// </param>
        /// <param name="now">
        /// Час створення сесії.
        ///
        /// (The session creation timestamp.)
        /// </param>
        /// <returns>
        /// Створена сесія обмежень.
        ///
        /// (The created restriction session.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Обов’язкові дані відсутні, початковий набір обмежень порожній чи містить null
        /// або дата завершення сесії виходить за допустимий діапазон DateTimeOffset.
        ///
        /// (Required data is missing, the initial restriction collection is empty or
        /// contains null, or the session expiration exceeds the supported DateTimeOffset
        /// range.)
        /// </exception>
        /// <exception cref="DomainInvariantViolationException">
        /// Виникає, якщо хоча б одне обмеження не належить власнику сесії,
        /// типи обмежень різняться або ідентифікатори дублюються.
        ///
        /// (Thrown when a restriction does not belong to the session owner,
        /// restriction types differ, or identifiers are duplicated.)
        /// </exception>
        internal static UserRestrictionSession Create(
            UserId userId,
            IEnumerable<UserRestriction> userRestrictions,
            DateTimeOffset now)
        {
            DomainGuard.AgainstNull<UserRestrictionSession>(
                OperationType.Create,
                (userId, nameof(userId)),
                (userRestrictions, nameof(userRestrictions))
            );

            var restrictions = userRestrictions.ToList();

            if (restrictions.Count == 0)
            {
                throw DomainDataInconsistencyException.Empty<UserRestrictionSession>(
                    nameof(userRestrictions),
                    OperationType.Create
                );
            }

            if (restrictions.Any(id => id is null))
            {
                throw DomainDataInconsistencyException.Empty<UserRestrictionSession>(
                    nameof(userRestrictions),
                    OperationType.Create
                );
            }

            var restrictionForDifferentUser = restrictions
                .FirstOrDefault(r => r.UserId != userId);

            if (restrictionForDifferentUser is not null)
            {
                throw DomainInvariantViolationException.BrokenState<UserRestrictionSession>(
                    "All restrictions used to create a restriction session " +
                    "must belong to the session owner.",
                    new Dictionary<string, object?>
                    {
                        ["ExpectedUserId"] = userId.Value,
                        ["ActualUserId"] = restrictionForDifferentUser.UserId.Value,
                        ["RestrictionId"] = restrictionForDifferentUser.Id.Value
                    },
                    OperationType.Create
                );
            }

            var restrictionType = restrictions[0].RestrictionType;

            var restrictionWithDifferentType = restrictions
                .FirstOrDefault(r => r.RestrictionType != restrictionType);

            if (restrictionWithDifferentType is not null)
            {
                throw DomainInvariantViolationException.BrokenState<UserRestrictionSession>(
                    "All restrictions used to create a restriction session " +
                    "must have the same restriction type.",
                    new Dictionary<string, object?>
                    {
                        ["ExpectedRestrictionType"] = restrictionType,
                        ["ActualRestrictionType"] = restrictionWithDifferentType.RestrictionType,
                        ["RestrictionId"] = restrictionWithDifferentType.Id.Value
                    },
                    OperationType.Create
                );
            }

            var activeRestrictionIds = restrictions
                .Select(r => r.Id)
                .ToList();

            if (activeRestrictionIds.Distinct().Count() != restrictions.Count)
            {
                throw DomainInvariantViolationException.BrokenState<UserRestrictionSession>(
                    "A restriction session cannot contain duplicate restriction identifiers.",
                    new Dictionary<string, object?>
                    {
                        ["UserId"] = userId.Value,
                        ["TotalCount"] = restrictions.Count
                    },
                    OperationType.Create
                );
            }

            var totalBlockedMinutes = restrictions
                .Sum(r => r.RestrictionRule.DurationMinutes);

            EnsureExpirationFits(now, totalBlockedMinutes, OperationType.Create);

            return new UserRestrictionSession(
                UserRestrictionSessionId.Create(),
                userId,
                activeRestrictionIds,
                restrictionType,
                totalBlockedMinutes,
                now
            );
        }
        #endregion

        #region Restoration
        /// <summary>
        /// Відновлює сесію обмежень зі збереженого стану.
        ///
        /// (Restores a restriction session from its persisted state.)
        /// </summary>
        /// <param name="userRestrictionSessionId">
        /// Ідентифікатор сесії.
        ///
        /// (The session identifier.)
        /// </param>
        /// <param name="userId">
        /// Ідентифікатор власника сесії.
        ///
        /// (The identifier of the session owner.)
        /// </param>
        /// <param name="userRestrictionIds">
        /// Ідентифікатори активних обмежень сесії.
        ///
        /// (Identifiers of the session's active restrictions.)
        /// </param>
        /// <param name="restrictionType">
        /// Тип обмежень сесії.
        ///
        /// (The session's restriction type.)
        /// </param>
        /// <param name="totalBlockedMinutes">
        /// Збережена сумарна тривалість обмежень у хвилинах.
        ///
        /// (The persisted total restriction duration in minutes.)
        /// </param>
        /// <param name="createdAt">
        /// Час створення сесії.
        ///
        /// (The session creation timestamp.)
        /// </param>
        /// <returns>
        /// Відновлена сесія обмежень.
        ///
        /// (The restored restriction session.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Захисна перевірка даних або часу виявила неузгодженість; зокрема, сумарна
        /// тривалість не вміщується в діапазон DateTimeOffset після створення сесії.
        ///
        /// (A data or time guard detected inconsistency; in particular, the total
        /// duration does not fit in the DateTimeOffset range after session creation.)
        /// </exception>
        /// <exception cref="DomainInvariantViolationException">
        /// Виникає, якщо набір містить дублікати ідентифікаторів.
        ///
        /// (Thrown when the collection contains duplicate identifiers.)
        /// </exception>
        public static UserRestrictionSession Restore(
            UserRestrictionSessionId userRestrictionSessionId,
            UserId userId,
            IReadOnlyCollection<UserRestrictionId> userRestrictionIds,
            RestrictionType restrictionType,
            int totalBlockedMinutes,
            DateTimeOffset createdAt)
        {
            DomainGuard.AgainstNull<UserRestrictionSession>(
                OperationType.Restore,
                (userRestrictionSessionId, nameof(userRestrictionSessionId)),
                (userId, nameof(userId)),
                (userRestrictionIds, nameof(userRestrictionIds))
            );

            if (userRestrictionIds.Count == 0)
            {
                throw DomainDataInconsistencyException.Empty<UserRestrictionSession>(
                    nameof(userRestrictionIds),
                    OperationType.Restore
                );
            }

            if (userRestrictionIds.Any(id => id is null))
            {
                throw DomainDataInconsistencyException.Empty<UserRestrictionSession>(
                    nameof(userRestrictionIds),
                    OperationType.Restore
                );
            }

            var uniqueRestrictionIdCount = userRestrictionIds
                .Distinct()
                .Count();

            if (uniqueRestrictionIdCount != userRestrictionIds.Count)
            {
                throw DomainInvariantViolationException.BrokenState<UserRestrictionSession>(
                    "A restored restriction session cannot contain " +
                    "duplicate restriction identifiers.",
                    new Dictionary<string, object?>
                    {
                        ["TotalRestrictionIdCount"] = userRestrictionIds.Count,
                        ["UniqueRestrictionIdCount"] = uniqueRestrictionIdCount
                    },
                    OperationType.Restore
                );
            }

            DomainGuard.AgainstUndefinedEnum<UserRestrictionSession>(
                OperationType.Restore,
                (restrictionType, nameof(restrictionType))
            );

            if (totalBlockedMinutes <= 0)
            {
                throw DomainDataInconsistencyException.ValueOutOfRange<UserRestrictionSession>(
                    nameof(totalBlockedMinutes),
                    totalBlockedMinutes,
                    OperationType.Restore
                );
            }

            EnsureExpirationFits(createdAt, totalBlockedMinutes, OperationType.Restore);

            return new UserRestrictionSession(
                userRestrictionSessionId,
                userId,
                userRestrictionIds,
                restrictionType,
                totalBlockedMinutes,
                createdAt
            );
        }
        #endregion

        #region Queries
        /// <summary>
        /// Обчислює час завершення сесії.
        ///
        /// (Calculates the session expiration time.)
        /// </summary>
        /// <returns>
        /// Час створення сесії з доданою сумарною тривалістю обмежень.
        ///
        /// (The session creation timestamp plus the total restriction duration.)
        /// </returns>
        public DateTimeOffset GetExpirationDate()
        {
            return CreatedAt.AddMinutes(TotalBlockedMinutes);
        }

        /// <summary>
        /// Визначає, чи активна сесія у вказаний момент.
        ///
        /// (Determines whether the session is active at the specified time.)
        /// </summary>
        /// <param name="now">
        /// Час, відносно якого виконується перевірка.
        ///
        /// (The timestamp at which the session state is evaluated.)
        /// </param>
        /// <returns>
        /// true, якщо час не передує створенню та є меншим за час завершення;
        /// інакше false.
        ///
        /// (true if the timestamp is not earlier than creation and is
        /// earlier than expiration; otherwise, false.)
        /// </returns>
        public bool IsActive(DateTimeOffset now)
        {
            return now >= CreatedAt
                && now < GetExpirationDate();
        }

        /// <summary>
        /// Обчислює час, що залишився до завершення сесії.
        ///
        /// (Calculates the time remaining until the session expires.)
        /// </summary>
        /// <param name="now">
        /// Час, відносно якого виконується обчислення.
        ///
        /// (The timestamp used to calculate the remaining time.)
        /// </param>
        /// <returns>
        /// Залишок часу або <see cref="TimeSpan.Zero"/>, якщо сесія
        /// ще не почалася чи вже завершилася.
        ///
        /// (The remaining time, or TimeSpan.Zero if the session
        /// has not started or has already expired.)
        /// </returns>
        public TimeSpan GetRemainingTime(DateTimeOffset now)
        {
            var expiration = GetExpirationDate();

            if (now < CreatedAt || now >= expiration)
            {
                return TimeSpan.Zero;
            }

            return expiration - now;
        }

        /// <summary>
        /// Визначає, чи завершилася сесія на вказаний момент
        /// у контексті внутрішньої доменної операції.
        ///
        /// Переданий час не може передувати часу створення сесії.
        ///
        /// (Determines whether the session has expired at the specified time
        /// in the context of an internal domain operation.
        ///
        /// The supplied time cannot precede the session creation time.)
        /// </summary>
        /// <param name="now">
        /// Час, відносно якого виконується перевірка.
        ///
        /// (The timestamp at which the session state is evaluated.)
        /// </param>
        /// <returns>
        /// true, якщо вказаний час дорівнює часу завершення
        /// сесії або перевищує його; інакше false.
        ///
        /// (true if the supplied timestamp is greater than or equal
        /// to the session expiration time; otherwise, false.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Виникає, якщо переданий час передує часу створення сесії.
        ///
        /// (Thrown when the supplied timestamp precedes
        /// the session creation time.)
        /// </exception>
        internal bool IsExpiredAt(DateTimeOffset now)
        {
            DomainGuard.AgainstEarlierThan<UserRestrictionSession>(
                OperationType.Read,
                (now, nameof(now)),
                (CreatedAt, nameof(CreatedAt))
            );

            return now >= GetExpirationDate();
        }
        #endregion

        #region Behavior (Addition)
        /// <summary>
        /// Перевіряє можливість додавання обмежень до сесії
        /// без зміни її поточного стану.
        ///
        /// Успішне завершення методу означає, що обмеження
        /// можуть бути безпечно застосовані.
        ///
        /// (Verifies that restrictions can be added to the session
        /// without modifying its current state.
        ///
        /// Successful completion means that the restrictions
        /// can be safely applied.)
        /// </summary>
        /// <param name="userRestrictions">
        /// Обмеження, можливість додавання яких необхідно перевірити.
        ///
        /// (The active restrictions to add to the session.)
        /// </param>
        /// <param name="now">
        /// Час операції, який використовується для перевірки
        /// часової послідовності.
        ///
        /// (The operation timestamp used to validate chronological order.)
        /// </param>
        /// <exception cref="DomainDataInconsistencyException">
        /// Захисна перевірка даних або часу виявила неузгодженість; зокрема, сумарна
        /// тривалість не вміщується в діапазон DateTimeOffset після створення сесії.
        ///
        /// (A data or time guard detected inconsistency; in particular, the total
        /// duration does not fit in the DateTimeOffset range after session creation.)
        /// </exception>
        internal void ValidateCanAddRestrictions(
            IReadOnlyCollection<UserRestriction> userRestrictions,
            DateTimeOffset now)
        {
            _ = PrepareAddition(userRestrictions, now);
        }

        /// <summary>
        /// Додає попередньо перевірені активні обмеження до сесії.
        ///
        /// Перед мутацією повторно перевіряє та обчислює майбутній
        /// стан, після чого додає ідентифікатори й оновлює
        /// загальну тривалість блокування.
        ///
        /// (Adds pre-validated active restrictions to the session.
        ///
        /// Before mutation, revalidates and calculates the resulting state,
        /// then adds the identifiers and updates the total blocked duration.)
        /// </summary>
        /// <param name="userRestrictions">
        /// Активні обмеження, які необхідно додати.
        ///
        /// (The active restrictions to add to the session.)
        /// </param>
        /// <param name="now">
        /// Час операції, який використовується для повторної
        /// перевірки часової послідовності.
        ///
        /// (The operation timestamp used to revalidate chronological order.)
        /// </param>
        /// <exception cref="DomainDataInconsistencyException">
        /// Захисна перевірка даних або часу виявила неузгодженість; зокрема, сумарна
        /// тривалість не вміщується в діапазон DateTimeOffset після створення сесії.
        ///
        /// (A data or time guard detected inconsistency; in particular, the total
        /// duration does not fit in the DateTimeOffset range after session creation.)
        /// </exception>
        internal void AddRestrictions(IReadOnlyCollection<UserRestriction> userRestrictions, DateTimeOffset now)
        {
            var addition = PrepareAddition(userRestrictions, now);

            _activeRestrictionIds.UnionWith(addition.NewRestrictionIds);

            TotalBlockedMinutes = addition.UpdatedTotalBlockedMinutes;
        }

        /// <summary>
        /// Перевіряє передані обмеження та обчислює результат
        /// їх додавання без зміни стану сесії.
        ///
        /// Перевіряє активний статус, належність користувачу,
        /// відповідність типу сесії, відсутність повторних
        /// або вже доданих ідентифікаторів, а також те,
        /// що час операції не передує часу створення сесії.
        ///
        /// (Validates the supplied restrictions and calculates
        /// the result of adding them without mutating the session.
        ///
        /// Verifies active status, user ownership, session-type compatibility,
        /// the absence of duplicate or already included identifiers,
        /// and that the operation time is not earlier than
        /// the session creation time.)
        /// </summary>
        /// <param name="userRestrictions">
        /// Обмеження, які необхідно підготувати до додавання.
        ///
        /// (The active restrictions to add to the session.)
        /// </param>
        /// <param name="now">
        /// Час, відносно якого перевіряється хронологічна
        /// коректність операції.
        ///
        /// (The operation timestamp used to validate chronological order.)
        /// </param>
        /// <returns>
        /// Ідентифікатори нових обмежень і розрахована
        /// загальна тривалість блокування після їх додавання.
        ///
        /// (The new restriction identifiers and the calculated
        /// total blocked duration after addition.)
        /// </returns>
        /// <exception cref="DomainInvalidOperationException">
        /// Виникає, якщо колекція порожня або містить null-елементи.
        ///
        /// (Thrown when the collection is empty or contains null entries.)
        /// </exception>
        /// <exception cref="DomainInvariantViolationException">
        /// Виникає, якщо обмеження неактивне, належить іншому
        /// користувачу, має інший тип або дублює ідентифікатор.
        ///
        /// (Thrown when a restriction is inactive, belongs to another user,
        /// has a different type, or duplicates an incoming or existing identifier.)
        /// </exception>
        /// <exception cref="DomainDataInconsistencyException">
        /// Обов’язковий аргумент відсутній, час операції передує CreatedAt або
        /// розрахований кінець оновленої сесії виходить за допустимий діапазон
        /// DateTimeOffset.
        ///
        /// (A required argument is missing, the operation time precedes CreatedAt, or the
        /// calculated updated session expiration exceeds the supported DateTimeOffset
        /// range.)
        /// </exception>
        private (
            IReadOnlyCollection<UserRestrictionId> NewRestrictionIds,
            int UpdatedTotalBlockedMinutes)
            PrepareAddition(
                IReadOnlyCollection<UserRestriction> userRestrictions,
                DateTimeOffset now)
        {
            DomainGuard.AgainstNull<UserRestrictionSession>(
                OperationType.Update,
                (userRestrictions, nameof(userRestrictions))
            );

            DomainGuard.AgainstEarlierThan<UserRestrictionSession>(
                OperationType.Update,
                (now, nameof(now)),
                (CreatedAt, nameof(CreatedAt))
            );

            var restrictions = userRestrictions.ToList();

            if (restrictions.Count == 0)
            {
                throw DomainInvalidOperationException.PreconditionFailed<UserRestrictionSession>(
                    nameof(PrepareAddition),
                    "A non-empty restriction collection.",
                    OperationType.Update,
                    context: new Dictionary<string, object>
                    {
                        ["RestrictionCount"] = restrictions.Count
                    }
                );
            }

            if (restrictions.Any(x => x is null))
            {
                throw DomainInvalidOperationException.PreconditionFailed<UserRestrictionSession>(
                    nameof(PrepareAddition),
                    "All restrictions must be non-null.",
                    OperationType.Update,
                    context: new Dictionary<string, object>
                    {
                        ["RestrictionCount"] = restrictions.Count,
                        ["NullRestrictionCount"] = restrictions.Count(x => x is null)
                    }
                );
            }

            var newRestrictionIds = new HashSet<UserRestrictionId>();
            var addedBlockedMinutes = 0;

            foreach (var restriction in restrictions)
            {
                if (restriction.Status != RestrictionStatus.Active)
                {
                    throw DomainInvariantViolationException.BrokenState<UserRestrictionSession>(
                        "Only active restrictions can be added to an active restriction session.",
                        new Dictionary<string, object?>
                        {
                            ["RestrictionId"] = restriction.Id.Value,
                            ["RestrictionStatus"] = restriction.Status
                        },
                        OperationType.Update
                    );
                }

                if (restriction.UserId != UserId)
                {
                    throw DomainInvariantViolationException.BrokenState<UserRestrictionSession>(
                        "A restriction belonging to another user cannot be added to this restriction session.",
                        new Dictionary<string, object?>
                        {
                            ["ExpectedUserId"] = UserId.Value,
                            ["ActualUserId"] = restriction.UserId.Value
                        },
                        OperationType.Update
                    );
                }

                if (restriction.RestrictionType != RestrictionType)
                {
                    throw DomainInvariantViolationException.BrokenState<UserRestrictionSession>(
                        "A restriction with a different type cannot be added to this restriction session.",
                        new Dictionary<string, object?>
                        {
                            ["ExpectedRestrictionType"] = RestrictionType,
                            ["ActualRestrictionType"] = restriction.RestrictionType
                        },
                        OperationType.Update
                    );
                }

                if (_activeRestrictionIds.Contains(restriction.Id))
                {
                    throw DomainInvariantViolationException.BrokenState<UserRestrictionSession>(
                        "One or more restrictions are already included in the session.",
                        new Dictionary<string, object?>
                        {
                            ["SessionId"] = Id.Value,
                            ["RestrictionId"] = restriction.Id.Value
                        },
                        OperationType.Update
                    );
                }

                if (!newRestrictionIds.Add(restriction.Id))
                {
                    throw DomainInvariantViolationException.BrokenState<UserRestrictionSession>(
                        "Restrictions being added contain duplicate identifiers.",
                        new Dictionary<string, object?>
                        {
                            ["SessionId"] = Id.Value,
                            ["DuplicateRestrictionId"] = restriction.Id.Value
                        },
                        OperationType.Update
                    );
                }

                addedBlockedMinutes = checked(addedBlockedMinutes + restriction.RestrictionRule.DurationMinutes);
            }

            var updatedTotalBlockedMinutes = checked(TotalBlockedMinutes + addedBlockedMinutes);

            EnsureExpirationFits(CreatedAt, updatedTotalBlockedMinutes, OperationType.Update);

            return (newRestrictionIds, updatedTotalBlockedMinutes);
        }
        #endregion

        #region Behavior (Removal)
        /// <summary>
        /// Перевіряє передані обмеження та визначає наслідок
        /// їх вилучення для сесії у вказаний момент часу,
        /// не змінюючи її поточного стану.
        ///
        /// Метод розрізняє сесію, яка вже завершилася,
        /// і можливі результати вилучення: сесія залишиться
        /// активною, стане порожньою або завершиться через
        /// зменшення загальної тривалості.
        ///
        /// (Validates the supplied restrictions and determines
        /// the effect their removal would have on the session
        /// at the specified time without mutating its current state.
        ///
        /// Distinguishes an already expired session from the possible
        /// removal outcomes: remaining active, becoming empty,
        /// or becoming expired due to the reduced total duration.)
        /// </summary>
        /// <param name="userRestrictions">
        /// Обмеження, наслідок вилучення яких необхідно визначити.
        ///
        /// (The restrictions to remove from the session.)
        /// </param>
        /// <param name="now">
        /// Зафіксований час, відносно якого оцінюється стан сесії.
        ///
        /// (The fixed timestamp at which the session state is evaluated.)
        /// </param>
        /// <returns>
        /// <see cref="RestrictionSessionRemovalEffect.AlreadyExpired"/>,
        /// якщо сесія вже завершилася;
        /// <see cref="RestrictionSessionRemovalEffect.BecomesEmpty"/>,
        /// якщо після вилучення в ній не залишиться обмежень;
        /// <see cref="RestrictionSessionRemovalEffect.BecomesExpired"/>,
        /// якщо після вилучення перерахований час завершення не пізніший за
        /// <paramref name="now"/>; інакше
        /// <see cref="RestrictionSessionRemovalEffect.RemainsActive"/>.
        ///
        /// (<see cref="RestrictionSessionRemovalEffect.AlreadyExpired"/>
        /// if the session has already expired; otherwise,
        /// <see cref="RestrictionSessionRemovalEffect.BecomesEmpty"/>
        /// if no restrictions would remain after removal; otherwise,
        /// <see cref="RestrictionSessionRemovalEffect.BecomesExpired"/>
        /// if the recalculated expiration time is not later than
        /// <paramref name="now"/>; otherwise,
        /// <see cref="RestrictionSessionRemovalEffect.RemainsActive"/>.)
        /// </returns>
        /// <exception cref="DomainInvalidOperationException">
        /// Виникає, якщо колекція порожня або містить null-елементи.
        ///
        /// (Thrown when the collection is empty or contains null entries.)
        /// </exception>
        /// <exception cref="DomainInvariantViolationException">
        /// Виникає, якщо обмеження не належать сесії, мають інший тип,
        /// належать іншому користувачу, дублюються або розрахований
        /// стан сесії є неконсистентним.
        ///
        /// (Thrown when restrictions do not belong to the session, have a
        /// different type or owner, contain duplicate identifiers, or produce an
        /// inconsistent session state.)
        /// </exception>
        internal RestrictionSessionRemovalEffect ValidateCanRemoveRestrictions(
            IReadOnlyCollection<UserRestriction> userRestrictions,
            DateTimeOffset now)
        {
            var removal = PrepareRemoval(userRestrictions, now);

            if (IsExpiredAt(now))
            {
                return RestrictionSessionRemovalEffect.AlreadyExpired;
            }

            var remainingRestrictionCount = _activeRestrictionIds.Count - removal.RestrictionIdsToRemove.Count;

            if (remainingRestrictionCount == 0)
            {
                return RestrictionSessionRemovalEffect.BecomesEmpty;
            }

            var updatedExpirationDate = CreatedAt.AddMinutes(removal.UpdatedTotalBlockedMinutes);

            if (now >= updatedExpirationDate)
            {
                return RestrictionSessionRemovalEffect.BecomesExpired;
            }

            return RestrictionSessionRemovalEffect.RemainsActive;
        }

        /// <summary>
        /// Вилучає передані обмеження зі складу сесії.
        ///
        /// Перед мутацією повторно перевіряє вхідні дані
        /// та обчислює майбутній стан, після чого вилучає
        /// ідентифікатори й оновлює загальну тривалість блокування.
        ///
        /// Метод змінює лише стан сесії та не змінює
        /// статуси самих обмежень.
        ///
        /// (Removes the supplied restrictions from the session.
        ///
        /// Before mutation, revalidates the input and calculates
        /// the resulting state, then removes the identifiers and
        /// updates the total blocked duration.
        ///
        /// The method modifies only the session state and does not
        /// change the statuses of the restrictions themselves.)
        /// </summary>
        /// <param name="userRestrictions">
        /// Обмеження, які необхідно вилучити зі складу сесії.
        ///
        /// (The restrictions to remove from the session.)
        /// </param>
        /// <param name="now">
        /// Зафіксований час виконання операції.
        ///
        /// (The fixed operation timestamp.)
        /// </param>
        /// <remarks>
        /// Після вилучення всіх обмежень дозволений тимчасовий стан порожньої сесії з
        /// нульовою тривалістю. Зовнішній сценарій має вилучити таку сесію з активного
        /// агрегату.
        ///
        /// (Removing every restriction permits a transient empty session with zero
        /// duration. The enclosing operation must remove that session from the active
        /// aggregate.)
        /// </remarks>
        internal void RemoveRestrictions(IReadOnlyCollection<UserRestriction> userRestrictions, DateTimeOffset now)
        {
            var removal = PrepareRemoval(userRestrictions, now);

            _activeRestrictionIds.ExceptWith(removal.RestrictionIdsToRemove);

            TotalBlockedMinutes = removal.UpdatedTotalBlockedMinutes;
        }

        /// <summary>
        /// Перевіряє передані обмеження та обчислює стан сесії
        /// після їх вилучення без виконання мутації.
        ///
        /// Формує унікальний набір ідентифікаторів, обчислює
        /// тривалість, яку необхідно відняти, та перевіряє,
        /// що отриманий стан сесії залишається консистентним.
        ///
        /// (Validates the supplied restrictions and calculates
        /// the session state after their removal without mutating it.
        ///
        /// Builds a unique identifier set, calculates the duration
        /// to subtract, and verifies that the resulting session state
        /// remains consistent.)
        /// </summary>
        /// <param name="userRestrictions">
        /// Обмеження, які необхідно підготувати до вилучення.
        ///
        /// (The restrictions to remove from the session.)
        /// </param>
        /// <param name="now">
        /// Зафіксований час виконання операції.
        ///
        /// (The fixed operation timestamp.)
        /// </param>
        /// <returns>
        /// Ідентифікатори обмежень для вилучення та розрахована
        /// загальна тривалість блокування після операції.
        ///
        /// (The restriction identifiers to remove and the
        /// calculated total blocked duration after removal.)
        /// </returns>
        /// <exception cref="DomainInvalidOperationException">
        /// Виникає, якщо колекція порожня або містить null-елементи.
        ///
        /// (Thrown when the collection is empty or contains null entries.)
        /// </exception>
        /// <exception cref="DomainInvariantViolationException">
        /// Виникає, якщо обмеження не належить сесії, має інший тип,
        /// належить іншому користувачу, дублюється або призводить
        /// до неконсистентного стану сесії.
        ///
        /// (Thrown when restrictions do not belong to the session, have a
        /// different type or owner, contain duplicate identifiers, or
        /// produce an inconsistent session state.)
        /// </exception>
        /// <exception cref="OverflowException">
        /// Виникає, якщо сумарна тривалість обмежень для вилучення
        /// виходить за межі Int32.
        ///
        /// (Thrown when the total duration of restrictions to remove
        /// is outside the Int32 range.)
        /// </exception>
        private (
            IReadOnlyCollection<UserRestrictionId> RestrictionIdsToRemove,
            int UpdatedTotalBlockedMinutes)
            PrepareRemoval(
                IReadOnlyCollection<UserRestriction> userRestrictions,
                DateTimeOffset now)
        {
            DomainGuard.AgainstNull<UserRestrictionSession>(
                OperationType.Update,
                (userRestrictions, nameof(userRestrictions))
            );

            DomainGuard.AgainstEarlierThan<UserRestrictionSession>(
                OperationType.Update,
                (now, nameof(now)),
                (CreatedAt, nameof(CreatedAt))
            );

            var restrictions = userRestrictions.ToArray();

            if (restrictions.Length == 0)
            {
                throw DomainInvalidOperationException.PreconditionFailed<UserRestrictionSession>(
                    nameof(PrepareRemoval),
                    "A non-empty restriction collection.",
                    OperationType.Update,
                    context: new Dictionary<string, object>
                    {
                        ["RestrictionCount"] = restrictions.Length
                    }
                );
            }

            if (restrictions.Any(x => x is null))
            {
                throw DomainInvalidOperationException.PreconditionFailed<UserRestrictionSession>(
                    nameof(PrepareRemoval),
                    "All restrictions must be non-null.",
                    OperationType.Update,
                    context: new Dictionary<string, object>
                    {
                        ["RestrictionCount"] = restrictions.Length,
                        ["NullRestrictionCount"] = restrictions.Count(x => x is null)
                    }
                );
            }

            var restrictionIdsToRemove = new HashSet<UserRestrictionId>();

            var totalMinutesToRemove = 0;

            foreach (var restriction in restrictions)
            {
                ValidateSingleRestriction(restriction);

                if (!restrictionIdsToRemove.Add(restriction.Id))
                {
                    throw DomainInvariantViolationException.BrokenState<UserRestrictionSession>(
                        "Restrictions being removed contain duplicate identifiers.",
                        new Dictionary<string, object?>
                        {
                            ["SessionId"] = Id.Value,
                            ["DuplicateRestrictionId"] = restriction.Id.Value
                        },
                        OperationType.Update
                    );
                }

                totalMinutesToRemove = checked(totalMinutesToRemove + restriction.RestrictionRule.DurationMinutes);
            }

            var updatedTotalBlockedMinutes = checked(TotalBlockedMinutes - totalMinutesToRemove);

            var remainingRestrictionCount = _activeRestrictionIds.Count - restrictionIdsToRemove.Count;

            EnsureSessionConsistency(remainingRestrictionCount, updatedTotalBlockedMinutes);

            return (restrictionIdsToRemove, updatedTotalBlockedMinutes);
        }

        /// <summary>
        /// Перевіряє належність одного обмеження поточній сесії.
        ///
        /// Обмеження повинно належати тому самому користувачу,
        /// мати відповідний тип і бути присутнім серед активних
        /// ідентифікаторів сесії.
        ///
        /// (Validates that a single restriction belongs to the current session.
        ///
        /// The restriction must belong to the same user, have the matching type,
        /// and be present among the session’s active identifiers.)
        /// </summary>
        /// <param name="userRestriction">
        /// Обмеження, належність якого необхідно перевірити.
        ///
        /// (The restriction whose session membership must be validated.)
        /// </param>
        /// <exception cref="DomainInvariantViolationException">
        /// Виникає, якщо обмеження не відповідає стану сесії.
        ///
        /// (Thrown when the restriction does not match the session's ownership, type, or membership.)
        /// </exception>
        private void ValidateSingleRestriction(UserRestriction userRestriction)
        {
            DomainGuard.AgainstNull<UserRestrictionSession>(
                OperationType.Update,
                (userRestriction, nameof(userRestriction))
            );

            if (userRestriction.UserId != UserId)
            {
                throw DomainInvariantViolationException.BrokenState<UserRestrictionSession>(
                    "A restriction belonging to another user cannot be removed from this restriction session.",
                    new Dictionary<string, object?>
                    {
                        ["CurrentUserId"] = UserId,
                        ["TargetUserId"] = userRestriction.UserId
                    },
                    OperationType.Update
                );
            }

            if (userRestriction.RestrictionType != RestrictionType)
            {
                throw DomainInvariantViolationException.BrokenState<UserRestrictionSession>(
                    "A restriction with a different type cannot be removed from this restriction session.",
                    new Dictionary<string, object?>
                    {
                        ["CurrentRestrictionType"] = RestrictionType,
                        ["TargetRestrictionType"] = userRestriction.RestrictionType
                    },
                    OperationType.Update
                );
            }

            if (!_activeRestrictionIds.Contains(userRestriction.Id))
            {
                throw DomainInvariantViolationException.BrokenState<UserRestrictionSession>(
                    "The restriction session does not contain the restriction being removed.",
                    new Dictionary<string, object?>
                    {
                        ["SessionId"] = Id.Value,
                        ["RestrictionId"] = userRestriction.Id.Value
                    },
                    OperationType.Update
                );
            }
        }

        /// <summary>
        /// Перевіряє консистентність розрахованого стану сесії.
        ///
        /// Порожня сесія повинна мати нульову тривалість,
        /// а непорожня — додатну тривалість блокування.
        ///
        /// (Validates the consistency of the calculated session state.
        ///
        /// An empty session must have zero duration, while a non-empty
        /// session must have a positive blocked duration.)
        /// </summary>
        /// <param name="remainingRestrictionCount">
        /// Кількість обмежень, що залишаться в сесії.
        ///
        /// (The number of restrictions that would remain in the session.)
        /// </param>
        /// <param name="updatedTotalBlockedMinutes">
        /// Загальна тривалість блокування після вилучення.
        ///
        /// (The total blocked duration after removal, in minutes.)
        /// </param>
        /// <exception cref="DomainInvariantViolationException">
        /// Виникає, якщо кількість обмежень і тривалість
        /// утворюють неконсистентний стан.
        ///
        /// (Thrown when the restriction count and duration form an inconsistent state.)
        /// </exception>
        private void EnsureSessionConsistency(int remainingRestrictionCount, int updatedTotalBlockedMinutes)
        {
            bool hasConsistentResult = (remainingRestrictionCount, updatedTotalBlockedMinutes) switch
            {
                (0, 0) => true,
                ( > 0, > 0) => true,
                _ => false
            };

            if (!hasConsistentResult)
            {
                throw DomainInvariantViolationException.BrokenState<UserRestrictionSession>(
                    "Removing the restrictions would produce an inconsistent restriction session.",
                    new Dictionary<string, object?>
                    {
                        ["CurrentTotalBlockedMinutes"] = TotalBlockedMinutes,
                        ["UpdatedTotalBlockedMinutes"] = updatedTotalBlockedMinutes,
                        ["RemainingRestrictionCount"] = remainingRestrictionCount
                    },
                    OperationType.Update
                );
            }
        }
        #endregion

        #region Helpers
        /// <summary>
        /// Перевіряє, чи містить сесія точно переданий набір
        /// ідентифікаторів активних обмежень.
        ///
        /// Порівнює як склад множини, так і кількість елементів,
        /// тому дублікати також вважаються невідповідністю.
        ///
        /// (Checks whether the session contains exactly the supplied set
        /// of active restriction identifiers.
        ///
        /// Compares both set membership and element count,
        /// so duplicates are also treated as a mismatch.)
        /// </summary>
        /// <param name="restrictionIds">
        /// Ідентифікатори обмежень для порівняння.
        ///
        /// (The restriction identifiers to compare.)
        /// </param>
        /// <returns>
        /// true, якщо набори ідентифікаторів повністю збігаються; інакше false.
        ///
        /// (true if the identifier collections match exactly; otherwise, false.)
        /// </returns>
        /// <exception cref="DomainInvariantViolationException">
        /// Виникає, якщо колекція ідентифікаторів містить елемент null.
        ///
        /// (Thrown when the identifier collection contains a null entry.)
        /// </exception>
        internal bool ContainsExactly(IEnumerable<UserRestrictionId> restrictionIds)
        {
            DomainGuard.AgainstNull<UserRestrictionSession>(
                OperationType.Read,
                (restrictionIds, nameof(restrictionIds))
            );

            var identifiers = restrictionIds.ToList();

            if (identifiers.Any(id => id is null))
            {
                throw DomainInvariantViolationException.BrokenState<UserRestrictionSession>(
                    "The restriction identifier collection contains a null value.",
                    new Dictionary<string, object?>
                    {
                        ["RestrictionIdentifierCount"] = identifiers.Count
                    },
                    OperationType.Read
                );
            }

            return identifiers.Count == _activeRestrictionIds.Count &&
                _activeRestrictionIds.SetEquals(identifiers);
        }

        /// <summary>
        /// До зміни стану перевіряє, що додавання сумарної тривалості до часу створення
        /// не перевищить DateTimeOffset.MaxValue.
        ///
        /// (Before changing state, checks that adding the total duration to the creation
        /// time will not exceed DateTimeOffset.MaxValue.)
        /// </summary>
        /// <remarks>
        /// Перевірка розрахована на часові значення UTC, які використовує сценарій.
        /// Кінець рівно в MaxValue допустимий.
        ///
        /// (The check assumes the UTC timestamps used by the operation. An expiration
        /// time exactly at MaxValue is allowed.)
        /// </remarks>
        /// <param name="createdAt">
        /// Збережений час створення відповідної сутності.
        ///
        /// (The persisted creation time of the corresponding entity.)
        /// </param>
        /// <param name="totalBlockedMinutes">
        /// Тривалість обмеження у хвилинах.
        ///
        /// (The restriction duration in minutes.)
        /// </param>
        /// <param name="operationType">
        /// Тип доменної операції для діагностики.
        ///
        /// (The domain operation type used in diagnostics.)
        /// </param>
        /// <exception cref="DomainDataInconsistencyException">
        /// Тривалість виходить за доступний діапазон часу після createdAt.
        ///
        /// (The duration exceeds the available time range after createdAt.)
        /// </exception>
        private static void EnsureExpirationFits(
            DateTimeOffset createdAt,
            int totalBlockedMinutes,
            OperationType operationType)
        {
            var duration = TimeSpan.FromMinutes(totalBlockedMinutes);

            if (DateTimeOffset.MaxValue - createdAt < duration)
            {
                throw DomainDataInconsistencyException.ValueOutOfRange<UserRestrictionSession>(
                    nameof(totalBlockedMinutes),
                    totalBlockedMinutes,
                    operationType
                );
            }
        }
        #endregion
    }
}
