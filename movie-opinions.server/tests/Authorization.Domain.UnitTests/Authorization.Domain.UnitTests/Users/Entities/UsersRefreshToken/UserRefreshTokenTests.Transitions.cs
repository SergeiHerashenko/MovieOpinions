using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Entities.UsersRefreshToken;
using Authorization.Domain.Users.Entities.UsersRefreshToken.Enums;

namespace Authorization.Domain.UnitTests.Users.Entities.UsersRefreshToken
{
    public partial class UserRefreshTokenTests
    {
        public static IEnumerable<object[]> TransitionCases()
        {
            foreach (var status in Enum.GetValues<TokenStatus>())
            {
                foreach (var operation in new[] { "Consume", "Revoke", "Expire" })
                {
                    foreach (var point in new[] { -1, 0, 1, 2, 3 })
                    {
                        foreach (var validateOnly in new[] { true, false })
                        {
                            yield return new object[] { status, operation, point, validateOnly };
                        }
                    }
                }
            }
        }

        private static object TransitionState(UserRefreshToken token)
            => (
                token.Id,
                token.UserId,
                token.TokenStatus,
                token.ConsumedAt,
                token.RevokedAt,
                token.RefreshToken,
                token.ExpiresAt
            );

        private static Result ValidateTransition(UserRefreshToken token, string operation, DateTimeOffset now)
        {
            if (operation == "Consume")
            {
                return token.ValidateConsume(now);
            }
            if (operation == "Expire")
            {
                return token.ValidateExpired(now);
            }

            token.ValidateRevoke(now);

            return Result.Success();
        }

        private static void MarkTransition(UserRefreshToken token, string operation, DateTimeOffset now)
        {
            switch (operation)
            {
                case "Consume":
                    token.MarkAsConsumed(now);
                    break;

                case "Revoke":
                    token.MarkAsRevoked(now);
                    break;

                case "Expire":
                    token.MarkAsExpired(now);
                    break;

                default: throw new ArgumentOutOfRangeException(nameof(operation));
            }
        }

        [Theory]
        [MemberData(nameof(TransitionCases))]
        public void Transition_StatusTimeAndOperation_ValidatesBeforeChangingState(
            TokenStatus status,
            string operation,
            int point,
            bool validateOnly)
        {
            var token = RestoreToken(status,
                consumedAt: status == TokenStatus.Consumed ? T0 : null,
                revokedAt: status == TokenStatus.Revoked ? T0 : null);

            var now = point switch
            {
                -1 => T0.AddTicks(-1),
                0 => T0,
                1 => token.ExpiresAt.AddTicks(-1),
                2 => token.ExpiresAt,
                _ => token.ExpiresAt.AddTicks(1)
            };
            var before = TransitionState(token);

            void Act()
            {
                if (validateOnly)
                {
                    var result = ValidateTransition(token, operation, now);
                    var valid = operation == "Revoke"
                        || (operation == "Consume" ? now < token.ExpiresAt : now >= token.ExpiresAt);

                    Assert.Equal(valid, result.IsSuccess);
                    if (!valid)
                    {
                        var expectedCode = operation == "Consume"
                            ? "REFRESH_TOKEN.EXPIRED_TOKEN" : "REFRESH_TOKEN.UNEXPIRED_TOKEN";

                        Assert.Equal(expectedCode, Assert.Single(result.Errors).Code);
                    }
                }
                else
                {
                    MarkTransition(token, operation, now);
                }
            }

            if (point == -1)
            {
                Assert.Throws<DomainDataInconsistencyException>(Act);
            }
            else if (status != TokenStatus.Active)
            {
                Assert.Throws<DomainInvariantViolationException>(Act);
            }
            else if (!validateOnly &&
                ((operation == "Consume" && point >= 2) || (operation == "Expire" && point < 2)))
            {
                Assert.Throws<DomainInvalidOperationException>(Act);
            }
            else
            {
                Act();
                if (!validateOnly)
                {
                    var target = operation switch
                    {
                        "Consume" => TokenStatus.Consumed,
                        "Revoke" => TokenStatus.Revoked,
                        _ => TokenStatus.Expired
                    };
                    Assert.Equal(target, token.TokenStatus);
                    Assert.Equal(operation == "Consume" ? now : (DateTimeOffset?)null, token.ConsumedAt);
                    Assert.Equal(operation == "Revoke" ? now : (DateTimeOffset?)null, token.RevokedAt);
                    // Стан після переходу повинен проходити справжній Restore.
                    // The transitioned state must pass the actual Restore factory.
                    var restored = UserRefreshToken.Restore(
                        token.Id,
                        token.UserId,
                        token.RefreshToken,
                        token.DeviceInfo,
                        token.IpAddress,
                        token.City,
                        token.TokenStatus,
                        token.ExpiresAt,
                        token.ConsumedAt,
                        token.CreatedAt,
                        token.RevokedAt
                    );

                    Assert.Equal(TransitionState(token), TransitionState(restored));

                    return;
                }
            }

            Assert.Equal(before, TransitionState(token));
            Assert.Empty(token.DomainEvents);
            Assert.Empty(token.AggregateChanges);
        }
    }
}
