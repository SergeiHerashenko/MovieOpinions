using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Guard;
using Authorization.Domain.Common.Models;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Common.ValueObjects.PasswordUser;
using Authorization.Domain.Results;
using Authorization.Domain.UsersPendingRegistration.AggregateChanges;
using Authorization.Domain.UsersPendingRegistration.DomainEvents;
using Authorization.Domain.UsersPendingRegistration.Enums;
using Authorization.Domain.UsersPendingRegistration.Errors;
using Authorization.Domain.UsersPendingRegistration.ValueObjects;

namespace Authorization.Domain.UsersPendingRegistration
{
    /// <summary>
    /// Керує життєвим циклом незавершеної реєстрації, її обліковими даними, токеном
    /// потоку та строком чинності.
    ///
    /// (Manages the lifecycle of a pending registration, its credentials, flow token,
    /// and lifetime.)
    /// </summary>
    /// <remarks>
    /// Очікувані відмови поведінкових операцій повертаються через Result. Зміни для
    /// збереження накопичуються в AggregateChanges, а бізнес-факти — у DomainEvents.
    /// Час операції передається явно. Під час заміни простроченої реєстрації подальша
    /// робота продовжується з новим агрегатом, поверненим Refresh.
    ///
    /// (Expected behavior-operation failures are returned through Result. Persistence
    /// changes accumulate in AggregateChanges, and business facts in DomainEvents.
    /// The operation time is supplied explicitly. When an expired registration is
    /// replaced, subsequent work continues with the new aggregate returned by
    /// Refresh.)
    /// </remarks>
    public sealed class UserPendingRegistration : AggregateRoot<UserPendingRegistrationId, Guid>
    {
        /// <summary>
        /// Строк чинності нового або оновленого потоку реєстрації, що становить одну
        /// годину.
        ///
        /// (The one-hour lifetime of a newly created or refreshed registration flow.)
        /// </summary>
        private static readonly TimeSpan RegistrationLifetime = TimeSpan.FromHours(1);

        #region Properties
        /// <summary>
        /// Логін незавершеної реєстрації, незмінний протягом життя цього екземпляра
        /// агрегату.
        ///
        /// (The pending registration login, which remains unchanged throughout this
        /// aggregate instance's lifetime.)
        /// </summary>
        public Login Login { get; }

        /// <summary>
        /// Пароль у формі хешу, підготовлений для створення користувача. Може бути
        /// замінений під час Refresh.
        ///
        /// (The password represented by its hash, prepared for user creation. It can be
        /// replaced during Refresh.)
        /// </summary>
        public Password Password { get; private set; }

        /// <summary>
        /// Токен поточного потоку реєстрації. Під час оновлення чинної реєстрації
        /// замінюється новим.
        ///
        /// (The current registration flow token. Refreshing a live registration replaces
        /// it with a new token.)
        /// </summary>
        public RegistrationFlowToken RegistrationFlowToken { get; private set; }

        /// <summary>
        /// Граничний момент чинності потоку. Починаючи з цього моменту IsExpired повертає
        /// true.
        ///
        /// (The flow expiration boundary. IsExpired returns true at and after this
        /// instant.)
        /// </summary>
        public DateTimeOffset ExpiresAt { get; private set; }

        /// <summary>
        /// Час операції успішного завершення, переданий у Complete, або null, якщо
        /// реєстрацію не завершено.
        ///
        /// (The successful completion operation time supplied to Complete, or null if the
        /// registration has not completed.)
        /// </summary>
        public DateTimeOffset? CompletedTime { get; private set; }

        /// <summary>
        /// Поточний стан незавершеної реєстрації. Фактична простроченість за часом
        /// перевіряється окремо через IsExpired.
        ///
        /// (The current pending registration state. Actual expiration by time is checked
        /// separately through IsExpired.)
        /// </summary>
        public PendingRegistrationStatus Status { get; private set; }
        #endregion

        #region Creation
        /// <summary>
        /// Ініціалізує нову активну незавершену реєстрацію з переданими обліковими даними
        /// й токеном потоку.
        ///
        /// (Initializes a new active pending registration with the supplied credentials
        /// and flow token.)
        /// </summary>
        /// <remarks>
        /// Встановлює CreatedAt з now, строк чинності на одну годину та CompletedTime у
        /// null. Додавання доменної події й зміни створення виконує фабрика Create.
        ///
        /// (Sets CreatedAt from now, the lifetime to one hour, and CompletedTime to null.
        /// The Create factory records the domain event and creation change.)
        /// </remarks>
        /// <param name="userPendingRegistrationId">
        /// Ідентифікатор нового агрегату.
        ///
        /// (The new aggregate identifier.)
        /// </param>
        /// <param name="login">
        /// Логін незавершеної реєстрації.
        ///
        /// (The pending registration login.)
        /// </param>
        /// <param name="password">
        /// Пароль у формі хешу.
        ///
        /// (The password represented by its hash.)
        /// </param>
        /// <param name="registrationFlowToken">
        /// Токен нового потоку реєстрації.
        ///
        /// (The new registration flow token.)
        /// </param>
        /// <param name="now">
        /// Час створення агрегату й початку строку чинності.
        ///
        /// (The aggregate creation time and the start of its lifetime.)
        /// </param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Додавання строку реєстрації до now виходить за допустимий діапазон
        /// DateTimeOffset.
        ///
        /// (Adding the registration lifetime to now exceeds the supported DateTimeOffset
        /// range.)
        /// </exception>
        private UserPendingRegistration(
            UserPendingRegistrationId userPendingRegistrationId,
            Login login,
            Password password,
            RegistrationFlowToken registrationFlowToken,
            DateTimeOffset now)
            : base(userPendingRegistrationId, now)
        {
            Login = login;
            Password = password;
            RegistrationFlowToken = registrationFlowToken;
            ExpiresAt = now.Add(RegistrationLifetime);
            CompletedTime = null;
            Status = PendingRegistrationStatus.Active;
        }

        /// <summary>
        /// Створює активну незавершену реєстрацію з новими ідентифікатором і токеном
        /// потоку.
        ///
        /// (Creates an active pending registration with a new identifier and flow token.)
        /// </summary>
        /// <remarks>
        /// Фіксує UserPendingRegistrationCreated для збереження нового запису та
        /// UserRegistrationRequestedEvent для подальшої обробки запиту. Початковий строк
        /// чинності становить одну годину.
        ///
        /// (Records UserPendingRegistrationCreated to persist the new record and
        /// UserRegistrationRequestedEvent for subsequent request handling. The initial
        /// lifetime is one hour.)
        /// </remarks>
        /// <param name="login">
        /// Логін, для якого розпочинається реєстрація.
        ///
        /// (The login for which registration is initiated.)
        /// </param>
        /// <param name="password">
        /// Підготовлений пароль у формі хешу.
        ///
        /// (The prepared password represented by its hash.)
        /// </param>
        /// <param name="now">
        /// Зафіксований час створення реєстрації.
        ///
        /// (The captured registration creation time.)
        /// </param>
        /// <returns>
        /// Новий активний агрегат із записаними зміною створення та доменною подією
        /// запиту реєстрації.
        ///
        /// (A new active aggregate with a recorded creation change and registration
        /// request domain event.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Логін або пароль дорівнює null.
        ///
        /// (The login or password is null.)
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Додавання строку реєстрації до now виходить за допустимий діапазон
        /// DateTimeOffset.
        ///
        /// (Adding the registration lifetime to now exceeds the supported DateTimeOffset
        /// range.)
        /// </exception>
        public static UserPendingRegistration Create(
            Login login,
            Password password,
            DateTimeOffset now)
        {
            DomainGuard.AgainstNull<UserPendingRegistration>(
                OperationType.Create,
                (login, nameof(login)),
                (password, nameof(password))
            );

            var userPendingRegistration = new UserPendingRegistration(
                UserPendingRegistrationId.Create(),
                login,
                password,
                RegistrationFlowToken.Create(),
                now
            );

            userPendingRegistration.AddRegistrationRequestedEvent(now);

            userPendingRegistration.AddAggregateChange(
                new UserPendingRegistrationCreated(
                    userPendingRegistration,
                    now
                )
            );

            return userPendingRegistration;
        }
        #endregion

        #region Restoration
        /// <summary>
        /// Відновлює поля агрегату з попередньо перевірених збережених значень.
        ///
        /// (Restores the aggregate fields from previously validated persisted values.)
        /// </summary>
        /// <remarks>
        /// Зберігає переданий стан без генерації нового токена, подій або змін агрегату.
        ///
        /// (Stores the supplied state without generating a new token, events, or
        /// aggregate changes.)
        /// </remarks>
        /// <param name="userPendingRegistrationId">
        /// Збережений ідентифікатор агрегату.
        ///
        /// (The persisted aggregate identifier.)
        /// </param>
        /// <param name="login">
        /// Збережений логін реєстрації.
        ///
        /// (The persisted registration login.)
        /// </param>
        /// <param name="password">
        /// Збережений пароль у формі хешу.
        ///
        /// (The persisted password represented by its hash.)
        /// </param>
        /// <param name="registrationFlowToken">
        /// Збережений токен потоку.
        ///
        /// (The persisted flow token.)
        /// </param>
        /// <param name="createdAt">
        /// Збережений час створення агрегату.
        ///
        /// (The persisted aggregate creation time.)
        /// </param>
        /// <param name="expiresAt">
        /// Збережений граничний момент чинності потоку.
        ///
        /// (The persisted flow expiration boundary.)
        /// </param>
        /// <param name="confirmationTime">
        /// Збережений час операції завершення, який записується у CompletedTime, або
        /// null.
        ///
        /// (The persisted completion operation time assigned to CompletedTime, or null.)
        /// </param>
        /// <param name="status">
        /// Збережений статус незавершеної реєстрації.
        ///
        /// (The persisted pending registration status.)
        /// </param>
        private UserPendingRegistration(
            UserPendingRegistrationId userPendingRegistrationId,
            Login login,
            Password password,
            RegistrationFlowToken registrationFlowToken,
            DateTimeOffset createdAt,
            DateTimeOffset expiresAt,
            DateTimeOffset? confirmationTime,
            PendingRegistrationStatus status)
            : base(userPendingRegistrationId, createdAt)
        {
            Login = login;
            Password = password;
            RegistrationFlowToken = registrationFlowToken;
            ExpiresAt = expiresAt;
            CompletedTime = confirmationTime;
            Status = status;
        }

        /// <summary>
        /// Відновлює незавершену реєстрацію зі збереженого стану після перевірки
        /// обов'язкових значень і доменних інваріантів.
        ///
        /// (Restores a pending registration from persisted state after validating
        /// required values and domain invariants.)
        /// </summary>
        /// <remarks>
        /// Поточний системний час не використовується. Статус Active або Processing може
        /// бути відновлено зі строком, який уже сплив за поточним часом. Колекції подій і
        /// змін після відновлення порожні.
        ///
        /// (The current system time is not used. An Active or Processing status can be
        /// restored with a lifetime that has already elapsed at the current time. Event
        /// and change collections are empty after restoration.)
        /// </remarks>
        /// <param name="userPendingRegistrationId">
        /// Збережений ідентифікатор агрегату.
        ///
        /// (The persisted aggregate identifier.)
        /// </param>
        /// <param name="login">
        /// Збережений логін реєстрації.
        ///
        /// (The persisted registration login.)
        /// </param>
        /// <param name="password">
        /// Збережений пароль у формі хешу.
        ///
        /// (The persisted password represented by its hash.)
        /// </param>
        /// <param name="registrationFlowToken">
        /// Збережений токен потоку.
        ///
        /// (The persisted flow token.)
        /// </param>
        /// <param name="createdAt">
        /// Збережений час створення агрегату.
        ///
        /// (The persisted aggregate creation time.)
        /// </param>
        /// <param name="expiresAt">
        /// Збережений граничний момент чинності потоку.
        ///
        /// (The persisted flow expiration boundary.)
        /// </param>
        /// <param name="confirmationTime">
        /// Збережений час операції завершення, який записується у CompletedTime, або
        /// null.
        ///
        /// (The persisted completion operation time assigned to CompletedTime, or null.)
        /// </param>
        /// <param name="status">
        /// Збережений статус незавершеної реєстрації.
        ///
        /// (The persisted pending registration status.)
        /// </param>
        /// <returns>
        /// Відновлений агрегат зі збереженими значеннями полів.
        ///
        /// (The restored aggregate containing the persisted field values.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Ідентифікатор, логін, пароль або токен відсутній; або status не є визначеним
        /// значенням переліку.
        ///
        /// (The identifier, login, password, or token is null; or status is not a defined
        /// enum value.)
        /// </exception>
        /// <exception cref="DomainInvariantViolationException">
        /// ExpiresAt не пізніше CreatedAt; або статус і час завершення утворюють
        /// неузгоджений стан.
        ///
        /// (ExpiresAt is not later than CreatedAt; or the status and completion time form
        /// an inconsistent state.)
        /// </exception>
        public static UserPendingRegistration Restore(
            UserPendingRegistrationId userPendingRegistrationId,
            Login login,
            Password password,
            RegistrationFlowToken registrationFlowToken,
            DateTimeOffset createdAt,
            DateTimeOffset expiresAt,
            DateTimeOffset? confirmationTime,
            PendingRegistrationStatus status)
        {
            DomainGuard.AgainstNull<UserPendingRegistration>(
                OperationType.Restore,
                (userPendingRegistrationId, nameof(userPendingRegistrationId)),
                (login, nameof(login)),
                (password, nameof(password)),
                (registrationFlowToken, nameof(registrationFlowToken))
            );

            ValidateRestoredState(
                createdAt,
                expiresAt,
                confirmationTime,
                status
            );

            return new UserPendingRegistration(
                userPendingRegistrationId,
                login,
                password,
                registrationFlowToken,
                createdAt,
                expiresAt,
                confirmationTime,
                status
            );
        }
        #endregion

        #region Validation
        /// <summary>
        /// Перевіряє часові межі та узгодженість статусу й часу завершення відновлюваної
        /// реєстрації.
        ///
        /// (Validates the time boundaries and the consistency of the status and
        /// completion time of a restored registration.)
        /// </summary>
        /// <remarks>
        /// Для Active, Processing та Expired час завершення має бути null. Для Completed
        /// він обов'язковий і має належати інтервалу CreatedAt &lt;= confirmationTime
        /// &lt; ExpiresAt. ExpiresAt завжди має бути пізніше CreatedAt.
        ///
        /// (For Active, Processing, and Expired, the completion time must be null. For
        /// Completed, it is required and must satisfy CreatedAt &lt;= confirmationTime
        /// &lt; ExpiresAt. ExpiresAt must always be later than CreatedAt.)
        /// </remarks>
        /// <param name="createdAt">
        /// Час створення агрегату.
        ///
        /// (The aggregate creation time.)
        /// </param>
        /// <param name="expiresAt">
        /// Граничний момент чинності потоку.
        ///
        /// (The flow expiration boundary.)
        /// </param>
        /// <param name="confirmationTime">
        /// Час операції успішного завершення або null.
        ///
        /// (The successful completion operation time, or null.)
        /// </param>
        /// <param name="status">
        /// Статус відновлюваної реєстрації.
        ///
        /// (The restored registration status.)
        /// </param>
        /// <exception cref="DomainDataInconsistencyException">
        /// Status не є визначеним значенням PendingRegistrationStatus.
        ///
        /// (Status is not a defined PendingRegistrationStatus value.)
        /// </exception>
        /// <exception cref="DomainInvariantViolationException">
        /// Порушені часові межі або узгодженість статусу та часу завершення.
        ///
        /// (The time boundaries or status and completion time consistency are violated.)
        /// </exception>
        private static void ValidateRestoredState(
            DateTimeOffset createdAt,
            DateTimeOffset expiresAt,
            DateTimeOffset? confirmationTime,
            PendingRegistrationStatus status)
        {
            DomainGuard.AgainstUndefinedEnum<UserPendingRegistration>(
                OperationType.Restore,
                (status, nameof(status))
            );

            if (expiresAt <= createdAt)
            {
                throw DomainInvariantViolationException.BrokenState<UserPendingRegistration>(
                    "Expiration time must be later than creation time.",
                    new Dictionary<string, object?>
                    {
                        ["CreatedAt"] = createdAt,
                        ["ExpiresAt"] = expiresAt
                    },
                    OperationType.Restore
                );
            }

            bool isValidState = (status, confirmationTime) switch
            {
                (PendingRegistrationStatus.Active, null) => true,

                (PendingRegistrationStatus.Processing, null) => true,

                (PendingRegistrationStatus.Completed, not null) =>
                    confirmationTime.Value >= createdAt &&
                    confirmationTime.Value < expiresAt,

                (PendingRegistrationStatus.Expired, null) => true,

                _ => false
            };

            if (!isValidState)
            {
                throw DomainInvariantViolationException.BrokenState<UserPendingRegistration>(
                    $"Invalid combination of registration status: '{status}', " +
                    $"confirmation time: '{confirmationTime}', and expiration time '{expiresAt}'.",
                    new Dictionary<string, object?>
                    {
                        ["Status"] = status,
                        ["ConfirmationTime"] = confirmationTime,
                        ["CreatedAt"] = createdAt,
                        ["ExpiresAt"] = expiresAt
                    },
                    OperationType.Restore
                );
            }
        }
        #endregion

        #region Behavior (Refresh)
        /// <summary>
        /// Оновлює чинну активну реєстрацію або замінює прострочену реєстрацію новим
        /// агрегатом.
        ///
        /// (Refreshes a live active registration or replaces an expired registration with
        /// a new aggregate.)
        /// </summary>
        /// <remarks>
        /// Для чинного Active зберігає ідентифікатор, замінює пароль і токен, починає
        /// новий строк чинності та додає Updated і подію запиту реєстрації. Для Expired
        /// або Active зі спливлим строком створює новий агрегат, позначає старий об'єкт
        /// Expired і додає до нового зміни Created(new) та Deleted(old) у такому порядку.
        /// Подальше збереження й обробка подій мають використовувати агрегат із Value
        /// успішного результату.
        ///
        /// (For a live Active registration, preserves the identifier, replaces the
        /// password and token, starts a new lifetime, and records Updated and a
        /// registration request event. For Expired or Active with an elapsed lifetime,
        /// creates a new aggregate, marks the old object Expired, and records
        /// Created(new) followed by Deleted(old) on the new aggregate. Subsequent
        /// persistence and event handling must use the aggregate from the successful
        /// result's Value.)
        /// </remarks>
        /// <param name="registrationFlowToken">
        /// Токен, який має відповідати поточному потоку реєстрації.
        ///
        /// (The token that must match the current registration flow.)
        /// </param>
        /// <param name="password">
        /// Новий підготовлений пароль у формі хешу.
        ///
        /// (The new prepared password represented by its hash.)
        /// </param>
        /// <param name="now">
        /// Зафіксований час поточної операції, не раніше CreatedAt.
        ///
        /// (The captured time of the current operation, not earlier than CreatedAt.)
        /// </param>
        /// <returns>
        /// Успіх із тим самим оновленим екземпляром або новим агрегатом заміни. Для
        /// неправильного токена, Processing або Completed повертає відмову без зміни
        /// стану.
        ///
        /// (Success containing the same refreshed instance or a new replacement
        /// aggregate. An invalid token, Processing, or Completed returns a failure
        /// without changing the state.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Токен або пароль дорівнює null; або now передує CreatedAt.
        ///
        /// (The token or password is null; or now precedes CreatedAt.)
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Додавання строку реєстрації до now виходить за допустимий діапазон
        /// DateTimeOffset.
        ///
        /// (Adding the registration lifetime to now exceeds the supported DateTimeOffset
        /// range.)
        /// </exception>
        public Result<UserPendingRegistration> Refresh(
            RegistrationFlowToken registrationFlowToken,
            Password password,
            DateTimeOffset now)
        {
            EnsureValidUpdateArguments(
                registrationFlowToken,
                now
            );

            DomainGuard.AgainstNull<UserPendingRegistration>(
                OperationType.Update,
                (password, nameof(password))
            );

            var validationToken = ValidateFlowToken(registrationFlowToken);

            if (validationToken.IsFailure)
            {
                return Result<UserPendingRegistration>.Failure(validationToken.Errors);
            }

            if (Status == PendingRegistrationStatus.Processing ||
                Status == PendingRegistrationStatus.Completed)
            {
                return Result<UserPendingRegistration>.Failure(
                    PendingRegistrationErrors.InvalidStatusTransition<UserPendingRegistration>(
                        Status,
                        PendingRegistrationStatus.Active
                    )
                );
            }

            if (Status == PendingRegistrationStatus.Expired || IsExpired(now))
            {
                return Result<UserPendingRegistration>.Success(
                    ReplaceExpiredRegistration(
                        password,
                        now
                    )
                );
            }

            Password = password;
            RegistrationFlowToken = RegistrationFlowToken.Create();
            ExpiresAt = now.Add(RegistrationLifetime);
            Status = PendingRegistrationStatus.Active;

            AddUpdateChange(now);

            AddRegistrationRequestedEvent(now);

            return Result<UserPendingRegistration>.Success(this);
        }
        #endregion

        #region Behavior (StartProcessing)
        /// <summary>
        /// Переводить чинну активну реєстрацію в Processing для виконання фінальної
        /// обробки.
        ///
        /// (Transitions a live active registration to Processing for final processing.)
        /// </summary>
        /// <remarks>
        /// Після перевірки аргументів, токена, статусу та строку змінює статус і додає
        /// UserPendingRegistrationUpdated. Відмова через простроченість не позначає
        /// агрегат Expired і не додає зміну видалення.
        ///
        /// (After validating the arguments, token, status, and lifetime, changes the
        /// status and records UserPendingRegistrationUpdated. Rejection due to expiration
        /// does not mark the aggregate Expired or record a deletion change.)
        /// </remarks>
        /// <param name="registrationFlowToken">
        /// Токен, який має відповідати поточному потоку реєстрації.
        ///
        /// (The token that must match the current registration flow.)
        /// </param>
        /// <param name="now">
        /// Зафіксований час поточної операції, не раніше CreatedAt.
        ///
        /// (The captured time of the current operation, not earlier than CreatedAt.)
        /// </param>
        /// <returns>
        /// Успіх після переходу Active -&gt; Processing; або відмова через неправильний
        /// токен, непридатний статус чи спливлий строк без зміни стану.
        ///
        /// (Success after the Active -&gt; Processing transition; or a failure for an
        /// invalid token, an unsuitable status, or an elapsed lifetime without changing
        /// the state.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Токен відсутній або now передує CreatedAt.
        ///
        /// (The token is null or now precedes CreatedAt.)
        /// </exception>
        public Result StartProcessing(
            RegistrationFlowToken registrationFlowToken,
            DateTimeOffset now)
        {
            var validateStatus = ValidateStatusTransition(
                registrationFlowToken,
                PendingRegistrationStatus.Active,
                PendingRegistrationStatus.Processing,
                now
            );

            if (validateStatus.IsFailure)
            {
                return Result.Failure(validateStatus.Errors);
            }

            var expirationCheck = EnsureNotExpired(now);

            if (expirationCheck.IsFailure)
            {
                return expirationCheck;
            }

            Status = PendingRegistrationStatus.Processing;

            AddUpdateChange(now);

            return Result.Success();
        }
        #endregion

        #region Behavior (ReturnToActive)
        /// <summary>
        /// Повертає реєстрацію з Processing до Active для відновлення потоку після
        /// невдалої фінальної обробки.
        ///
        /// (Returns a registration from Processing to Active to recover the flow after
        /// unsuccessful final processing.)
        /// </summary>
        /// <remarks>
        /// Повернення допускається і після завершення строку чинності. Пароль, токен та
        /// ExpiresAt зберігаються без змін. Додається UserPendingRegistrationUpdated;
        /// нова подія запиту реєстрації не створюється.
        ///
        /// (Recovery is allowed even after the lifetime has elapsed. The password, token,
        /// and ExpiresAt are preserved. UserPendingRegistrationUpdated is recorded; no
        /// new registration request event is created.)
        /// </remarks>
        /// <param name="registrationFlowToken">
        /// Токен, який має відповідати поточному потоку реєстрації.
        ///
        /// (The token that must match the current registration flow.)
        /// </param>
        /// <param name="now">
        /// Зафіксований час поточної операції, не раніше CreatedAt.
        ///
        /// (The captured time of the current operation, not earlier than CreatedAt.)
        /// </param>
        /// <returns>
        /// Успіх після переходу Processing -&gt; Active; або відмова через неправильний
        /// токен чи непридатний статус без зміни стану.
        ///
        /// (Success after the Processing -&gt; Active transition; or a failure for an
        /// invalid token or an unsuitable status without changing the state.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Токен відсутній або now передує CreatedAt.
        ///
        /// (The token is null or now precedes CreatedAt.)
        /// </exception>
        public Result ReturnToActive(
            RegistrationFlowToken registrationFlowToken,
            DateTimeOffset now)
        {
            var validateStatus = ValidateStatusTransition(
                registrationFlowToken,
                PendingRegistrationStatus.Processing,
                PendingRegistrationStatus.Active,
                now
            );

            if (validateStatus.IsFailure)
            {
                return Result.Failure(validateStatus.Errors);
            }

            Status = PendingRegistrationStatus.Active;

            AddUpdateChange(now);

            return Result.Success();
        }
        #endregion

        #region Behavior (Complete)
        /// <summary>
        /// Завершує реєстрацію зі статусом Processing, записує час операції завершення та
        /// фіксує видалення її запису.
        ///
        /// (Completes a registration in Processing, records its completion operation
        /// time, and records deletion of its record.)
        /// </summary>
        /// <remarks>
        /// Перевірка строку та CompletedTime використовують переданий now. Для кроків
        /// однієї багатокрокової операції передається зафіксований час цієї операції.
        /// Після успіху об'єкт має статус Completed, а AggregateChanges містить додану
        /// зміну Deleted.
        ///
        /// (The lifetime check and CompletedTime use the supplied now. Steps belonging to
        /// one multi-step operation receive that operation's captured time. After
        /// success, the object has the Completed status and AggregateChanges contains an
        /// appended Deleted change.)
        /// </remarks>
        /// <param name="registrationFlowToken">
        /// Токен, який має відповідати поточному потоку реєстрації.
        ///
        /// (The token that must match the current registration flow.)
        /// </param>
        /// <param name="now">
        /// Зафіксований час операції, який записується у CompletedTime. Має бути не
        /// раніше CreatedAt і раніше ExpiresAt.
        ///
        /// (The captured operation time assigned to CompletedTime. It must be at or after
        /// CreatedAt and before ExpiresAt.)
        /// </param>
        /// <returns>
        /// Успіх після завершення; або відмова через неправильний токен, статус поза
        /// Processing чи спливлий строк без зміни стану.
        ///
        /// (Success after completion; or a failure for an invalid token, a status other
        /// than Processing, or an elapsed lifetime without changing the state.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Токен відсутній або now передує CreatedAt.
        ///
        /// (The token is null or now precedes CreatedAt.)
        /// </exception>
        public Result Complete(
            RegistrationFlowToken registrationFlowToken,
            DateTimeOffset now)
        {
            var validateStatus = ValidateStatusTransition(
                registrationFlowToken,
                PendingRegistrationStatus.Processing,
                PendingRegistrationStatus.Completed,
                now
            );

            if (validateStatus.IsFailure)
            {
                return Result.Failure(validateStatus.Errors);
            }

            var expirationCheck = EnsureNotExpired(now);

            if (expirationCheck.IsFailure)
            {
                return expirationCheck;
            }

            Status = PendingRegistrationStatus.Completed;
            CompletedTime = now;

            AddDeletionChange(
                Id,
                now
            );

            return Result.Success();
        }
        #endregion

        #region Behavior (Expired)
        /// <summary>
        /// Позначає активну реєстрацію простроченою після завершення строку та додає
        /// зміну видалення її запису.
        ///
        /// (Marks an active registration expired after its lifetime has elapsed and
        /// records deletion of its record.)
        /// </summary>
        /// <remarks>
        /// Допускається лише перехід Active -&gt; Expired за умови now &gt;= ExpiresAt.
        /// Статус Processing не завершується цим методом. При відмові поля агрегату та
        /// колекції змін і подій залишаються незмінними.
        ///
        /// (Only the Active -&gt; Expired transition is allowed, provided now &gt;=
        /// ExpiresAt. This method does not expire a Processing registration. On failure,
        /// the aggregate fields and the change and event collections remain unchanged.)
        /// </remarks>
        /// <param name="registrationFlowToken">
        /// Токен, який має відповідати поточному потоку реєстрації.
        ///
        /// (The token that must match the current registration flow.)
        /// </param>
        /// <param name="now">
        /// Зафіксований час поточної операції, не раніше CreatedAt.
        ///
        /// (The captured time of the current operation, not earlier than CreatedAt.)
        /// </param>
        /// <returns>
        /// Успіх із доданою зміною Deleted; або відмова через неправильний токен,
        /// непридатний статус чи строк, який ще не сплив.
        ///
        /// (Success with an appended Deleted change; or a failure for an invalid token,
        /// an unsuitable status, or a lifetime that has not elapsed yet.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Токен відсутній або now передує CreatedAt.
        ///
        /// (The token is null or now precedes CreatedAt.)
        /// </exception>
        public Result Expire(
            RegistrationFlowToken registrationFlowToken,
            DateTimeOffset now)
        {
            var validateStatus = ValidateStatusTransition(
                registrationFlowToken,
                PendingRegistrationStatus.Active,
                PendingRegistrationStatus.Expired,
                now
            );

            if (validateStatus.IsFailure)
            {
                return Result.Failure(validateStatus.Errors);
            }

            if (!IsExpired(now))
            {
                return Result.Failure(PendingRegistrationErrors.RegistrationNotExpired<UserPendingRegistration>());
            }

            Status = PendingRegistrationStatus.Expired;

            AddDeletionChange(
                Id,
                now
            );

            return Result.Success();
        }
        #endregion

        #region Queries
        /// <summary>
        /// Визначає, чи досягнуто граничного моменту чинності потоку реєстрації.
        ///
        /// (Determines whether the registration flow expiration boundary has been
        /// reached.)
        /// </summary>
        /// <remarks>
        /// Порівнює переданий момент з ExpiresAt незалежно від Status і не змінює
        /// агрегат.
        ///
        /// (Compares the supplied instant with ExpiresAt independently of Status and does
        /// not modify the aggregate.)
        /// </remarks>
        /// <param name="pointInTime">
        /// Момент часу, на який перевіряється строк чинності.
        ///
        /// (The instant at which the lifetime is checked.)
        /// </param>
        /// <returns>
        /// true, якщо pointInTime дорівнює ExpiresAt або пізніше; інакше false.
        ///
        /// (true if pointInTime is equal to or later than ExpiresAt; otherwise false.)
        /// </returns>
        public bool IsExpired(DateTimeOffset pointInTime)
            => pointInTime >= ExpiresAt;
        #endregion

        #region Behavior
        /// <summary>
        /// Перевіряє обов'язковий токен і часову допустимість аргументів операції зміни
        /// агрегату.
        ///
        /// (Validates the required token and the time validity of the arguments of an
        /// aggregate update operation.)
        /// </summary>
        /// <remarks>
        /// Перевіряє наявність токена та умову now &gt;= CreatedAt через DomainGuard.
        /// Відповідність значення токена поточному потоку перевіряється окремо.
        ///
        /// (Uses DomainGuard to check that the token is present and now &gt;= CreatedAt.
        /// Whether the token value matches the current flow is checked separately.)
        /// </remarks>
        /// <param name="registrationFlowToken">
        /// Токен потоку, який має бути ненульовим.
        ///
        /// (The flow token, which must be non-null.)
        /// </param>
        /// <param name="now">
        /// Зафіксований час поточної операції, не раніше CreatedAt.
        ///
        /// (The captured time of the current operation, not earlier than CreatedAt.)
        /// </param>
        /// <exception cref="DomainDataInconsistencyException">
        /// Токен відсутній або now передує CreatedAt.
        ///
        /// (The token is null or now precedes CreatedAt.)
        /// </exception>
        private void EnsureValidUpdateArguments(
            RegistrationFlowToken registrationFlowToken,
            DateTimeOffset now)
        {
            DomainGuard.AgainstNull<UserPendingRegistration>(
                OperationType.Update,
                (registrationFlowToken, nameof(registrationFlowToken))
            );

            DomainGuard.AgainstEarlierThan<UserPendingRegistration>(
                OperationType.Update,
                (now, nameof(now)),
                (CreatedAt, nameof(CreatedAt))
            );
        }

        /// <summary>
        /// Перевіряє відповідність переданого токена поточному токену реєстраційного
        /// потоку.
        ///
        /// (Checks whether the supplied token matches the current registration flow
        /// token.)
        /// </summary>
        /// <remarks>
        /// Викликається після перевірки аргументів. Не змінює стан агрегату та не
        /// перевіряє строк чинності.
        ///
        /// (Called after argument validation. Does not modify the aggregate state or
        /// check its lifetime.)
        /// </remarks>
        /// <param name="registrationFlowToken">
        /// Токен, який має відповідати поточному потоку реєстрації.
        ///
        /// (The token that must match the current registration flow.)
        /// </param>
        /// <returns>
        /// Успіх, якщо токени рівні за значенням; інакше відмова InvalidFlowToken.
        ///
        /// (Success if the tokens are equal by value; otherwise an InvalidFlowToken
        /// failure.)
        /// </returns>
        private Result ValidateFlowToken(RegistrationFlowToken registrationFlowToken)
        {
            if (!RegistrationFlowToken.Equals(registrationFlowToken))
            {
                return Result.Failure(
                    PendingRegistrationErrors.InvalidFlowToken<UserPendingRegistration>()
                );
            }

            return Result.Success();
        }

        /// <summary>
        /// Перевіряє, що за переданим часом строк чинності реєстрації ще не сплив.
        ///
        /// (Checks that the registration lifetime has not elapsed at the supplied time.)
        /// </summary>
        /// <remarks>
        /// Повертає результат перевірки строку без зміни статусу, подій або змін
        /// агрегату. Статус не враховується цією перевіркою.
        ///
        /// (Returns the lifetime check result without changing the status, events, or
        /// aggregate changes. This check does not consider the status.)
        /// </remarks>
        /// <param name="now">
        /// Момент часу, який порівнюється з ExpiresAt.
        ///
        /// (The instant compared with ExpiresAt.)
        /// </param>
        /// <returns>
        /// Успіх, якщо now раніше ExpiresAt; інакше відмова ExpiredRegistration.
        ///
        /// (Success if now is before ExpiresAt; otherwise an ExpiredRegistration
        /// failure.)
        /// </returns>
        private Result EnsureNotExpired(DateTimeOffset now)
        {
            if (IsExpired(now))
            {
                return Result.Failure(
                    PendingRegistrationErrors.ExpiredRegistration<UserPendingRegistration>()
                );
            }

            return Result.Success();
        }

        /// <summary>
        /// Додає до AggregateChanges зміну оновлення з поточними значеннями змінюваних
        /// полів реєстрації.
        ///
        /// (Appends an update change to AggregateChanges using the current values of the
        /// registration's mutable fields.)
        /// </summary>
        /// <remarks>
        /// Викликається після застосування зміни стану. Записує ідентифікатор, пароль,
        /// токен, ExpiresAt, CompletedTime, Status і переданий час зміни.
        ///
        /// (Called after applying the state change. Records the identifier, password,
        /// token, ExpiresAt, CompletedTime, Status, and the supplied change time.)
        /// </remarks>
        /// <param name="now">
        /// Час операції, що спричинила оновлення стану.
        ///
        /// (The time of the operation that updated the state.)
        /// </param>
        private void AddUpdateChange(DateTimeOffset now)
        {
            AddAggregateChange(
                new UserPendingRegistrationUpdated(
                    Id,
                    Password,
                    RegistrationFlowToken,
                    ExpiresAt,
                    CompletedTime,
                    Status,
                    now
                )
            );
        }

        /// <summary>
        /// Додає до AggregateChanges зміну видалення реєстраційного запису за переданим
        /// ідентифікатором.
        ///
        /// (Appends a registration record deletion change to AggregateChanges using the
        /// supplied identifier.)
        /// </summary>
        /// <remarks>
        /// Під час заміни простроченої реєстрації викликається на новому агрегаті з
        /// ідентифікатором старого запису. Сам метод не змінює Status.
        ///
        /// (During replacement of an expired registration, it is called on the new
        /// aggregate with the old record's identifier. The method itself does not change
        /// Status.)
        /// </remarks>
        /// <param name="userPendingRegistrationId">
        /// Ідентифікатор запису, який потрібно видалити; може належати старому агрегату,
        /// що замінюється.
        ///
        /// (The identifier of the record to delete; it can belong to the old aggregate
        /// being replaced.)
        /// </param>
        /// <param name="now">
        /// Час операції, що спричинила видалення.
        ///
        /// (The time of the operation that caused the deletion.)
        /// </param>
        private void AddDeletionChange(
            UserPendingRegistrationId userPendingRegistrationId,
            DateTimeOffset now)
        {
            AddAggregateChange(
                new UserPendingRegistrationDeleted(
                    userPendingRegistrationId,
                    now
                )
            );
        }

        /// <summary>
        /// Додає до DomainEvents подію запиту реєстрації для поточних Id і Login
        /// агрегату.
        ///
        /// (Appends a registration request event to DomainEvents using the aggregate's
        /// current Id and Login.)
        /// </summary>
        /// <remarks>
        /// Використовується під час створення нового потоку та оновлення чинної
        /// реєстрації. Записує подію для подальшої обробки.
        ///
        /// (Used when creating a new flow and refreshing a live registration. Records the
        /// event for subsequent handling.)
        /// </remarks>
        /// <param name="now">
        /// Час запиту реєстрації.
        ///
        /// (The registration request time.)
        /// </param>
        private void AddRegistrationRequestedEvent(DateTimeOffset now)
        {
            AddDomainEvent(
                new UserRegistrationRequestedEvent(
                    Id,
                    Login,
                    now
                )
            );
        }

        /// <summary>
        /// Створює нову реєстрацію з тим самим логіном і формує на новому агрегаті зміни
        /// для заміни старого запису.
        ///
        /// (Creates a new registration with the same login and records on the new
        /// aggregate the changes needed to replace the old record.)
        /// </summary>
        /// <remarks>
        /// Викликається з Refresh після перевірки аргументів, токена й допустимого
        /// статусу. Спочатку успішно створює новий агрегат, потім позначає старий об'єкт
        /// Expired і додає до нового зміну видалення старого Id. Порядок змін нового
        /// агрегату: Created(new), потім Deleted(old). Подія запиту реєстрації належить
        /// новому потоку.
        ///
        /// (Called from Refresh after validating the arguments, token, and allowed
        /// status. First successfully creates the new aggregate, then marks the old
        /// object Expired and appends to the new aggregate a deletion change for the old
        /// Id. The new aggregate's change order is Created(new), then Deleted(old). The
        /// registration request event belongs to the new flow.)
        /// </remarks>
        /// <param name="password">
        /// Попередньо перевірений пароль у формі хешу для нового потоку.
        ///
        /// (The previously validated password represented by its hash for the new flow.)
        /// </param>
        /// <param name="now">
        /// Зафіксований час створення нового потоку та заміни старого.
        ///
        /// (The captured time of the new flow's creation and the old flow's replacement.)
        /// </param>
        /// <returns>
        /// Новий активний агрегат із новими Id і токеном, власною подією запиту та
        /// змінами створення нового й видалення старого запису.
        ///
        /// (A new active aggregate with a new Id and token, its own request event, and
        /// changes to create the new record and delete the old one.)
        /// </returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Додавання строку реєстрації до now виходить за допустимий діапазон
        /// DateTimeOffset.
        ///
        /// (Adding the registration lifetime to now exceeds the supported DateTimeOffset
        /// range.)
        /// </exception>
        private UserPendingRegistration ReplaceExpiredRegistration(
            Password password,
            DateTimeOffset now)
        {
            var newPendingRegistration = Create(
                    Login,
                    password,
                    now
                );

            Status = PendingRegistrationStatus.Expired;

            newPendingRegistration.AddDeletionChange(
                Id,
                now
            );

            return newPendingRegistration;
        }

        /// <summary>
        /// Перевіряє аргументи операції, відповідність токена та збіг поточного статусу з
        /// очікуваним вихідним станом.
        ///
        /// (Validates the operation arguments, token match, and whether the current
        /// status matches the expected source state.)
        /// </summary>
        /// <remarks>
        /// Порядок перевірок: аргументи, токен, вихідний статус. targetStatus
        /// використовується для опису недопустимого переходу. Метод не змінює статус і не
        /// перевіряє строк; правила конкретної дії задає публічний метод.
        ///
        /// (Validation order is arguments, token, then source status. targetStatus is
        /// used to describe an invalid transition. The method does not change the status
        /// or check the lifetime; the public method defines the rules of the specific
        /// operation.)
        /// </remarks>
        /// <param name="registrationFlowToken">
        /// Токен, який має відповідати поточному потоку реєстрації.
        ///
        /// (The token that must match the current registration flow.)
        /// </param>
        /// <param name="expectedStatus">
        /// Статус, який має бути поточним перед виконанням дії.
        ///
        /// (The status that must be current before the operation is performed.)
        /// </param>
        /// <param name="targetStatus">
        /// Цільовий статус дії, який додається до помилки недопустимого переходу.
        ///
        /// (The operation's target status, included in an invalid transition error.)
        /// </param>
        /// <param name="now">
        /// Зафіксований час поточної операції, не раніше CreatedAt.
        ///
        /// (The captured time of the current operation, not earlier than CreatedAt.)
        /// </param>
        /// <returns>
        /// Успіх, якщо токен відповідає потоку й Status дорівнює expectedStatus; інакше
        /// відповідна очікувана помилка без зміни стану.
        ///
        /// (Success if the token matches the flow and Status equals expectedStatus;
        /// otherwise the corresponding expected error without changing the state.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Токен відсутній або now передує CreatedAt.
        ///
        /// (The token is null or now precedes CreatedAt.)
        /// </exception>
        private Result ValidateStatusTransition(
            RegistrationFlowToken registrationFlowToken,
            PendingRegistrationStatus expectedStatus,
            PendingRegistrationStatus targetStatus,
            DateTimeOffset now)
        {
            EnsureValidUpdateArguments(
                registrationFlowToken,
                now
            );

            var validationToken = ValidateFlowToken(registrationFlowToken);

            if (validationToken.IsFailure)
            {
                return Result.Failure(validationToken.Errors);
            }

            if (Status != expectedStatus)
            {
                return Result.Failure(
                    PendingRegistrationErrors.InvalidStatusTransition<UserPendingRegistration>(
                        Status,
                        targetStatus
                    )
                );
            }

            return Result.Success();
        }
        #endregion
    }
}
