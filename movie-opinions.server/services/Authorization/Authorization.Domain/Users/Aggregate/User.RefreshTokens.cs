using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Guard;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.AggregateChanges.RefreshTokens;
using Authorization.Domain.Users.Entities.UsersRefreshToken;
using Authorization.Domain.Users.Entities.UsersRefreshToken.Enums;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.DevicesInfo;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.IpAddresses;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.RefreshTokens;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.RefreshTokens.Errors;

namespace Authorization.Domain.Users.Aggregate
{
    public partial class User
    {
        #region Queries
        /// <summary>
        /// Перевіряє наявність секретного значення токена в поточній колекції
        /// refresh-токенів.
        ///
        /// (Checks whether the secret token value exists in the current refresh token
        /// collection.)
        /// </summary>
        /// <param name="refreshToken">
        /// Секретне значення refresh-токена для порівняння.
        ///
        /// (The secret refresh token value to compare.)
        /// </param>
        /// <returns>
        /// true, якщо значення знайдено; інакше false. Строк дії тут не перевіряється.
        ///
        /// (true when the value is found; otherwise false. This method does not check
        /// expiration.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Переданий токен дорівнює null.
        ///
        /// (The supplied token is null.)
        /// </exception>
        public bool ContainsRefreshToken(RefreshToken refreshToken)
        {
            DomainGuard.AgainstNull<User>(
                OperationType.Read,
                (refreshToken, nameof(refreshToken))
            );

            return _refreshTokens.Any(token =>
                token.RefreshToken.Equals(refreshToken)
            );
        }
        #endregion

        #region Creation
        /// <summary>
        /// Після перевірки доступу створює активний refresh-токен, приєднує його до
        /// агрегату та записує створення токена й оновлення користувача.
        ///
        /// (After checking access, creates an active refresh token, attaches it to the
        /// aggregate, and records token creation and a user update.)
        /// </summary>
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
        /// <returns>
        /// Створений токен або помилка доступу.
        ///
        /// (The created token or an access error.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Час операції передує дозволеній нижній межі або обов’язкові доменні дані
        /// відсутні чи некоректні.
        ///
        /// (The operation time precedes its allowed lower bound, or required domain data
        /// is missing or invalid.)
        /// </exception>
        public Result<UserRefreshToken> CreateRefreshToken(
            DeviceInfo deviceInfo,
            IpAddress ipAddress,
            DateTimeOffset now,
            string? city = null)
        {
            DomainGuard.AgainstNull<User>(
                OperationType.Update,
                (deviceInfo, nameof(deviceInfo)),
                (ipAddress, nameof(ipAddress))
            );

            EnsureValidOperationTimestamp(now);

            var access = ProvideAccess(now);

            if (access.IsFailure)
            {
                return Result<UserRefreshToken>.Failure(access.Errors);
            }

            var refreshToken = UserRefreshToken.Create(Id, deviceInfo, ipAddress, now, city);

            _refreshTokens.Add(refreshToken);

            AddAggregateChange(new UserRefreshTokenCreated(refreshToken, now));

            RecordUserUpdate(now);

            return Result<UserRefreshToken>.Success(refreshToken);
        }
        #endregion

        #region Behavior (Expire)
        /// <summary>
        /// Позначає знайдений поточний refresh-токен простроченим, якщо now не менше
        /// ExpiresAt; вилучає його з активної колекції та записує зміни.
        ///
        /// (Marks the located current refresh token expired when now is at least
        /// ExpiresAt, removes it from the active collection, and records the changes.)
        /// </summary>
        /// <param name="userRefreshTokenId">
        /// Ідентифікатор поточного refresh-токена для обробки.
        ///
        /// (The identifier of the current refresh token to process.)
        /// </param>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
        /// <returns>
        /// Успіх; помилка відсутності токена або незавершеного строку дії. За очікуваної
        /// відмови токен не змінюється.
        ///
        /// (Success, a missing-token error, or an error that the lifetime has not
        /// elapsed. An expected failure leaves the token unchanged.)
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
        public Result ExpireRefreshToken(UserRefreshTokenId userRefreshTokenId, DateTimeOffset now)
        {
            return ProcessRefreshToken(
                userRefreshTokenId,
                now,
                token =>
                {
                    var resultExpire = token.ValidateExpired(now);

                    if (resultExpire.IsFailure)
                    {
                        return resultExpire;
                    }

                    token.MarkAsExpired(now);

                    return Result.Success();
                }
            );
        }
        #endregion

        #region Behavior (Consume)
        /// <summary>
        /// Після перевірки доступу одноразово використовує активний непрострочений
        /// refresh-токен і записує його кінцевий стан.
        ///
        /// (After checking access, consumes an active unexpired refresh token once and
        /// records its terminal state.)
        /// </summary>
        /// <remarks>
        /// Якщо строк уже завершився, токен переводиться в Expired, вилучається з
        /// поточної колекції, а зміни токена й користувача накопичуються попри
        /// Result.Failure. Викликач має врахувати ці зміни під час збереження.
        ///
        /// (When the lifetime has elapsed, the token is marked Expired and removed from
        /// the current collection, and token/user changes are queued despite
        /// Result.Failure. The caller must account for these changes when persisting.)
        /// </remarks>
        /// <param name="userRefreshTokenId">
        /// Ідентифікатор поточного refresh-токена для обробки.
        ///
        /// (The identifier of the current refresh token to process.)
        /// </param>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
        /// <returns>
        /// Успіх після використання; інакше помилка доступу, пошуку чи строку дії.
        ///
        /// (Success after consumption; otherwise an access, lookup, or expiration error.)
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
        public Result ConsumeRefreshToken(UserRefreshTokenId userRefreshTokenId, DateTimeOffset now)
        {
            return ProcessRefreshToken(
                userRefreshTokenId,
                now,
                token =>
                {
                    var consumeResult = token.ValidateConsume(now);

                    if (consumeResult.IsSuccess)
                    {
                        token.MarkAsConsumed(now);

                        return Result.Success();
                    }

                    if (token.HasExpirationElapsed(now))
                    {
                        var expiredResult = token.ValidateExpired(now);

                        if (expiredResult.IsFailure)
                        {
                            return Result.Failure(expiredResult.Errors);
                        }

                        token.MarkAsExpired(now);
                    }

                    return Result.Failure(consumeResult.Errors);
                },
                accessCheck: () => ProvideAccess(now)
            );
        }
        #endregion

        #region Behavior (Revoke)
        /// <summary>
        /// Припиняє дію поточного refresh-токена: прострочений переводить у Expired,
        /// інший активний — у Revoked. Вилучає його з поточної колекції та записує зміни.
        ///
        /// (Terminates the current refresh token: an elapsed token becomes Expired and
        /// another active token becomes Revoked. Removes it from the current collection
        /// and records the changes.)
        /// </summary>
        /// <param name="userRefreshTokenId">
        /// Ідентифікатор поточного refresh-токена для обробки.
        ///
        /// (The identifier of the current refresh token to process.)
        /// </param>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
        /// <returns>
        /// Успіх після припинення або помилка відсутності токена. Доступ користувача не
        /// перевіряється.
        ///
        /// (Success after termination or a missing-token error. User access is not
        /// checked.)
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
        public Result RevokeRefreshToken(UserRefreshTokenId userRefreshTokenId, DateTimeOffset now)
        {
            return ProcessRefreshToken(
                userRefreshTokenId,
                now,
                token =>
                {
                    if (token.HasExpirationElapsed(now))
                    {
                        var expiredResult = token.ValidateExpired(now);

                        if (expiredResult.IsFailure)
                        {
                            return expiredResult;
                        }

                        token.MarkAsExpired(now);

                        return Result.Success();
                    }

                    token.ValidateRevoke(now);
                    token.MarkAsRevoked(now);

                    return Result.Success();
                }
            );
        }
        #endregion

        #region Behavior (Termination)
        /// <summary>
        /// Спочатку перевіряє всі поточні refresh-токени, потім переводить прострочені в
        /// Expired, а решту в Revoked; вилучає їх і записує зміни.
        ///
        /// (Validates all current refresh tokens first, then marks elapsed tokens Expired
        /// and the others Revoked; removes them and records the changes.)
        /// </summary>
        /// <remarks>
        /// Порожня колекція не створює змін. Для непорожньої колекції записує оновлення
        /// кожного токена та одну актуальну зміну UserUpdated. Підготовка всіх токенів
        /// передує першій зміні стану.
        ///
        /// (An empty collection produces no changes. For a non-empty collection, records
        /// an update for each token and one current UserUpdated change. Preparation of
        /// every token precedes the first state change.)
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
        public void TerminateAllRefreshToken(DateTimeOffset now)
        {
            var refreshTokens = PrepareRefreshTokenTermination(now);

            if (refreshTokens.Count == 0)
            {
                return;
            }

            foreach (var refreshToken in refreshTokens)
            {
                MarkForTermination(refreshToken, now);
            }

            foreach (var refreshToken in refreshTokens)
            {
                RemoveAndRecordRefreshToken(refreshToken, now);
            }

            RecordUserUpdate(now);
        }

        /// <summary>
        /// Створює знімок поточної колекції токенів і перевіряє передумови припинення
        /// кожного з них без зміни стану.
        ///
        /// (Takes a snapshot of the current token collection and validates the
        /// termination preconditions of every token without changing state.)
        /// </summary>
        /// <remarks>
        /// Це знімок складу колекції, а не копії сутностей. Підготовку й застосування
        /// слід виконувати над тим самим незміненим агрегатом та з тим самим now.
        ///
        /// (This snapshots collection membership rather than cloning entities.
        /// Preparation and application must use the same unchanged aggregate and the same
        /// now.)
        /// </remarks>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
        /// <returns>
        /// Перевірена колекція посилань на токени; порожня колекція, якщо токенів немає.
        ///
        /// (The validated collection of token references; an empty collection if no
        /// tokens exist.)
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
        public IReadOnlyCollection<UserRefreshToken> PrepareRefreshTokenTermination(DateTimeOffset now)
        {
            var refreshTokens = GetRefreshTokens(now);

            foreach (var refreshToken in refreshTokens)
            {
                ValidateForTermination(refreshToken, now);
            }

            return refreshTokens;
        }
        #endregion

        #region Helpers
        /// <summary>
        /// Перевіряє часову послідовність агрегату та повертає знімок складу поточної
        /// колекції refresh-токенів.
        ///
        /// (Validates aggregate timestamp ordering and returns a snapshot of current
        /// refresh token collection membership.)
        /// </summary>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
        /// <returns>
        /// Масив посилань на поточні токени або порожня колекція.
        ///
        /// (An array of references to current tokens, or an empty collection.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Час операції передує дозволеній нижній межі або обов’язкові доменні дані
        /// відсутні чи некоректні.
        ///
        /// (The operation time precedes its allowed lower bound, or required domain data
        /// is missing or invalid.)
        /// </exception>
        private IReadOnlyCollection<UserRefreshToken> GetRefreshTokens(DateTimeOffset now)
        {
            EnsureValidOperationTimestamp(now);

            return _refreshTokens.Count == 0 ? [] : _refreshTokens.ToArray();
        }

        /// <summary>
        /// Перевіряє вхідні дані, час і необов’язковий доступ, знаходить токен та виконує
        /// передану операцію над ним.
        ///
        /// (Validates arguments, time, and optional access, locates the token, and runs
        /// the supplied operation on it.)
        /// </summary>
        /// <remarks>
        /// За успіху операції або кінцевого статусу токена вилучає токен і записує його
        /// оновлення та UserUpdated. Тому невдалий результат із переходом у Expired теж
        /// накопичує зміни. Передана операція має дотримуватися контракту кінцевого
        /// переходу.
        ///
        /// (When the operation succeeds or the token has a terminal status, removes the
        /// token and records its update and UserUpdated. A failed result that
        /// transitioned to Expired therefore also queues changes. The supplied operation
        /// must honor the terminal-transition contract.)
        /// </remarks>
        /// <param name="userRefreshTokenId">
        /// Ідентифікатор поточного refresh-токена для обробки.
        ///
        /// (The identifier of the current refresh token to process.)
        /// </param>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
        /// <param name="action">
        /// Операція над знайденим токеном; повертає результат і за потреби змінює його
        /// стан.
        ///
        /// (The operation on the located token; it returns a result and may change the
        /// token state.)
        /// </param>
        /// <param name="accessCheck">
        /// Необов’язкова перевірка доступу перед пошуком і обробкою токена.
        ///
        /// (The optional access check performed before token lookup and processing.)
        /// </param>
        /// <returns>
        /// Помилка підготовки або результат переданої операції.
        ///
        /// (A preparation error or the result of the supplied operation.)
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
        private Result ProcessRefreshToken(
            UserRefreshTokenId userRefreshTokenId,
            DateTimeOffset now,
            Func<UserRefreshToken, Result> action,
            Func<Result>? accessCheck = null)
        {
            DomainGuard.AgainstNull<User>(
                OperationType.Update,
                (userRefreshTokenId, nameof(userRefreshTokenId)),
                (action, nameof(action))
            );

            EnsureValidOperationTimestamp(now);

            if (accessCheck is not null)
            {
                var access = accessCheck();

                if (access.IsFailure)
                {
                    return Result.Failure(access.Errors);
                }
            }

            var findRefreshToken = FindRefreshToken(userRefreshTokenId);

            if (findRefreshToken.IsFailure)
            {
                return Result.Failure(findRefreshToken.Errors);
            }

            var refreshToken = findRefreshToken.Value;

            var actionResult = action(refreshToken);

            if (actionResult.IsSuccess || refreshToken.TokenStatus is not TokenStatus.Active)
            {
                RemoveAndRecordRefreshToken(refreshToken, now);
                RecordUserUpdate(now);
            }

            return actionResult;
        }

        /// <summary>
        /// Перевіряє припинення токена відповідно до його строку дії: Expired після
        /// завершення строку, Revoked до його завершення.
        ///
        /// (Validates token termination according to its lifetime: Expired after
        /// expiration, Revoked before expiration.)
        /// </summary>
        /// <param name="userRefreshToken">
        /// Поточний refresh-токен користувача.
        ///
        /// (The current user refresh token.)
        /// </param>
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
        /// Перевірка прострочення суперечить попередньо визначеному завершенню строку
        /// дії.
        ///
        /// (Expiration validation contradicts the previously determined elapsed
        /// lifetime.)
        /// </exception>
        private void ValidateForTermination(UserRefreshToken userRefreshToken, DateTimeOffset now)
        {
            if (userRefreshToken.HasExpirationElapsed(now))
            {
                var validation = userRefreshToken.ValidateExpired(now);

                if (validation.IsFailure)
                {
                    throw DomainInvalidOperationException.PreconditionFailed<User>(
                        nameof(ValidateForTermination),
                        "An elapsed refresh token must pass expiration validation.",
                        OperationType.Update,
                        context: new Dictionary<string, object>
                        {
                            ["RefreshTokenId"] = userRefreshToken.Id.Value,
                            ["ExpiresAt"] = userRefreshToken.ExpiresAt,
                            ["OperationTime"] = now,
                            ["ValidationErrorCodes"] = validation.Errors
                                .Select(error => error.Code)
                                .ToArray()
                        }
                    );
                }
            }
            else
            {
                userRefreshToken.ValidateRevoke(now);
            }
        }

        /// <summary>
        /// Застосовує припинення підготовленого токена: встановлює Expired або Revoked
        /// залежно від строку дії.
        ///
        /// (Terminates a prepared token by setting Expired or Revoked according to its
        /// lifetime.)
        /// </summary>
        /// <param name="userRefreshToken">
        /// Поточний refresh-токен користувача.
        ///
        /// (The current user refresh token.)
        /// </param>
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
        private void MarkForTermination(UserRefreshToken userRefreshToken, DateTimeOffset now)
        {
            if (userRefreshToken.HasExpirationElapsed(now))
            {
                userRefreshToken.MarkAsExpired(now);
            }
            else
            {
                userRefreshToken.MarkAsRevoked(now);
            }
        }

        /// <summary>
        /// Шукає поточний refresh-токен за ідентифікатором без зміни стану.
        ///
        /// (Finds a current refresh token by identifier without changing state.)
        /// </summary>
        /// <param name="userRefreshTokenId">
        /// Ідентифікатор поточного refresh-токена для обробки.
        ///
        /// (The identifier of the current refresh token to process.)
        /// </param>
        /// <returns>
        /// Знайдений токен або помилка NotFoundToken.
        ///
        /// (The located token or a NotFoundToken error.)
        /// </returns>
        private Result<UserRefreshToken> FindRefreshToken(UserRefreshTokenId userRefreshTokenId)
        {
            var refreshToken = _refreshTokens
                .FirstOrDefault(x => x.Id == userRefreshTokenId);

            if (refreshToken is null)
            {
                return Result<UserRefreshToken>.Failure(RefreshTokenErrors.NotFoundToken<User>());
            }

            return Result<UserRefreshToken>.Success(refreshToken);
        }

        /// <summary>
        /// Вилучає оброблений токен із поточної колекції та додає знімок його кінцевих
        /// полів у UserRefreshTokenUpdated.
        ///
        /// (Removes the processed token from the current collection and queues a snapshot
        /// of its terminal fields in UserRefreshTokenUpdated.)
        /// </summary>
        /// <remarks>
        /// Перехід статусу має бути виконаний до виклику. Оновлення часу користувача
        /// виконує зовнішній сценарій.
        ///
        /// (The status transition must be applied before this call. The enclosing
        /// operation records the user modification time.)
        /// </remarks>
        /// <param name="userRefreshToken">
        /// Поточний refresh-токен користувача.
        ///
        /// (The current user refresh token.)
        /// </param>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
        private void RemoveAndRecordRefreshToken(UserRefreshToken userRefreshToken, DateTimeOffset now)
        {
            _refreshTokens.Remove(userRefreshToken);

            AddAggregateChange(
                new UserRefreshTokenUpdated(
                    userRefreshToken.Id,
                    userRefreshToken.UserId,
                    userRefreshToken.TokenStatus,
                    userRefreshToken.ConsumedAt,
                    userRefreshToken.RevokedAt,
                    now
                )
            );
        }
        #endregion
    }
}
