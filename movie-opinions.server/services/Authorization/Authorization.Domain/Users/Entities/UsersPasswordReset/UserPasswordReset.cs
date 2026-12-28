using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Guard;
using Authorization.Domain.Common.Models;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Contracts;
using Authorization.Domain.Users.Entities.UsersPasswordReset.Enums;
using Authorization.Domain.Users.Entities.UsersPasswordReset.Errors;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.PasswordResetFlowTokens;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.PasswordResetFlowTokens.Errors;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.UserPasswordResetIds;
using Authorization.Domain.Users.ValueObjects;

namespace Authorization.Domain.Users.Entities.UsersPasswordReset
{
    /// <summary>
    /// Сутність потоку скидання пароля користувача. Зберігає власника, токен потоку,
    /// строк дії, статус і часові позначки переходів.
    ///
    /// (User password reset flow entity. Stores the owner, flow token, expiration
    /// timestamp, status, and transition timestamps.)
    /// </summary>
    /// <remarks>
    /// Підтвердження в цьому типі означає перехід запису у Confirmed. Перевірка коду
    /// або посилання та зміна самого пароля виконуються відповідними зовнішніми
    /// доменними й прикладними операціями.
    ///
    /// (Confirmation in this type means transitioning the record to Confirmed.
    /// Verification of a code or link and changing the password itself are performed
    /// by the corresponding surrounding domain and application operations.)
    /// </remarks>
    public sealed class UserPasswordReset : Entity<UserPasswordResetId>, IUserOwned
    {
        /// <summary>
        /// Тривалість дії нового потоку скидання пароля у хвилинах.
        ///
        /// (Lifetime of a newly created password reset flow, in minutes.)
        /// </summary>
        private const int EXPIRATION_TIME_IN_MINUTES = 30;

        #region Properties
        /// <summary>
        /// Ідентифікатор користувача, якому належить потік скидання пароля.
        ///
        /// (Identifier of the user who owns the password reset flow.)
        /// </summary>
        public UserId UserId { get; }

        /// <summary>
        /// Непрозорий токен, що ідентифікує поточний потік скидання пароля.
        ///
        /// (Opaque token identifying the current password reset flow.)
        /// </summary>
        public PasswordResetFlowToken PasswordResetFlowToken { get; }

        /// <summary>
        /// Момент закінчення строку дії потоку. Починаючи із цього моменту підтвердження
        /// та скасування відхиляються як прострочені.
        ///
        /// (Flow expiration timestamp. Confirmation and cancellation are rejected as
        /// expired at or after this timestamp.)
        /// </summary>
        public DateTimeOffset ExpiresAt { get; }

        /// <summary>
        /// Переданий час операції підтвердження або null, якщо запис не підтверджено.
        ///
        /// (Supplied confirmation operation timestamp, or null if the record has not been
        /// confirmed.)
        /// </summary>
        public DateTimeOffset? ConfirmationTime { get; private set; }

        /// <summary>
        /// Переданий час операції позначення запису простроченим або null, якщо такого
        /// переходу не було.
        ///
        /// (Supplied timestamp of the operation that marked the record expired, or null
        /// if that transition has not occurred.)
        /// </summary>
        public DateTimeOffset? ExpiredAt { get; private set; }

        /// <summary>
        /// Переданий час операції скасування або null, якщо запис не скасовано.
        ///
        /// (Supplied cancellation operation timestamp, or null if the record has not been
        /// cancelled.)
        /// </summary>
        public DateTimeOffset? CancelledTime { get; private set; }

        /// <summary>
        /// Поточний статус запису скидання пароля.
        ///
        /// (Current password reset record status.)
        /// </summary>
        /// <remarks>
        /// Статус Active сам по собі не гарантує чинність строку; для цього
        /// використовується IsActive з моментом перевірки.
        ///
        /// (The Active status alone does not guarantee that the flow has not expired;
        /// IsActive evaluates it at the supplied timestamp.)
        /// </remarks>
        public ResetStatus Status { get; private set; }
        #endregion

        #region Creation
        /// <summary>
        /// Ініціалізує новий запис скидання пароля в стані Active, задає строк дії та
        /// очищує часові позначки завершення.
        ///
        /// (Initializes a new password reset record in the Active state, sets its
        /// lifetime, and clears termination timestamps.)
        /// </summary>
        /// <param name="userPasswordResetId">
        /// Ідентифікатор запису скидання пароля.
        ///
        /// (Password reset record identifier.)
        /// </param>
        /// <param name="userId">
        /// Ідентифікатор користувача, якому належить запис.
        ///
        /// (Identifier of the user who owns the record.)
        /// </param>
        /// <param name="passwordResetFlowToken">
        /// Токен поточного потоку скидання пароля.
        ///
        /// (Token of the current password reset flow.)
        /// </param>
        /// <param name="now">
        /// Зафіксований час виконуваної операції.
        ///
        /// (Captured timestamp of the operation being performed.)
        /// </param>
        /// <exception cref="DomainDataInconsistencyException">
        /// Строк дії запиту не вміщується в допустимий діапазон DateTimeOffset після now.
        ///
        /// (The request lifetime does not fit in the supported DateTimeOffset range after
        /// now.)
        /// </exception>
        private UserPasswordReset(
            UserPasswordResetId userPasswordResetId,
            UserId userId,
            PasswordResetFlowToken passwordResetFlowToken,
            DateTimeOffset now)
            : base(userPasswordResetId, now)
        {
            if (DateTimeOffset.MaxValue - now < TimeSpan.FromMinutes(EXPIRATION_TIME_IN_MINUTES))
            {
                throw DomainDataInconsistencyException.ValueOutOfRange<UserPasswordReset>(
                    nameof(now),
                    now,
                    OperationType.Create
                );
            }

            UserId = userId;
            PasswordResetFlowToken = passwordResetFlowToken;
            ExpiresAt = now.Add(TimeSpan.FromMinutes(EXPIRATION_TIME_IN_MINUTES));
            ConfirmationTime = null;
            ExpiredAt = null;
            CancelledTime = null;
            Status = ResetStatus.Active;
        }

        /// <summary>
        /// Створює новий потік скидання пароля з новим ідентифікатором, випадковим
        /// токеном і початковим станом Active.
        ///
        /// (Creates a new password reset flow with a new identifier, a random token, and
        /// the initial Active state.)
        /// </summary>
        /// <param name="userId">
        /// Ідентифікатор користувача, якому належить запис.
        ///
        /// (Identifier of the user who owns the record.)
        /// </param>
        /// <param name="now">
        /// Зафіксований час виконуваної операції.
        ///
        /// (Captured timestamp of the operation being performed.)
        /// </param>
        /// <returns>
        /// Створена сутність скидання пароля.
        ///
        /// (Created password reset entity.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Ідентифікатор користувача відсутній або строк дії запиту не вміщується в
        /// допустимий діапазон DateTimeOffset після now.
        ///
        /// (The user identifier is missing, or the request lifetime does not fit in the
        /// supported DateTimeOffset range after now.)
        /// </exception>
        internal static UserPasswordReset Create(UserId userId, DateTimeOffset now)
        {
            DomainGuard.AgainstNull<UserPasswordReset>(
                OperationType.Create,
                (userId, nameof(userId))
            );

            var resetPassword = new UserPasswordReset(
                UserPasswordResetId.Create(),
                userId,
                PasswordResetFlowToken.Create(),
                now
            );

            return resetPassword;
        }
        #endregion

        #region Restoration
        /// <summary>
        /// Заповнює сутність попередньо перевіреним станом зі сховища без створення подій
        /// або змін агрегату.
        ///
        /// (Populates the entity from previously validated stored state without recording
        /// events or aggregate changes.)
        /// </summary>
        /// <param name="userPasswordResetId">
        /// Ідентифікатор запису скидання пароля.
        ///
        /// (Password reset record identifier.)
        /// </param>
        /// <param name="userId">
        /// Ідентифікатор користувача, якому належить запис.
        ///
        /// (Identifier of the user who owns the record.)
        /// </param>
        /// <param name="passwordResetFlowToken">
        /// Токен поточного потоку скидання пароля.
        ///
        /// (Token of the current password reset flow.)
        /// </param>
        /// <param name="expiresAt">
        /// Збережений момент закінчення строку дії.
        ///
        /// (Stored expiration timestamp.)
        /// </param>
        /// <param name="confirmationTime">
        /// Збережений час підтвердження або null.
        ///
        /// (Stored confirmation timestamp, or null.)
        /// </param>
        /// <param name="expiredAt">
        /// Збережений час позначення запису простроченим або null.
        ///
        /// (Stored timestamp when the record was marked expired, or null.)
        /// </param>
        /// <param name="cancelledTime">
        /// Збережений час скасування або null.
        ///
        /// (Stored cancellation timestamp, or null.)
        /// </param>
        /// <param name="status">
        /// Збережений статус запису скидання пароля.
        ///
        /// (Stored password reset record status.)
        /// </param>
        /// <param name="createdAt">
        /// Збережений час створення запису.
        ///
        /// (Stored record creation timestamp.)
        /// </param>
        private UserPasswordReset(
            UserPasswordResetId userPasswordResetId,
            UserId userId,
            PasswordResetFlowToken passwordResetFlowToken,
            DateTimeOffset expiresAt,
            DateTimeOffset? confirmationTime,
            DateTimeOffset? expiredAt,
            DateTimeOffset? cancelledTime,
            ResetStatus status,
            DateTimeOffset createdAt)
            : base(userPasswordResetId, createdAt)
        {
            UserId = userId;
            PasswordResetFlowToken = passwordResetFlowToken;
            ExpiresAt = expiresAt;
            ConfirmationTime = confirmationTime;
            ExpiredAt = expiredAt;
            CancelledTime = cancelledTime;
            Status = status;
        }

        /// <summary>
        /// Перевіряє обов’язкові значення, строк дії та узгодженість статусу з часовими
        /// позначками, після чого відновлює сутність зі сховища.
        ///
        /// (Validates required values, lifetime, and consistency between the status and
        /// timestamps, then restores the entity from stored data.)
        /// </summary>
        /// <remarks>
        /// Не порівнює ExpiresAt із поточним часом і не змінює збережений статус.
        /// Відновлення всередині User додатково підпорядковується правилам складу
        /// агрегату.
        ///
        /// (Does not compare ExpiresAt against the current time or change the stored
        /// status. Restoration within User additionally follows the aggregate composition
        /// rules.)
        /// </remarks>
        /// <param name="userPasswordResetId">
        /// Ідентифікатор запису скидання пароля.
        ///
        /// (Password reset record identifier.)
        /// </param>
        /// <param name="userId">
        /// Ідентифікатор користувача, якому належить запис.
        ///
        /// (Identifier of the user who owns the record.)
        /// </param>
        /// <param name="passwordResetFlowToken">
        /// Токен поточного потоку скидання пароля.
        ///
        /// (Token of the current password reset flow.)
        /// </param>
        /// <param name="expiresAt">
        /// Збережений момент закінчення строку дії.
        ///
        /// (Stored expiration timestamp.)
        /// </param>
        /// <param name="confirmationTime">
        /// Збережений час підтвердження або null.
        ///
        /// (Stored confirmation timestamp, or null.)
        /// </param>
        /// <param name="expiredAt">
        /// Збережений час позначення запису простроченим або null.
        ///
        /// (Stored timestamp when the record was marked expired, or null.)
        /// </param>
        /// <param name="cancelledTime">
        /// Збережений час скасування або null.
        ///
        /// (Stored cancellation timestamp, or null.)
        /// </param>
        /// <param name="status">
        /// Збережений статус запису скидання пароля.
        ///
        /// (Stored password reset record status.)
        /// </param>
        /// <param name="createdAt">
        /// Збережений час створення запису.
        ///
        /// (Stored record creation timestamp.)
        /// </param>
        /// <returns>
        /// Відновлена сутність без нових подій і змін агрегату.
        ///
        /// (Restored entity without new events or aggregate changes.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Обов’язковий ідентифікатор або токен відсутній чи переданий статус не
        /// визначений у ResetStatus.
        ///
        /// (A required identifier or token is missing, or the supplied status is not
        /// defined in ResetStatus.)
        /// </exception>
        /// <exception cref="DomainInvariantViolationException">
        /// Строк дії некоректний або статус і часові позначки завершення неузгоджені.
        ///
        /// (The lifetime is invalid, or the status and termination timestamps are
        /// inconsistent.)
        /// </exception>
        public static UserPasswordReset Restore(
            UserPasswordResetId userPasswordResetId,
            UserId userId,
            PasswordResetFlowToken passwordResetFlowToken,
            DateTimeOffset expiresAt,
            DateTimeOffset? confirmationTime,
            DateTimeOffset? expiredAt,
            DateTimeOffset? cancelledTime,
            ResetStatus status,
            DateTimeOffset createdAt)
        {
            DomainGuard.AgainstNull<UserPasswordReset>(
                OperationType.Restore,
                (userPasswordResetId, nameof(userPasswordResetId)),
                (userId, nameof(userId)),
                (passwordResetFlowToken, nameof(passwordResetFlowToken))
            );

            ValidateState(
                userPasswordResetId,
                status,
                expiresAt,
                confirmationTime,
                expiredAt,
                cancelledTime,
                createdAt
            );

            return new UserPasswordReset(
                userPasswordResetId,
                userId,
                passwordResetFlowToken,
                expiresAt,
                confirmationTime,
                expiredAt,
                cancelledTime,
                status,
                createdAt
            );
        }
        #endregion

        #region Queries
        /// <summary>
        /// Повертає збережений момент закінчення строку дії потоку.
        ///
        /// (Returns the stored flow expiration timestamp.)
        /// </summary>
        /// <returns>
        /// Значення ExpiresAt.
        ///
        /// (The ExpiresAt value.)
        /// </returns>
        public DateTimeOffset GetExpirationDate()
        {
            return ExpiresAt;
        }

        /// <summary>
        /// Перевіряє, чи запис має статус Active і переданий момент належить його строку
        /// дії.
        ///
        /// (Checks whether the record has the Active status and the supplied timestamp
        /// falls within its lifetime.)
        /// </summary>
        /// <remarks>
        /// Перевірка не змінює статус і не встановлює ExpiredAt.
        ///
        /// (This query does not change the status or set ExpiredAt.)
        /// </remarks>
        /// <param name="now">
        /// Момент, на який перевіряється активність.
        ///
        /// (Timestamp at which activity is evaluated.)
        /// </param>
        /// <returns>
        /// true, якщо CreatedAt ≤ now &lt; ExpiresAt і статус Active; інакше false.
        ///
        /// (true when CreatedAt ≤ now &lt; ExpiresAt and the status is Active; otherwise
        /// false.)
        /// </returns>
        public bool IsActive(DateTimeOffset now)
        {
            return now >= CreatedAt
                && now < GetExpirationDate()
                && Status == ResetStatus.Active;
        }
        #endregion

        #region Behavior (Confirmation)
        /// <summary>
        /// Перевіряє допустимість підтвердження запису без зміни його стану.
        ///
        /// (Validates whether record confirmation is permitted without changing its
        /// state.)
        /// </summary>
        /// <remarks>
        /// Спочатку перевіряє стан Active та нижню часову межу. Після досягнення
        /// ExpiresAt повертає помилку прострочення до перевірки токена; статус при цьому
        /// не змінює.
        ///
        /// (First checks the Active state and lower time boundary. At or after ExpiresAt,
        /// returns an expiration error before token validation without changing the
        /// status.)
        /// </remarks>
        /// <param name="passwordResetFlowToken">
        /// Токен поточного потоку скидання пароля.
        ///
        /// (Token of the current password reset flow.)
        /// </param>
        /// <param name="now">
        /// Зафіксований час виконуваної операції.
        ///
        /// (Captured timestamp of the operation being performed.)
        /// </param>
        /// <returns>
        /// Успіх, якщо строк чинний і токен збігається; інакше помилка прострочення або
        /// невідповідності токена.
        ///
        /// (Success when the flow has not expired and the token matches; otherwise an
        /// expiration or token mismatch error.)
        /// </returns>
        /// <exception cref="DomainInvariantViolationException">
        /// Статус запису не є Active.
        ///
        /// (The record status is not Active.)
        /// </exception>
        /// <exception cref="DomainDataInconsistencyException">
        /// Час операції передує створенню запису, поточний статус не визначений у
        /// ResetStatus або для виконуваної перевірки токена передано null.
        ///
        /// (The operation timestamp precedes record creation, the current status is not
        /// defined in ResetStatus, or a null token is supplied when token validation is
        /// reached.)
        /// </exception>
        internal Result ValidateConfirmation(PasswordResetFlowToken passwordResetFlowToken, DateTimeOffset now)
        {
            EnsureActiveState(now);

            if (now >= GetExpirationDate())
            {
                return Result.Failure(PasswordResetErrors.ExpiredReset<UserPasswordReset>());
            }

            return ValidateResetFlowToken(passwordResetFlowToken);
        }

        /// <summary>
        /// Повторно перевіряє допустимість підтвердження, переводить запис у Confirmed та
        /// встановлює ConfirmationTime переданим часом операції.
        ///
        /// (Revalidates confirmation, transitions the record to Confirmed, and sets
        /// ConfirmationTime to the supplied operation timestamp.)
        /// </summary>
        /// <remarks>
        /// Викликається після успішної попередньої перевірки з тим самим токеном і часом.
        /// Сам метод не перевіряє код із пошти чи іншого каналу.
        ///
        /// (Called after successful prevalidation using the same token and timestamp.
        /// This method does not itself verify a code from email or another channel.)
        /// </remarks>
        /// <param name="passwordResetFlowToken">
        /// Токен поточного потоку скидання пароля.
        ///
        /// (Token of the current password reset flow.)
        /// </param>
        /// <param name="now">
        /// Зафіксований час виконуваної операції.
        ///
        /// (Captured timestamp of the operation being performed.)
        /// </param>
        /// <exception cref="DomainInvariantViolationException">
        /// Статус запису не є Active.
        ///
        /// (The record status is not Active.)
        /// </exception>
        /// <exception cref="DomainDataInconsistencyException">
        /// Аргументи або поточний статус не проходять захисні перевірки валідації.
        ///
        /// (The arguments or current status fail validation guards.)
        /// </exception>
        /// <exception cref="DomainInvalidOperationException">
        /// Повторна перевірка повернула помилку прострочення або невідповідності токена.
        ///
        /// (Revalidation returned an expiration or token mismatch error.)
        /// </exception>
        internal void MarkAsConfirmed(PasswordResetFlowToken passwordResetFlowToken, DateTimeOffset now)
        {
            var validationResult = ValidateConfirmation(passwordResetFlowToken, now);

            if (validationResult.IsFailure)
            {
                throw DomainInvalidOperationException.PreconditionFailed<UserPasswordReset>(
                    nameof(MarkAsConfirmed),
                    "A successfully validated password-reset confirmation.",
                    OperationType.Update,
                    context: new Dictionary<string, object>
                    {
                        ["PasswordResetId"] = Id.Value,
                        ["UserId"] = UserId.Value,
                        ["Status"] = Status,
                        ["ExpiresAt"] = ExpiresAt,
                        ["CurrentTime"] = now,
                        ["ValidationErrorCodes"] = validationResult.Errors
                            .Select(x => x.Code)
                            .ToArray()
                    }
                );
            }

            Status = ResetStatus.Confirmed;
            ConfirmationTime = now;
        }
        #endregion

        #region Behavior (Cancellation)
        /// <summary>
        /// Перевіряє допустимість скасування запису без зміни його стану.
        ///
        /// (Validates whether record cancellation is permitted without changing its
        /// state.)
        /// </summary>
        /// <remarks>
        /// Спочатку перевіряє стан Active та нижню часову межу. Після досягнення
        /// ExpiresAt повертає помилку прострочення до перевірки токена; статус при цьому
        /// не змінює.
        ///
        /// (First checks the Active state and lower time boundary. At or after ExpiresAt,
        /// returns an expiration error before token validation without changing the
        /// status.)
        /// </remarks>
        /// <param name="passwordResetFlowToken">
        /// Токен поточного потоку скидання пароля.
        ///
        /// (Token of the current password reset flow.)
        /// </param>
        /// <param name="now">
        /// Зафіксований час виконуваної операції.
        ///
        /// (Captured timestamp of the operation being performed.)
        /// </param>
        /// <returns>
        /// Успіх, якщо строк чинний і токен збігається; інакше помилка прострочення або
        /// невідповідності токена.
        ///
        /// (Success when the flow has not expired and the token matches; otherwise an
        /// expiration or token mismatch error.)
        /// </returns>
        /// <exception cref="DomainInvariantViolationException">
        /// Статус запису не є Active.
        ///
        /// (The record status is not Active.)
        /// </exception>
        /// <exception cref="DomainDataInconsistencyException">
        /// Час операції передує створенню запису, поточний статус не визначений у
        /// ResetStatus або для виконуваної перевірки токена передано null.
        ///
        /// (The operation timestamp precedes record creation, the current status is not
        /// defined in ResetStatus, or a null token is supplied when token validation is
        /// reached.)
        /// </exception>
        internal Result ValidateCancellation(PasswordResetFlowToken passwordResetFlowToken, DateTimeOffset now)
        {
            EnsureActiveState(now);

            if (now >= GetExpirationDate())
            {
                return Result.Failure(PasswordResetErrors.ExpiredReset<UserPasswordReset>());
            }

            return ValidateResetFlowToken(passwordResetFlowToken);
        }

        /// <summary>
        /// Повторно перевіряє допустимість скасування, переводить запис у Cancelled та
        /// встановлює CancelledTime переданим часом операції.
        ///
        /// (Revalidates cancellation, transitions the record to Cancelled, and sets
        /// CancelledTime to the supplied operation timestamp.)
        /// </summary>
        /// <remarks>
        /// Викликається після успішної попередньої перевірки з тим самим токеном і часом.
        /// Сам метод не перевіряє код із пошти чи іншого каналу.
        ///
        /// (Called after successful prevalidation using the same token and timestamp.
        /// This method does not itself verify a code from email or another channel.)
        /// </remarks>
        /// <param name="passwordResetFlowToken">
        /// Токен поточного потоку скидання пароля.
        ///
        /// (Token of the current password reset flow.)
        /// </param>
        /// <param name="now">
        /// Зафіксований час виконуваної операції.
        ///
        /// (Captured timestamp of the operation being performed.)
        /// </param>
        /// <exception cref="DomainInvariantViolationException">
        /// Статус запису не є Active.
        ///
        /// (The record status is not Active.)
        /// </exception>
        /// <exception cref="DomainDataInconsistencyException">
        /// Аргументи або поточний статус не проходять захисні перевірки валідації.
        ///
        /// (The arguments or current status fail validation guards.)
        /// </exception>
        /// <exception cref="DomainInvalidOperationException">
        /// Повторна перевірка повернула помилку прострочення або невідповідності токена.
        ///
        /// (Revalidation returned an expiration or token mismatch error.)
        /// </exception>
        internal void MarkAsCancelled(PasswordResetFlowToken passwordResetFlowToken, DateTimeOffset now)
        {
            var validationResult = ValidateCancellation(passwordResetFlowToken, now);

            if (validationResult.IsFailure)
            {
                throw DomainInvalidOperationException.PreconditionFailed<UserPasswordReset>(
                    nameof(MarkAsCancelled),
                    "A successfully validated password-reset cancellation.",
                    OperationType.Update,
                    context: new Dictionary<string, object>
                    {
                        ["PasswordResetId"] = Id.Value,
                        ["UserId"] = UserId.Value,
                        ["Status"] = Status,
                        ["ExpiresAt"] = ExpiresAt,
                        ["CurrentTime"] = now,
                        ["ValidationErrorCodes"] = validationResult.Errors
                            .Select(x => x.Code)
                            .ToArray()
                    }
                );
            }

            Status = ResetStatus.Cancelled;
            CancelledTime = now;
        }
        #endregion

        #region Behavior (Expire)
        /// <summary>
        /// Перевіряє, чи запис у стані Active може бути позначений простроченим у
        /// переданий момент.
        ///
        /// (Checks whether an Active record can be marked expired at the supplied
        /// timestamp.)
        /// </summary>
        /// <param name="now">
        /// Зафіксований час виконуваної операції.
        ///
        /// (Captured timestamp of the operation being performed.)
        /// </param>
        /// <exception cref="DomainInvariantViolationException">
        /// Статус запису не є Active.
        ///
        /// (The record status is not Active.)
        /// </exception>
        /// <exception cref="DomainDataInconsistencyException">
        /// Час операції передує створенню запису або поточне значення статусу не
        /// визначене в ResetStatus.
        ///
        /// (The operation timestamp precedes record creation, or the current status value
        /// is not defined in ResetStatus.)
        /// </exception>
        /// <exception cref="DomainInvalidOperationException">
        /// Строк дії ще не закінчився.
        ///
        /// (The flow has not expired yet.)
        /// </exception>
        internal void ValidateCanExpire(DateTimeOffset now)
        {
            EnsureActiveState(now);

            if (now < GetExpirationDate())
            {
                throw DomainInvalidOperationException.PreconditionFailed<UserPasswordReset>(
                    nameof(ValidateCanExpire),
                    "The password reset expiration time must be reached.",
                    OperationType.Update,
                    context: new Dictionary<string, object>
                    {
                        ["PasswordResetId"] = Id.Value,
                        ["UserId"] = UserId.Value,
                        ["ExpiresAt"] = ExpiresAt,
                        ["CurrentTime"] = now
                    }
                );
            }
        }

        /// <summary>
        /// Перевіряє допустимість завершення за строком, переводить запис у Expired та
        /// встановлює ExpiredAt переданим часом операції.
        ///
        /// (Validates expiration, transitions the record to Expired, and sets ExpiredAt
        /// to the supplied operation timestamp.)
        /// </summary>
        /// <remarks>
        /// ExpiredAt є часом явного переходу у Expired і може бути пізнішим за ExpiresAt.
        ///
        /// (ExpiredAt records the explicit transition to Expired and can be later than
        /// ExpiresAt.)
        /// </remarks>
        /// <param name="now">
        /// Зафіксований час виконуваної операції.
        ///
        /// (Captured timestamp of the operation being performed.)
        /// </param>
        /// <exception cref="DomainInvariantViolationException">
        /// Статус запису не є Active.
        ///
        /// (The record status is not Active.)
        /// </exception>
        /// <exception cref="DomainDataInconsistencyException">
        /// Час операції передує створенню запису або поточне значення статусу не
        /// визначене в ResetStatus.
        ///
        /// (The operation timestamp precedes record creation, or the current status value
        /// is not defined in ResetStatus.)
        /// </exception>
        /// <exception cref="DomainInvalidOperationException">
        /// Строк дії ще не закінчився.
        ///
        /// (The flow has not expired yet.)
        /// </exception>
        internal void MarkAsExpired(DateTimeOffset now)
        {
            ValidateCanExpire(now);

            Status = ResetStatus.Expired;
            ExpiredAt = now;
        }
        #endregion

        #region Helpers
        /// <summary>
        /// Перевіряє нижню часову межу операції, визначеність поточного статусу та вимогу
        /// стану Active.
        ///
        /// (Validates the operation’s lower time boundary, whether the current status is
        /// defined, and the Active state requirement.)
        /// </summary>
        /// <remarks>
        /// Не перевіряє, чи досягнуто ExpiresAt. Верхню часову межу перевіряє конкретна
        /// операція.
        ///
        /// (Does not check whether ExpiresAt has been reached. The specific operation
        /// validates the upper time boundary.)
        /// </remarks>
        /// <param name="now">
        /// Зафіксований час виконуваної операції.
        ///
        /// (Captured timestamp of the operation being performed.)
        /// </param>
        /// <exception cref="DomainDataInconsistencyException">
        /// Час операції передує створенню запису або поточне значення статусу не
        /// визначене в ResetStatus.
        ///
        /// (The operation timestamp precedes record creation, or the current status value
        /// is not defined in ResetStatus.)
        /// </exception>
        /// <exception cref="DomainInvariantViolationException">
        /// Статус запису не є Active.
        ///
        /// (The record status is not Active.)
        /// </exception>
        private void EnsureActiveState(DateTimeOffset now)
        {
            DomainGuard.AgainstEarlierThan<UserPasswordReset>(
                OperationType.Update,
                (now, nameof(now)),
                (CreatedAt, nameof(CreatedAt))
            );

            DomainGuard.AgainstUndefinedEnum<UserPasswordReset>(
                OperationType.Update,
                (Status, nameof(Status))
            );

            if (Status != ResetStatus.Active)
            {
                throw DomainInvariantViolationException.BrokenState<UserPasswordReset>(
                    "Only a pending password reset can transition to another state.",
                    new Dictionary<string, object?>
                    {
                        ["PasswordResetId"] = Id.Value,
                        ["UserId"] = UserId.Value,
                        ["Status"] = Status,
                        ["ExpiresAt"] = ExpiresAt,
                        ["CurrentTime"] = now
                    },
                    OperationType.Update
                );
            }
        }

        /// <summary>
        /// Перевіряє наявність переданого токена та його рівність токену поточного
        /// потоку.
        ///
        /// (Checks that the supplied token is present and equals the current flow token.)
        /// </summary>
        /// <param name="passwordResetFlowToken">
        /// Токен поточного потоку скидання пароля.
        ///
        /// (Token of the current password reset flow.)
        /// </param>
        /// <returns>
        /// Успіх при збігу токенів; інакше помилка невідповідності.
        ///
        /// (Success when the tokens match; otherwise a token mismatch error.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Для перевірки токена передано null.
        ///
        /// (A null token is supplied for token validation.)
        /// </exception>
        private Result ValidateResetFlowToken(PasswordResetFlowToken passwordResetFlowToken)
        {
            DomainGuard.AgainstNull<UserPasswordReset>(
                OperationType.Update,
                (passwordResetFlowToken, nameof(passwordResetFlowToken))
            );

            if (passwordResetFlowToken != PasswordResetFlowToken)
            {
                return Result.Failure(PasswordResetFlowTokenErrors.ResetTokenMismatch<UserPasswordReset>());
            }

            return Result.Success();
        }
        #endregion

        #region Validation
        /// <summary>
        /// Перевіряє узгодженість відновлюваного статусу, строку дії та часових позначок
        /// завершення.
        ///
        /// (Validates consistency between the restored status, lifetime, and termination
        /// timestamps.)
        /// </summary>
        /// <remarks>
        /// ExpiresAt має бути пізнішим за CreatedAt. Active не має часових позначок
        /// завершення; Confirmed і Cancelled мають лише відповідну позначку в межах
        /// [CreatedAt, ExpiresAt); Expired має лише ExpiredAt, не раніший за ExpiresAt.
        ///
        /// (ExpiresAt must be later than CreatedAt. Active has no termination timestamps;
        /// Confirmed and Cancelled have only their corresponding timestamp within
        /// [CreatedAt, ExpiresAt); Expired has only ExpiredAt, at or after ExpiresAt.)
        /// </remarks>
        /// <param name="userPasswordResetId">
        /// Ідентифікатор запису скидання пароля.
        ///
        /// (Password reset record identifier.)
        /// </param>
        /// <param name="status">
        /// Збережений статус запису скидання пароля.
        ///
        /// (Stored password reset record status.)
        /// </param>
        /// <param name="expiresAt">
        /// Збережений момент закінчення строку дії.
        ///
        /// (Stored expiration timestamp.)
        /// </param>
        /// <param name="confirmationTime">
        /// Збережений час підтвердження або null.
        ///
        /// (Stored confirmation timestamp, or null.)
        /// </param>
        /// <param name="expiredAt">
        /// Збережений час позначення запису простроченим або null.
        ///
        /// (Stored timestamp when the record was marked expired, or null.)
        /// </param>
        /// <param name="cancelledTime">
        /// Збережений час скасування або null.
        ///
        /// (Stored cancellation timestamp, or null.)
        /// </param>
        /// <param name="createdAt">
        /// Збережений час створення запису.
        ///
        /// (Stored record creation timestamp.)
        /// </param>
        /// <exception cref="DomainDataInconsistencyException">
        /// Значення статусу не визначене в ResetStatus.
        ///
        /// (The status value is not defined in ResetStatus.)
        /// </exception>
        /// <exception cref="DomainInvariantViolationException">
        /// Строк дії або поєднання статусу й часових позначок порушує інваріанти
        /// сутності.
        ///
        /// (The lifetime or combination of status and timestamps violates entity
        /// invariants.)
        /// </exception>
        private static void ValidateState(
            UserPasswordResetId userPasswordResetId,
            ResetStatus status,
            DateTimeOffset expiresAt,
            DateTimeOffset? confirmationTime,
            DateTimeOffset? expiredAt,
            DateTimeOffset? cancelledTime,
            DateTimeOffset createdAt)
        {
            if (!Enum.IsDefined(status))
            {
                throw DomainDataInconsistencyException.UnsupportedDiscriminator<UserPasswordReset>(
                    nameof(status),
                    status
                );
            }

            if (expiresAt <= createdAt)
            {
                throw DomainInvariantViolationException.BrokenState<UserPasswordReset>(
                    $"The expiration time '{nameof(expiresAt)}' cannot be less than (or equal to) " +
                    $"the creation time '{nameof(createdAt)}'!",
                    new Dictionary<string, object?>
                    {
                        ["ExpiresAt"] = expiresAt,
                        ["CreatedAt"] = createdAt
                    }
                );
            }

            bool isValidState = (status, confirmationTime, expiredAt, cancelledTime) switch
            {
                (ResetStatus.Active, null, null, null) => true,

                (ResetStatus.Confirmed, not null, null, null) =>
                    confirmationTime.Value >= createdAt &&
                    confirmationTime.Value < expiresAt,

                (ResetStatus.Expired, null, not null, null) =>
                    expiredAt.Value >= expiresAt,

                (ResetStatus.Cancelled, null, null, not null) =>
                    cancelledTime.Value >= createdAt &&
                    cancelledTime.Value < expiresAt,

                _ => false
            };

            if (!isValidState)
            {
                throw DomainInvariantViolationException.BrokenState<UserPasswordReset>(
                    $"Dates conflict. ConfirmationTime: {confirmationTime?.ToString() ?? "null"}, " +
                    $"ExpiredAt: {expiredAt?.ToString() ?? "null"}",
                    new Dictionary<string, object?>
                    {
                        ["UserPasswordResetId"] = userPasswordResetId,
                        ["Status"] = status,
                        ["CreatedAt"] = createdAt,
                        ["ExpiresAt"] = expiresAt,
                        ["ConfirmationTime"] = confirmationTime,
                        ["ExpiredAt"] = expiredAt,
                        ["CancelledTime"] = cancelledTime
                    }
                );
            }
        }
        #endregion
    }
}
