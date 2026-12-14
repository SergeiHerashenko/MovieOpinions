using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Guard;
using Authorization.Domain.Common.Models;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Contracts;
using Authorization.Domain.Users.Entities.UsersRefreshToken.Enums;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.DevicesInfo;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.IpAddresses;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.RefreshTokens;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.RefreshTokens.Errors;
using Authorization.Domain.Users.ValueObjects;

namespace Authorization.Domain.Users.Entities.UsersRefreshToken
{
    /// <summary>
    /// Представляє refresh-токен користувача та керує його життєвим циклом.
    /// Зберігає контекст створення токена і підтримує переходи між станами
    /// Active, Consumed, Revoked та Expired.
    ///
    /// (Represents a user's refresh token and manages its lifecycle.
    /// Stores the token creation context and supports transitions between
    /// Active, Consumed, Revoked, and Expired states.)
    /// </summary>
    public sealed class UserRefreshToken : Entity<UserRefreshTokenId>, IUserOwned
    {
        /// <summary>
        /// Строк дії нового refresh-токена: сім діб від часу створення.
        ///
        /// (The lifetime of a new refresh token: seven days from creation.)
        /// </summary>
        private static readonly TimeSpan ExpirationTime = TimeSpan.FromDays(7);

        #region Properties
        /// <summary>
        /// Ідентифікатор користувача, якому належить токен.
        ///
        /// (Identifier of the user who owns the token.)
        /// </summary>
        public UserId UserId { get; }

        /// <summary>
        /// Згенерований refresh-токен.
        /// Його сире значення є секретним і не повинно потрапляти в логи.
        ///
        /// (Generated refresh token.
        /// Its raw value is sensitive and must not be logged.)
        /// </summary>
        public RefreshToken RefreshToken { get; }

        /// <summary>
        /// Зліпок інформації про пристрій, для якого створено токен.
        ///
        /// (Snapshot of the device information for which the token was created.)
        /// </summary>
        public DeviceInfo DeviceInfo { get; }

        /// <summary>
        /// IP-адреса, з якої було створено токен.
        ///
        /// (IP address from which the token was created.)
        /// </summary>
        public IpAddress IpAddress { get; }

        /// <summary>
        /// Визначене місто або null, якщо географічне розташування невідоме.
        ///
        /// (Resolved city, or null when the geographic location is unknown.)
        /// </summary>
        public string? City { get; }

        /// <summary>
        /// Поточний збережений стан життєвого циклу токена.
        ///
        /// (Current persisted lifecycle state of the token.)
        /// </summary>
        public TokenStatus TokenStatus { get; private set; }

        /// <summary>
        /// Дата й час завершення строку дії токена.
        ///
        /// (Date and time when the token expires.)
        /// </summary>
        public DateTimeOffset ExpiresAt { get; }

        /// <summary>
        /// Дата й час успішного одноразового використання токена.
        ///
        /// (Date and time when the token was successfully consumed.)
        /// </summary>
        public DateTimeOffset? ConsumedAt { get; private set; }

        /// <summary>
        /// Дата й час явного відкликання токена.
        ///
        /// (Date and time when the token was explicitly revoked.)
        /// </summary>
        public DateTimeOffset? RevokedAt { get; private set; }
        #endregion

        #region Creation
        /// <summary>
        /// Ініціалізує активний refresh-токен, обчислює семиденний строк дії та очищує
        /// час використання й відкликання.
        ///
        /// (Initializes an active refresh token, calculates its seven-day lifetime, and
        /// clears consumption and revocation timestamps.)
        /// </summary>
        /// <param name="userRefreshTokenId">
        /// Ідентифікатор поточного refresh-токена для обробки.
        ///
        /// (The identifier of the current refresh token to process.)
        /// </param>
        /// <param name="userId">
        /// Ідентифікатор користувача, якому мають належати дані.
        ///
        /// (The identifier of the user who must own the data.)
        /// </param>
        /// <param name="refreshToken">
        /// Секретне значення refresh-токена для порівняння.
        ///
        /// (The secret refresh token value to compare.)
        /// </param>
        /// <param name="deviceInfo">
        /// Інформація про пристрій.
        ///
        /// (The device information.)
        /// </param>
        /// <param name="ipAddress">
        /// IP-адреса пристрою.
        ///
        /// (The device IP address.)
        /// </param>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
        /// <param name="city">
        /// Місто, якщо воно відоме; інакше null.
        ///
        /// (The city when known; otherwise null.)
        /// </param>
        /// <exception cref="DomainDataInconsistencyException">
        /// Кінець строку дії виходить за діапазон DateTimeOffset.
        ///
        /// (The expiration time is outside the DateTimeOffset range.)
        /// </exception>
        private UserRefreshToken(
            UserRefreshTokenId userRefreshTokenId,
            UserId userId,
            RefreshToken refreshToken,
            DeviceInfo deviceInfo,
            IpAddress ipAddress,
            DateTimeOffset now,
            string? city = null)
            : base(userRefreshTokenId, now)
        {
            if (DateTimeOffset.MaxValue - now < ExpirationTime)
            {
                throw DomainDataInconsistencyException.ValueOutOfRange<UserRefreshToken>(
                    nameof(now),
                    now,
                    OperationType.Create
                );
            }

            UserId = userId;
            RefreshToken = refreshToken;
            DeviceInfo = deviceInfo;
            IpAddress = ipAddress;
            City = city;
            TokenStatus = TokenStatus.Active;
            ExpiresAt = now.Add(ExpirationTime);
            ConsumedAt = null;
            RevokedAt = null;
        }

        /// <summary>
        /// Створює активний refresh-токен для користувача, генерує його
        /// ідентифікатор і секретне значення та встановлює строк дії.
        ///
        /// (Creates an active refresh token for a user, generates its
        /// identifier and secret value, and establishes its lifetime.)
        /// </summary>
        /// <param name="userId">
        /// Ідентифікатор власника токена.
        ///
        /// (Identifier of the token owner.)
        /// </param>
        /// <param name="deviceInfo">
        /// Інформація про пристрій поточної сесії.
        ///
        /// (Device information for the current session.)
        /// </param>
        /// <param name="ipAddress">
        /// IP-адреса, з якої створюється токен.
        ///
        /// (The IP address from which the token is created.)
        /// </param>
        /// <param name="now">
        /// Поточний час доменної операції.
        ///
        /// (The current domain-operation time.)
        /// </param>
        /// <param name="city">
        /// Визначене місто або null, якщо воно невідоме.
        ///
        /// (The resolved city, or null when it is unknown.)
        /// </param>
        /// <returns>
        /// Створений активний refresh-токен.
        ///
        /// (The newly created active refresh token.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Обов’язковий доменний об’єкт відсутній або строк дії токена не вміщується в
        /// допустимий діапазон DateTimeOffset після now.
        ///
        /// (A required domain object is missing, or the token lifetime does not fit in
        /// the supported DateTimeOffset range after now.)
        /// </exception>
        internal static UserRefreshToken Create(
            UserId userId,
            DeviceInfo deviceInfo,
            IpAddress ipAddress,
            DateTimeOffset now,
            string? city = null)
        {
            DomainGuard.AgainstNull<UserRefreshToken>(
                OperationType.Create,
                (userId, nameof(userId)),
                (deviceInfo, nameof(deviceInfo)),
                (ipAddress, nameof(ipAddress))
            );

            return new UserRefreshToken(
                UserRefreshTokenId.Create(),
                userId,
                RefreshToken.Create(),
                deviceInfo,
                ipAddress,
                now,
                city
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
        /// <param name="userRefreshTokenId">
        /// Ідентифікатор поточного refresh-токена для обробки.
        ///
        /// (The identifier of the current refresh token to process.)
        /// </param>
        /// <param name="userId">
        /// Ідентифікатор користувача, якому мають належати дані.
        ///
        /// (The identifier of the user who must own the data.)
        /// </param>
        /// <param name="refreshToken">
        /// Секретне значення refresh-токена для порівняння.
        ///
        /// (The secret refresh token value to compare.)
        /// </param>
        /// <param name="deviceInfo">
        /// Інформація про пристрій.
        ///
        /// (The device information.)
        /// </param>
        /// <param name="ipAddress">
        /// IP-адреса пристрою.
        ///
        /// (The device IP address.)
        /// </param>
        /// <param name="city">
        /// Місто, якщо воно відоме; інакше null.
        ///
        /// (The city when known; otherwise null.)
        /// </param>
        /// <param name="tokenStatus">
        /// Статус токена, використаний у відповідному переході або перевірці.
        ///
        /// (The token status used by the corresponding transition or validation.)
        /// </param>
        /// <param name="expiresAt">
        /// Кінець строку дії; цей момент уже не належить до дозволеного інтервалу
        /// використання.
        ///
        /// (The expiration time; this instant is already outside the allowed usage
        /// interval.)
        /// </param>
        /// <param name="consumedAt">
        /// Час використання токена або null, якщо його не було використано.
        ///
        /// (The token consumption time, or null if it was not consumed.)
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
        private UserRefreshToken(
            UserRefreshTokenId userRefreshTokenId,
            UserId userId,
            RefreshToken refreshToken,
            DeviceInfo deviceInfo,
            IpAddress ipAddress,
            string? city,
            TokenStatus tokenStatus,
            DateTimeOffset expiresAt,
            DateTimeOffset? consumedAt,
            DateTimeOffset createdAt,
            DateTimeOffset? revokedAt)
            : base(userRefreshTokenId, createdAt)
        {
            UserId = userId;
            RefreshToken = refreshToken;
            DeviceInfo = deviceInfo;
            IpAddress = ipAddress;
            City = city;
            TokenStatus = tokenStatus;
            ExpiresAt = expiresAt;
            ConsumedAt = consumedAt;
            RevokedAt = revokedAt;
        }

        /// <summary>
        /// Відновлює refresh-токен зі збереженого стану
        /// та перевіряє його часові й статусні інваріанти.
        ///
        /// (Restores a refresh token from its persisted state
        /// and validates its temporal and status invariants.)
        /// </summary>
        /// <param name="userRefreshTokenId">
        /// Збережений ідентифікатор сутності токена.
        ///
        /// (The persisted token entity identifier.)
        /// </param>
        /// <param name="userId">
        /// Ідентифікатор власника токена.
        ///
        /// (Identifier of the token owner.)
        /// </param>
        /// <param name="refreshToken">
        /// Відновлене доменне значення refresh-токена.
        ///
        /// (The restored domain refresh token value.)
        /// </param>
        /// <param name="deviceInfo">
        /// Відновлена інформація про пристрій.
        ///
        /// (The restored device information.)
        /// </param>
        /// <param name="ipAddress">
        /// Відновлена IP-адреса.
        ///
        /// (The restored IP address.)
        /// </param>
        /// <param name="city">
        /// Збережене місто або null, якщо воно невідоме.
        ///
        /// (The persisted city, or null when it is unknown.)
        /// </param>
        /// <param name="tokenStatus">
        /// Збережений статус токена.
        ///
        /// (The persisted token status.)
        /// </param>
        /// <param name="expiresAt">
        /// Збережений час завершення строку дії токена.
        ///
        /// (The persisted token expiration time.)
        /// </param>
        /// <param name="consumedAt">
        /// Час одноразового використання або null, якщо токен не використано.
        ///
        /// (The consumption time, or null when the token has not been consumed.)
        /// </param>
        /// <param name="createdAt">
        /// Збережений час створення токена.
        ///
        /// (The persisted token creation time.)
        /// </param>
        /// <param name="revokedAt">
        /// Час відкликання або null, якщо токен не відкликано.
        ///
        /// (The revocation time, or null when the token has not been revoked.)
        /// </param>
        /// <returns>
        /// Відновлений refresh-токен.
        ///
        /// (The restored refresh token.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Виникає, якщо обов’язкові доменні об’єкти відсутні,
        /// статус не підтримується або час використання чи відкликання
        /// передує часу створення токена.
        ///
        /// (Thrown when required domain objects are missing,
        /// the status is unsupported, or the consumption or revocation time
        /// precedes the token creation time.)
        /// </exception>
        /// <exception cref="DomainInvariantViolationException">
        /// Виникає, якщо час завершення строку дії не пізніший за час створення
        /// або статус токена не узгоджується з його часовими полями.
        ///
        /// (Thrown when the expiration time is not later than the creation time
        /// or the token status is inconsistent with its lifecycle timestamps.)
        /// </exception>
        public static UserRefreshToken Restore(
            UserRefreshTokenId userRefreshTokenId,
            UserId userId,
            RefreshToken refreshToken,
            DeviceInfo deviceInfo,
            IpAddress ipAddress,
            string? city,
            TokenStatus tokenStatus,
            DateTimeOffset expiresAt,
            DateTimeOffset? consumedAt,
            DateTimeOffset createdAt,
            DateTimeOffset? revokedAt)
        {
            DomainGuard.AgainstNull<UserRefreshToken>(
                OperationType.Restore,
                (userRefreshTokenId, nameof(userRefreshTokenId)),
                (userId, nameof(userId)),
                (refreshToken, nameof(refreshToken)),
                (deviceInfo, nameof(deviceInfo)),
                (ipAddress, nameof(ipAddress))
            );

            ValidateState(OperationType.Restore, tokenStatus, expiresAt, consumedAt, createdAt, revokedAt);

            return new UserRefreshToken(
                userRefreshTokenId,
                userId,
                refreshToken,
                deviceInfo,
                ipAddress,
                city,
                tokenStatus,
                expiresAt,
                consumedAt,
                createdAt,
                revokedAt
            );
        }
        #endregion

        #region Validation
        /// <summary>
        /// Перевіряє строк дії токена, хронологію його використання
        /// й відкликання та узгодженість статусу з часовими полями.
        ///
        /// (Validates the token lifetime, the chronology of its consumption
        /// and revocation, and the consistency of its status with its timestamps.)
        /// </summary>
        /// <param name="operationType">
        /// Тип доменної операції для діагностики.
        ///
        /// (The domain operation type used in diagnostics.)
        /// </param>
        /// <param name="tokenStatus">
        /// Статус токена, використаний у відповідному переході або перевірці.
        ///
        /// (The token status used by the corresponding transition or validation.)
        /// </param>
        /// <param name="expiresAt">
        /// Кінець строку дії; цей момент уже не належить до дозволеного інтервалу
        /// використання.
        ///
        /// (The expiration time; this instant is already outside the allowed usage
        /// interval.)
        /// </param>
        /// <param name="consumedAt">
        /// Час використання токена або null, якщо його не було використано.
        ///
        /// (The token consumption time, or null if it was not consumed.)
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
        private static void ValidateState(
            OperationType operationType,
            TokenStatus tokenStatus,
            DateTimeOffset expiresAt,
            DateTimeOffset? consumedAt,
            DateTimeOffset createdAt,
            DateTimeOffset? revokedAt)
        {
            DomainGuard.AgainstUndefinedEnum<UserRefreshToken>(
                operationType,
                (tokenStatus, nameof(tokenStatus))
            );

            if (expiresAt <= createdAt)
            {
                throw DomainInvariantViolationException.BrokenState<UserRefreshToken>(
                    "Expiration time must be later than creation time.",
                    new Dictionary<string, object?>
                    {
                        ["CreatedAt"] = createdAt,
                        ["ExpiresAt"] = expiresAt
                    },
                    operationType
                );
            }

            ValidateLifecycleTimestamps(
                operationType,
                createdAt,
                (consumedAt, nameof(consumedAt)),
                (revokedAt, nameof(revokedAt))
            );

            bool isValidStatus = tokenStatus switch
            {
                TokenStatus.Active =>
                    consumedAt is null
                    && revokedAt is null,

                TokenStatus.Expired =>
                    consumedAt is null
                    && revokedAt is null,

                TokenStatus.Consumed =>
                    consumedAt is not null
                    && consumedAt.Value < expiresAt
                    && revokedAt is null,

                TokenStatus.Revoked =>
                    revokedAt is not null
                    && consumedAt is null,

                _ => false
            };

            if (!isValidStatus)
            {
                throw DomainInvariantViolationException.BrokenState<UserRefreshToken>(
                    $"Inconsistent state: fields '{nameof(tokenStatus)}' and '{nameof(consumedAt)}' " +
                    $"and '{nameof(revokedAt)}' are not consistent!",
                    new Dictionary<string, object?>
                    {
                        ["TokenStatus"] = tokenStatus,
                        ["ExpiresAt"] = expiresAt,
                        ["ConsumedAt"] = consumedAt,
                        ["RevokedAt"] = revokedAt,
                    },
                    operationType
                );
            }
        }

        /// <summary>
        /// Перевіряє, що кожне задане часове значення не передує
        /// часу створення токена. Значення null пропускаються.
        ///
        /// (Validates that each supplied timestamp does not precede
        /// the token creation time. Null values are skipped.)
        /// </summary>
        /// <param name="operationType">
        /// Операція, під час якої виконується перевірка.
        ///
        /// (The operation during which validation is performed.)
        /// </param>
        /// <param name="createdAt">
        /// Час створення токена.
        ///
        /// (The token creation time.)
        /// </param>
        /// <param name="currentsTime">
        /// Необов’язкові часові значення з назвами відповідних полів.
        ///
        /// (Optional timestamps paired with their corresponding field names.)
        /// </param>
        /// <exception cref="DomainDataInconsistencyException">
        /// Виникає, якщо задане часове значення передує часу створення токена.
        ///
        /// (Thrown when a supplied timestamp precedes the token creation time.)
        /// </exception>
        private static void ValidateLifecycleTimestamps(
            OperationType operationType,
            DateTimeOffset createdAt,
            params (DateTimeOffset? currentTime, string nameCurrentTime)[] currentsTime)
        {
            foreach (var (time, name) in currentsTime)
            {
                if (time.HasValue)
                {
                    DomainGuard.AgainstEarlierThan<UserRefreshToken>(
                        operationType,
                        (time.Value, name),
                        (createdAt, nameof(createdAt))
                    );
                }
            }
        }
        #endregion

        #region Queries
        /// <summary>
        /// Визначає, чи може refresh-токен бути використаний
        /// у вказаний момент часу.
        ///
        /// (Determines whether the refresh token can be used
        /// at the specified point in time.)
        /// </summary>
        /// <param name="now">
        /// Час, для якого виконується перевірка.
        ///
        /// (The point in time for which the check is performed.)
        /// </param>
        /// <returns>
        /// true, якщо токен має статус Active, уже створений
        /// і строк його дії ще не завершився; інакше false.
        ///
        /// (true when the token is Active, has already been created,
        /// and has not yet expired; otherwise, false.)
        /// </returns>
        public bool CanBeUsed(DateTimeOffset now)
        {
            return TokenStatus == TokenStatus.Active
                && now >= CreatedAt
                && !HasExpirationElapsed(now);
        }

        /// <summary>
        /// Визначає, чи настав або минув час завершення строку дії токена.
        ///
        /// Перевірка не залежить від поточного статусу токена.
        ///
        /// (Determines whether the token expiration time has been reached or passed.
        ///
        /// The check is independent of the current token status.)
        /// </summary>
        /// <param name="now">
        /// Час, для якого виконується перевірка.
        ///
        /// (The point in time for which the check is performed.)
        /// </param>
        /// <returns>
        /// true, якщо now дорівнює ExpiresAt або перевищує його; інакше false.
        ///
        /// (true when now is equal to or later than ExpiresAt; otherwise, false.)
        /// </returns>
        public bool HasExpirationElapsed(DateTimeOffset now)
        {
            return now >= ExpiresAt;
        }

        /// <summary>
        /// Повертає залишок часу, протягом якого токен може бути використаний.
        ///
        /// (Returns the remaining period during which the token can be used.)
        /// </summary>
        /// <param name="now">
        /// Час, відносно якого обчислюється залишок.
        ///
        /// (The point in time from which the remaining period is calculated.)
        /// </param>
        /// <returns>
        /// Залишок часу до завершення строку дії або TimeSpan.Zero,
        /// якщо токен не може бути використаний у вказаний момент.
        ///
        /// (The remaining time until expiration, or TimeSpan.Zero
        /// when the token cannot be used at the specified point in time.)
        /// </returns>
        public TimeSpan GetRemainingUsableTime(DateTimeOffset now)
        {
            if (!CanBeUsed(now))
            {
                return TimeSpan.Zero;
            }

            return ExpiresAt - now;
        }
        #endregion

        #region Behavior (Consume)
        /// <summary>
        /// Без зміни стану перевіряє Active та нижню часову межу; відмовляє, якщо now не
        /// менше ExpiresAt.
        ///
        /// (Without changing state, checks Active status and the lower time boundary;
        /// rejects when now is at least ExpiresAt.)
        /// </summary>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
        /// <returns>
        /// Успіх для непростроченого токена або помилка ExpiredToken.
        ///
        /// (Success for an unexpired token or an ExpiredToken error.)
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
        internal Result ValidateConsume(DateTimeOffset now)
        {
            EnsureActiveTokenState(now, TokenStatus.Consumed);

            if (HasExpirationElapsed(now))
            {
                return Result.Failure(RefreshTokenErrors.ExpiredToken<UserRefreshToken>());
            }

            return Result.Success();
        }

        /// <summary>
        /// Повторно перевіряє можливість використання й лише після успіху встановлює
        /// Consumed та ConsumedAt.
        ///
        /// (Revalidates consumption eligibility and sets Consumed and ConsumedAt only
        /// after success.)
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
        /// <exception cref="DomainInvalidOperationException">
        /// Перевірка використання повернула помилку строку дії.
        ///
        /// (Consumption validation returned an expiration error.)
        /// </exception>
        internal void MarkAsConsumed(DateTimeOffset now)
        {
            ExecuteStateTransition(
                now,
                validate: ValidateConsume,
                operationName: nameof(MarkAsConsumed),
                preconditionMessage: "The refresh token must be active and unexpired before consumption.",
                applyTransition: () =>
                {
                    TokenStatus = TokenStatus.Consumed;
                    ConsumedAt = now;
                }
            );
        }
        #endregion

        #region Behavior (Revoke)
        /// <summary>
        /// Перевіряє нижню часову межу та статус Active для відкликання; завершення
        /// строку дії саме по собі відкликанню не заважає.
        ///
        /// (Checks the lower time boundary and Active status for revocation; expiration
        /// alone does not prevent entity-level revocation.)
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
        internal void ValidateRevoke(DateTimeOffset now)
        {
            EnsureActiveTokenState(now, TokenStatus.Revoked);
        }

        /// <summary>
        /// Перевіряє передумови відкликання, встановлює Revoked і записує RevokedAt.
        ///
        /// (Validates revocation preconditions, sets Revoked, and records RevokedAt.)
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
        internal void MarkAsRevoked(DateTimeOffset now)
        {
            ValidateRevoke(now);

            TokenStatus = TokenStatus.Revoked;
            RevokedAt = now;
        }
        #endregion

        #region Behavior (Expired)
        /// <summary>
        /// Без зміни стану перевіряє Active, нижню часову межу та завершення строку дії
        /// за now не менше ExpiresAt.
        ///
        /// (Without changing state, checks Active status, the lower time boundary, and
        /// elapsed lifetime when now is at least ExpiresAt.)
        /// </summary>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
        /// <returns>
        /// Успіх або помилка UnexpiredToken, якщо строк ще не завершився.
        ///
        /// (Success or an UnexpiredToken error when the lifetime has not elapsed.)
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
        internal Result ValidateExpired(DateTimeOffset now)
        {
            EnsureActiveTokenState(now, TokenStatus.Expired);

            if (!HasExpirationElapsed(now))
            {
                return Result.Failure(RefreshTokenErrors.UnexpiredToken<UserRefreshToken>());
            }

            return Result.Success();
        }

        /// <summary>
        /// Повторно перевіряє завершення строку дії та після успіху встановлює Expired.
        ///
        /// (Revalidates elapsed lifetime and sets Expired after success.)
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
        /// <exception cref="DomainInvalidOperationException">
        /// Перевірка прострочення повернула UnexpiredToken.
        ///
        /// (Expiration validation returned UnexpiredToken.)
        /// </exception>
        internal void MarkAsExpired(DateTimeOffset now)
        {
            ExecuteStateTransition(
                now,
                validate: ValidateExpired,
                operationName: nameof(MarkAsExpired),
                preconditionMessage: "The refresh token must be active and its expiration time must have been reached.",
                applyTransition: () =>
                {
                    TokenStatus = TokenStatus.Expired;
                }
            );
        }
        #endregion

        #region Helpers
        /// <summary>
        /// Перевіряє час відносно CreatedAt, визначеність поточного статусу та його
        /// відповідність Active; цільовий статус використовується для діагностики.
        ///
        /// (Checks time against CreatedAt, validates the current status, and requires
        /// Active; the target status is used for diagnostics.)
        /// </summary>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
        /// <param name="tokenStatus">
        /// Статус токена, використаний у відповідному переході або перевірці.
        ///
        /// (The token status used by the corresponding transition or validation.)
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
        private void EnsureActiveTokenState(DateTimeOffset now, TokenStatus tokenStatus)
        {
            DomainGuard.AgainstEarlierThan<UserRefreshToken>(
                OperationType.Update,
                (now, nameof(now)),
                (CreatedAt, nameof(CreatedAt))
            );

            DomainGuard.AgainstUndefinedEnum<UserRefreshToken>(
                OperationType.Update,
                (TokenStatus, nameof(TokenStatus))
            );

            if (TokenStatus != TokenStatus.Active)
            {
                throw DomainInvariantViolationException.BrokenState<UserRefreshToken>(
                    $"Only an active refresh token can transition to the '{tokenStatus.ToString()}' state.",
                    new Dictionary<string, object?>
                    {
                        ["RefreshTokenId"] = Id.Value,
                        ["CurrentStatusToken"] = TokenStatus,
                    },
                    OperationType.Update
                );
            }
        }

        /// <summary>
        /// Виконує перевірку передумов переходу й застосовує передану зміну стану лише за
        /// успішного результату.
        ///
        /// (Validates transition preconditions and applies the supplied state change only
        /// when validation succeeds.)
        /// </summary>
        /// <remarks>
        /// Винятки перевірки передаються викликачеві без перехоплення. Колбеки передають
        /// внутрішні сценарії сутності.
        ///
        /// (Validation exceptions propagate to the caller. Callbacks are supplied by
        /// internal entity operations.)
        /// </remarks>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
        /// <param name="validate">
        /// Перевірка передумов переходу для переданого часу.
        ///
        /// (The transition precondition validation for the supplied time.)
        /// </param>
        /// <param name="operationName">
        /// Назва операції для діагностичного контексту.
        ///
        /// (The operation name used in diagnostics.)
        /// </param>
        /// <param name="preconditionMessage">
        /// Опис передумови для винятку у разі невдалої перевірки.
        ///
        /// (The precondition description used in the exception when validation fails.)
        /// </param>
        /// <param name="applyTransition">
        /// Зміна стану, яка виконується лише після успішної перевірки.
        ///
        /// (The state change performed only after successful validation.)
        /// </param>
        /// <exception cref="DomainInvalidOperationException">
        /// Перевірка повернула невдалий Result.
        ///
        /// (Validation returned a failed Result.)
        /// </exception>
        private void ExecuteStateTransition(
            DateTimeOffset now,
            Func<DateTimeOffset, Result> validate,
            string operationName,
            string preconditionMessage,
            Action applyTransition)
        {
            var validation = validate(now);

            if (validation.IsFailure)
            {
                throw DomainInvalidOperationException.PreconditionFailed<UserRefreshToken>(
                    operationName,
                    preconditionMessage,
                    OperationType.Update,
                    context: new Dictionary<string, object>
                    {
                        ["RefreshTokenId"] = Id.Value,
                        ["TokenStatus"] = TokenStatus,
                        ["ExpiresAt"] = ExpiresAt,
                        ["OperationTime"] = now
                    }
                );
            }

            applyTransition();
        }
        #endregion
    }
}
