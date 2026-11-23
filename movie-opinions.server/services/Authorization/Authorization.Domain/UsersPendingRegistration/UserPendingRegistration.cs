using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Guard;
using Authorization.Domain.Common.Models;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Common.ValueObjects.PasswordUser;
using Authorization.Domain.Results;
using Authorization.Domain.UsersPendingRegistration.DomainEvents;
using Authorization.Domain.UsersPendingRegistration.Enums;
using Authorization.Domain.UsersPendingRegistration.Errors;
using Authorization.Domain.UsersPendingRegistration.ValueObjects;

namespace Authorization.Domain.UsersPendingRegistration
{
    /// <summary>
    /// Тимчасовий агрегат незавершеної реєстрації користувача.
    /// Зберігає підготовлені облікові дані, ідентифікатор поточного
    /// реєстраційного потоку, строк його дії та стан обробки.
    ///
    /// (Temporary aggregate representing an incomplete user registration.
    /// Stores prepared credentials, the current registration-flow identifier,
    /// its expiration time, and its processing state.)
    /// </summary>
    public sealed class UserPendingRegistration : AggregateRoot<UserPendingRegistrationId, Guid>
    {
        private static readonly TimeSpan RegistrationLifetime = TimeSpan.FromHours(1);

        #region Properties
        /// <summary>
        /// Логін, для якого виконується реєстрація.
        ///
        /// (Login for which registration is being performed.)
        /// </summary>
        public Login Login { get; }

        /// <summary>
        /// Пароль у доменному представленні, який буде використано
        /// після успішного підтвердження реєстрації.
        ///
        /// (Password in its domain representation to be used
        /// after successful registration confirmation.)
        /// </summary>
        public Password Password { get; private set; }

        /// <summary>
        /// Непрозорий ідентифікатор поточного реєстраційного потоку.
        ///
        /// (Opaque identifier of the current registration flow.)
        /// </summary>
        public RegistrationFlowToken RegistrationFlowToken { get; private set; }

        /// <summary>
        /// Дата й час завершення строку дії поточного реєстраційного потоку.
        ///
        /// (Date and time when the current registration flow expires.)
        /// </summary>
        public DateTimeOffset ExpiresAt { get; private set; }

        /// <summary>
        /// Поточний стан обробки реєстрації, який зберігається разом з агрегатом.
        /// Строк дії потоку перевіряється окремо через IsExpired.
        ///
        /// (The current registration processing state, persisted with the aggregate.
        /// Flow expiration is checked separately through IsExpired.)
        /// </summary>
        public PendingRegistrationStatus Status { get; private set; }
        #endregion

        #region Creation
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
            Status = PendingRegistrationStatus.Active;
        }

        /// <summary>
        /// Створює нову незавершену реєстрацію, генерує її ID і flow token,
        /// встановлює строк дії, початковий стан Active та реєструє доменну подію.
        ///
        /// (Creates a new pending registration, generates its ID and flow token,
        /// sets its lifetime and initial Active state, and records a domain event.)
        /// </summary>
        /// <param name="login">
        /// Валідний логін майбутнього користувача.
        ///
        /// (The valid login of the prospective user.)
        /// </param>
        /// <param name="password">
        /// Валідний пароль у доменному представленні.
        ///
        /// (The valid password in its domain representation.)
        /// </param>
        /// <param name="now">
        /// Поточний час доменної операції.
        ///
        /// (The current domain operation timestamp.)
        /// </param>
        /// <returns>
        /// Створена незавершена реєстрація.
        ///
        /// (The created pending registration.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Виникає, якщо обов’язковий доменний об’єкт дорівнює null.
        ///
        /// (Thrown when a required domain object is null.)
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

            userPendingRegistration.AddDomainEvent(
                new UserRegistrationRequestedEvent(
                    userPendingRegistration.Id,
                    userPendingRegistration.Login,
                    userPendingRegistration.CreatedAt
                )
            );

            return userPendingRegistration;
        }
        #endregion

        #region Restoration
        private UserPendingRegistration(
            UserPendingRegistrationId userPendingRegistrationId,
            Login login,
            Password password,
            RegistrationFlowToken registrationFlowToken,
            DateTimeOffset createdAt,
            DateTimeOffset expiresAt,
            PendingRegistrationStatus status)
            : base(userPendingRegistrationId, createdAt)
        {
            Login = login;
            Password = password;
            RegistrationFlowToken = registrationFlowToken;
            ExpiresAt = expiresAt;
            Status = status;
        }

        /// <summary>
        /// Відновлює агрегат зі збереженого стану без створення доменних подій.
        ///
        /// (Restores the aggregate from persisted state without recording
        /// domain events.)
        /// </summary>
        /// <param name="userPendingRegistrationId">
        /// Ідентифікатор агрегату.
        ///
        /// (The aggregate identifier.)
        /// </param>
        /// <param name="login">
        /// Збережений логін.
        ///
        /// (The stored login.)
        /// </param>
        /// <param name="password">
        /// Збережений пароль у доменному представленні.
        ///
        /// (The stored password in its domain representation.)
        /// </param>
        /// <param name="registrationFlowToken">
        /// Збережений flow token.
        ///
        /// (The stored flow token.)
        /// </param>
        /// <param name="createdAt">
        /// Час створення агрегату.
        ///
        /// (The aggregate creation timestamp.)
        /// </param>
        /// <param name="expiresAt">
        /// Час завершення строку дії.
        ///
        /// (The expiration timestamp.)
        /// </param>
        /// <param name="status">
        /// Збережений стан обробки реєстрації.
        ///
        /// (The persisted registration processing state.)
        /// </param>
        /// <returns>
        /// Відновлений агрегат.
        ///
        /// (The restored aggregate.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Виникає, якщо обов’язковий доменний об’єкт дорівнює null
        /// або status не відповідає жодному оголошеному значенню PendingRegistrationStatus.
        ///
        /// (Thrown when a required domain object is null
        /// or status is not a defined PendingRegistrationStatus value.)
        /// </exception>
        /// <exception cref="DomainInvariantViolationException">
        /// Виникає, якщо строк дії завершується не пізніше часу створення.
        ///
        /// (Thrown when the expiration time precedes or equals the creation time.)
        /// </exception>
        public static UserPendingRegistration Restore(
            UserPendingRegistrationId userPendingRegistrationId,
            Login login,
            Password password,
            RegistrationFlowToken registrationFlowToken,
            DateTimeOffset createdAt,
            DateTimeOffset expiresAt,
            PendingRegistrationStatus status)
        {
            DomainGuard.AgainstNull<UserPendingRegistration>(
                OperationType.Restore,
                (userPendingRegistrationId, nameof(userPendingRegistrationId)),
                (login, nameof(login)),
                (password, nameof(password)),
                (registrationFlowToken, nameof(registrationFlowToken))
            );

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

            return new UserPendingRegistration(
                userPendingRegistrationId,
                login,
                password,
                registrationFlowToken,
                createdAt,
                expiresAt,
                status
            );
        }
        #endregion

        #region Behavior
        /// <summary>
        /// Поновлює реєстраційний потік: замінює пароль і flow token,
        /// повторно встановлює строк дії та реєструє доменну подію.
        ///
        /// (Renews the registration flow by replacing the password and flow token,
        /// resetting its lifetime, and recording a domain event.)
        /// </summary>
        /// <param name="password">
        /// Новий валідний пароль у доменному представленні.
        ///
        /// (The new valid password in its domain representation.)
        /// </param>
        /// <param name="now">
        /// Поточний час доменної операції.
        ///
        /// (The current time of the domain operation.)
        /// </param>
        /// <exception cref="DomainDataInconsistencyException">
        /// Виникає, якщо пароль дорівнює null або час операції передує створенню агрегату.
        ///
        /// (Thrown when the password is null or the operation time precedes the aggregate creation.)
        /// </exception>
        public void Refresh(
            Password password,
            DateTimeOffset now)
        {
            DomainGuard.AgainstNull<UserPendingRegistration>(
                OperationType.Update,
                (password, nameof(password))
            );

            DomainGuard.AgainstEarlierThan<UserPendingRegistration>(
                OperationType.Update,
                (now, nameof(now)),
                (CreatedAt, nameof(CreatedAt))
            );

            if (IsExpired(now))
            {
                throw DomainInvalidOperationException.PreconditionFailed<UserPendingRegistration>(
                    nameof(Refresh),
                    "The registration flow must not be expired.",
                    OperationType.Update
                );
            }

            Password = password;
            RegistrationFlowToken = RegistrationFlowToken.Create();
            ExpiresAt = now.Add(RegistrationLifetime);
            Status = PendingRegistrationStatus.Active;

            AddDomainEvent(
                new UserRegistrationRequestedEvent(
                    Id,
                    Login,
                    now
                )
            );
        }

        /// <summary>
        /// Починає обробку підтвердження чинного активного потоку.
        /// Переводить стан з Active у Processing.
        ///
        /// (Starts confirmation processing for an unexpired active flow.
        /// Transitions the status from Active to Processing.)
        /// </summary>
        /// <param name="registrationFlowToken">
        /// Токен потоку, для якого починається підтвердження.
        ///
        /// (The flow token for which confirmation processing is starting.)
        /// </param>
        /// <param name="now">
        /// Час доменної операції.
        ///
        /// (The domain operation timestamp.)
        /// </param>
        /// <returns>
        /// Успіх або помилка токена, строку дії чи поточного статусу.
        ///
        /// (Success or a failure related to the token, expiration, or current status.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Токен дорівнює null або час операції передує створенню агрегату.
        ///
        /// (The token is null or the operation time precedes the aggregate creation.)
        /// </exception>
        public Result StartProcessing(
            RegistrationFlowToken registrationFlowToken,
            DateTimeOffset now)
        {
            return ChangeStatus(
                registrationFlowToken,
                now,
                expectedStatus: PendingRegistrationStatus.Active,
                targetStatus: PendingRegistrationStatus.Processing,
                requireUnexpired: true
            );
        }

        /// <summary>
        /// Повертає потік з Processing у Active для повторної спроби підтвердження.
        ///
        /// (Returns the flow from Processing to Active for another confirmation attempt.)
        /// </summary>
        /// <remarks>
        /// Повернення дозволене також після прострочення. Метод змінює лише статус;
        /// строк дії не подовжується, тому прострочений потік залишиться непридатним
        /// для нового StartProcessing. Application викликає метод після забезпечення
        /// безпечного повторення інтеграцій.
        ///
        /// (Returning is also allowed after expiration. The method changes only the status;
        /// the lifetime is not extended, so an expired flow remains ineligible for another
        /// StartProcessing call. Application calls this method after making integration retries safe.)
        /// </remarks>
        /// <param name="registrationFlowToken">
        /// Токен потоку невдалої спроби, який має збігатися з поточним.
        ///
        /// (The failed attempt's flow token, which must match the current token.)
        /// </param>
        /// <param name="now">
        /// Час доменної операції.
        ///
        /// (The domain operation timestamp.)
        /// </param>
        /// <returns>
        /// Успіх або помилка токена чи поточного статусу.
        ///
        /// (Success or a failure related to the token or current status.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Токен дорівнює null або час операції передує створенню агрегату.
        ///
        /// (The token is null or the operation time precedes the aggregate creation.)
        /// </exception>
        public Result ReturnToActive(
            RegistrationFlowToken registrationFlowToken,
            DateTimeOffset now)
        {
            return ChangeStatus(
                registrationFlowToken,
                now,
                expectedStatus: PendingRegistrationStatus.Processing,
                targetStatus: PendingRegistrationStatus.Active,
                requireUnexpired: false
            );
        }

        /// <summary>
        /// Завершує підтвердження чинного потоку, який перебуває в обробці.
        /// Переводить стан з Processing у Completed.
        ///
        /// (Completes confirmation of an unexpired flow that is being processed.
        /// Transitions the status from Processing to Completed.)
        /// </summary>
        /// <remarks>
        /// Перевіряє актуальність токена, строк дії та стан Processing перед завершенням.
        /// Змінює лише статус, зберігаючи решту даних і колекції змін агрегату.
        ///
        /// (Checks the current flow token, expiration, and Processing status before completion.
        /// Changes only the status, preserving all other data and aggregate change collections.)
        /// </remarks>
        /// <param name="registrationFlowToken">
        /// Початковий токен потоку, підтвердження якого завершується.
        ///
        /// (The original token of the flow whose confirmation is being completed.)
        /// </param>
        /// <param name="now">
        /// Час доменної операції.
        ///
        /// (The domain operation timestamp.)
        /// </param>
        /// <returns>
        /// Успіх або помилка токена, строку дії чи поточного статусу.
        ///
        /// (Success or a failure related to the token, expiration, or current status.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Токен дорівнює null або час операції передує створенню агрегату.
        ///
        /// (The token is null or the operation time precedes the aggregate creation.)
        /// </exception>
        public Result Complete(
            RegistrationFlowToken registrationFlowToken,
            DateTimeOffset now)
        {
            return ChangeStatus(
                registrationFlowToken,
                now,
                expectedStatus: PendingRegistrationStatus.Processing,
                targetStatus: PendingRegistrationStatus.Completed,
                requireUnexpired: true
            );
        }

        /// <summary>
        /// Виконує перехід з очікуваного стану в цільовий після спільних перевірок.
        /// За очікуваної відмови стан агрегату не змінюється.
        ///
        /// (Transitions from the expected status to the target status after shared checks.
        /// An expected failure leaves the aggregate state unchanged.)
        /// </summary>
        /// <param name="registrationFlowToken">
        /// Токен, який має відповідати поточному потоку.
        ///
        /// (The token that must match the current flow.)
        /// </param>
        /// <param name="now">
        /// Час доменної операції.
        ///
        /// (The domain operation timestamp.)
        /// </param>
        /// <param name="expectedStatus">
        /// Стан, з якого дозволений цей перехід.
        ///
        /// (The status from which this transition is allowed.)
        /// </param>
        /// <param name="targetStatus">
        /// Стан, який установлюється після успішних перевірок.
        ///
        /// (The status assigned after successful validation.)
        /// </param>
        /// <param name="requireUnexpired">
        /// Чи повинен потік залишатися чинним для цього переходу.
        ///
        /// (Whether the flow must remain unexpired for this transition.)
        /// </param>
        /// <returns>
        /// Успіх або помилка токена, обов'язкової перевірки строку дії чи початкового стану.
        ///
        /// (Success or a failure related to the token, required expiration check, or source status.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Токен дорівнює null або час операції передує створенню агрегату.
        ///
        /// (The token is null or the operation time precedes the aggregate creation.)
        /// </exception>
        private Result ChangeStatus(
            RegistrationFlowToken registrationFlowToken,
            DateTimeOffset now,
            PendingRegistrationStatus expectedStatus,
            PendingRegistrationStatus targetStatus,
            bool requireUnexpired)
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

            if (!RegistrationFlowToken.Equals(registrationFlowToken))
            {
                return Result.Failure(
                    PendingRegistrationErrors.InvalidFlowToken<UserPendingRegistration>()
                );
            }

            if (requireUnexpired && IsExpired(now))
            {
                return Result.Failure(
                    PendingRegistrationErrors.ExpiredRegistration<UserPendingRegistration>()
                );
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

            Status = targetStatus;

            return Result.Success();
        }

        /// <summary>
        /// Визначає, чи завершився строк дії реєстраційного потоку
        /// на вказаний момент часу.
        ///
        /// (Determines whether the registration flow has expired
        /// at the specified point in time.)
        /// </summary>
        /// <param name="pointInTime">
        /// Час, відносно якого виконується перевірка.
        ///
        /// (The time against which the check is performed.)
        /// </param>
        /// <returns>
        /// true, якщо pointInTime дорівнює ExpiresAt або перевищує його; інакше false.
        ///
        /// (true if pointInTime is greater than or equal to ExpiresAt; otherwise, false.)
        /// </returns>
        public bool IsExpired(DateTimeOffset pointInTime)
            => pointInTime >= ExpiresAt;
        #endregion
    }
}
