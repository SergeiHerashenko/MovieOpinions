using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Guard;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.AggregateChanges.RefreshTokens;
using Authorization.Domain.Users.AggregateChanges.Users;
using Authorization.Domain.Users.Entities.UsersRefreshToken;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.DevicesInfo;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.IpAddresses;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.RefreshTokens;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.RefreshTokens.Errors;

namespace Authorization.Domain.Users.Aggregate
{
    public partial class User
    {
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

            UpdatedAt = now;

            AddAggregateChange(new UserUpdated(this, now));

            return Result<UserRefreshToken>.Success(refreshToken);
        }

        public Result ExpireRefreshToken(UserRefreshTokenId userRefreshTokenId, DateTimeOffset now)
        {
            DomainGuard.AgainstNull<User>(
                OperationType.Update,
                (userRefreshTokenId, nameof(userRefreshTokenId))
            );

            EnsureValidOperationTimestamp(now);

            var refreshToken = _refreshTokens
                .FirstOrDefault(x => x.Id == userRefreshTokenId);

            if (refreshToken is null)
            {
                return Result.Failure(RefreshTokenErrors.NotFoundToken<User>());
            }

            var resultExpire = refreshToken.ValidateExpired(now);

            if (resultExpire.IsFailure)
            {
                return resultExpire;
            }

            refreshToken.MarkAsExpired(now);

            _refreshTokens.Remove(refreshToken);

            AddAggregateChange(
                new UserRefreshTokenUpdated(
                    refreshToken.Id,
                    refreshToken.UserId,
                    refreshToken.TokenStatus,
                    refreshToken.ConsumedAt,
                    refreshToken.RevokedAt,
                    now
                )
            );

            UpdatedAt = now;

            AddAggregateChange(new UserUpdated(this, now));

            return Result.Success();
        }

        public Result ConsumeRefreshToken(UserRefreshTokenId userRefreshTokenId, DateTimeOffset now)
        {
            DomainGuard.AgainstNull<User>(
                OperationType.Update,
                (userRefreshTokenId, nameof(userRefreshTokenId))
            );

            EnsureValidOperationTimestamp(now);

            var access = ProvideAccess(now);

            if (access.IsFailure)
            {
                return Result.Failure(access.Errors);
            }

            var refreshToken = _refreshTokens
                .FirstOrDefault(x => x.Id == userRefreshTokenId);

            if (refreshToken is null)
            {
                return Result.Failure(RefreshTokenErrors.NotFoundToken<User>());
            }

            var resultConsume = refreshToken.ValidateConsume(now);

            if (resultConsume.IsFailure)
            {
                if (refreshToken.HasExpirationElapsed(now))
                {
                    var resultExpired = refreshToken.ValidateExpired(now);

                    if (resultExpired.IsFailure)
                    {
                        return Result.Failure(resultExpired.Errors);
                    }

                    refreshToken.MarkAsExpired(now);

                    _refreshTokens.Remove(refreshToken);

                    AddAggregateChange(
                        new UserRefreshTokenUpdated(
                            refreshToken.Id,
                            refreshToken.UserId,
                            refreshToken.TokenStatus,
                            refreshToken.ConsumedAt,
                            refreshToken.RevokedAt,
                            now
                        )
                    );

                    UpdatedAt = now;

                    AddAggregateChange(new UserUpdated(this, now));
                }

                return Result.Failure(resultConsume.Errors);
            }

            refreshToken.MarkAsConsumed(now);

            _refreshTokens.Remove(refreshToken);

            AddAggregateChange(
                new UserRefreshTokenUpdated(
                    refreshToken.Id,
                    refreshToken.UserId,
                    refreshToken.TokenStatus,
                    refreshToken.ConsumedAt,
                    refreshToken.RevokedAt,
                    now
                )
            );

            UpdatedAt = now;

            AddAggregateChange(new UserUpdated(this, now));

            return Result.Success();
        }

        public Result RevokeRefreshToken(UserRefreshTokenId userRefreshTokenId, DateTimeOffset now)
        {
            DomainGuard.AgainstNull<User>(
                OperationType.Update,
                (userRefreshTokenId, nameof(userRefreshTokenId))
            );

            EnsureValidOperationTimestamp(now);

            var refreshToken = _refreshTokens
                .FirstOrDefault(x => x.Id == userRefreshTokenId);

            if (refreshToken is null)
            {
                return Result.Failure(RefreshTokenErrors.NotFoundToken<User>());
            }

            if (refreshToken.HasExpirationElapsed(now))
            {
                var resultExpired = refreshToken.ValidateExpired(now);

                if (resultExpired.IsFailure)
                {
                    return resultExpired;
                }

                refreshToken.MarkAsExpired(now);

                _refreshTokens.Remove(refreshToken);

                AddAggregateChange(
                    new UserRefreshTokenUpdated(
                        refreshToken.Id,
                        refreshToken.UserId,
                        refreshToken.TokenStatus,
                        refreshToken.ConsumedAt,
                        refreshToken.RevokedAt,
                        now
                    )
                );

                UpdatedAt = now;

                AddAggregateChange(new UserUpdated(this, now));

                return Result.Success();
            }

            refreshToken.ValidateRevoke(now);

            refreshToken.MarkAsRevoked(now);

            _refreshTokens.Remove(refreshToken);

            AddAggregateChange(
                new UserRefreshTokenUpdated(
                    refreshToken.Id,
                    refreshToken.UserId,
                    refreshToken.TokenStatus,
                    refreshToken.ConsumedAt,
                    refreshToken.RevokedAt,
                    now
                )
            );

            UpdatedAt = now;

            AddAggregateChange(new UserUpdated(this, now));

            return Result.Success();
        }

        public void TerminateAllRefreshToken(DateTimeOffset now)
        {
            EnsureValidOperationTimestamp(now);

            var refreshTokens = _refreshTokens.ToArray();

            if (refreshTokens.Length == 0)
            {
                return;
            }

            foreach (var refreshToken in refreshTokens)
            {
                if (refreshToken.HasExpirationElapsed(now))
                {
                    refreshToken.ValidateExpired(now);
                }
                else
                {
                    refreshToken.ValidateRevoke(now);
                }
            }

            foreach (var refreshToken in refreshTokens)
            {
                if (refreshToken.HasExpirationElapsed(now))
                {
                    refreshToken.MarkAsExpired(now);
                }
                else
                {
                    refreshToken.MarkAsRevoked(now);
                }
            }

            foreach (var refreshToken in refreshTokens)
            {
                _refreshTokens.Remove(refreshToken);

                AddAggregateChange(
                    new UserRefreshTokenUpdated(
                        refreshToken.Id,
                        refreshToken.UserId,
                        refreshToken.TokenStatus,
                        refreshToken.ConsumedAt,
                        refreshToken.RevokedAt,
                        now
                    )
                );
            }

            UpdatedAt = now;

            AddAggregateChange(new UserUpdated(this, now));
        }
    }
}
