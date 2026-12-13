using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Guard;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.AggregateChanges.RefreshTokens;
using Authorization.Domain.Users.AggregateChanges.Users;
using Authorization.Domain.Users.Entities.UsersRefreshToken;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.DevicesInfo;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.IpAddresses;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.RefreshTokens.Errors;

namespace Authorization.Domain.Users.Aggregate
{
    public partial class User
    {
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
        }

        public Result RevokeRefreshToken(UserRefreshTokenId userRefreshTokenId, DateTimeOffset now)
        {
            DomainGuard.AgainstNull<User>(
                OperationType.Update,
                (userRefreshTokenId, nameof(userRefreshTokenId))
            );

            EnsureValidOperationTimestamp(now);

        }
    }
}
