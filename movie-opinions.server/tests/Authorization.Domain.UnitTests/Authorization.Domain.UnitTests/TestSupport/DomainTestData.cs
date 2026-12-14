using Authorization.Domain.Common.Models.Interfaces;
using Authorization.Domain.Common.ValueObjects.EmailUser;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Common.ValueObjects.PasswordUser;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.Users.Entities.UsersDeletion;
using Authorization.Domain.Users.Entities.UsersPasswordReset;
using Authorization.Domain.Users.Entities.UsersPendingAction;
using Authorization.Domain.Users.Entities.UsersRefreshToken;
using Authorization.Domain.Users.Entities.UsersRefreshToken.Enums;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.DevicesInfo;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.IpAddresses;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.RefreshTokens;
using Authorization.Domain.Users.Entities.UsersRestriction;
using Authorization.Domain.Users.Entities.UsersRestrictionSession;
using Authorization.Domain.Users.Enums;
using Authorization.Domain.Users.ValueObjects;
using System.Reflection;
using System.Text.Json;

namespace Authorization.Domain.UnitTests.TestSupport
{
    /// <summary>
    /// Створює коректні початкові стани без залежності від годинника або справжнього хешера.
    ///
    /// (Creates valid initial states without depending on a clock or a real password hasher.)
    /// </summary>
    internal static class DomainTestData
    {
        internal static readonly DateTimeOffset Time = new(2026, 12, 14, 12, 0, 0, TimeSpan.Zero);
        internal const string OldPlain = "OldPassword1";
        internal const string NewPlain = "NewPassword2";

        internal static Login Login(string value = "test@example.com") =>
            Domain.Common.ValueObjects.LoginUser.Login.From(Email.Restore(value));

        // Це тестовий контракт callback; криптографію перевіряє окремий шар.
        // This is a test callback contract; cryptography is checked in its own layer.
        internal static Password Password(string plain = OldPlain) =>
            Domain.Common.ValueObjects.PasswordUser.Password.Create(PasswordHash.Create("hash:" + plain));

        internal static bool Verify(PlainPassword plain, PasswordHash hash) => hash.Value == "hash:" + plain.Value;
        internal static PlainPassword Plain(string value = NewPlain) => PlainPassword.Create(value).Value;
        internal static DeviceInfo Device(string browser = "Chrome") =>
            DeviceInfo.Create(DeviceType.Desktop, "Windows 11", browser, "Laptop").Value;
        internal static IpAddress Ip(string value = "192.168.1.1") => IpAddress.Create(value).Value;

        internal static User User(DateTimeOffset? createdAt = null) =>
            Domain.Users.Aggregate.User.Restore(UserId.Create(), createdAt ?? Time, Login(), Password(),
                Role.User, null, null, 0, Array.Empty<UserRestriction>(), Array.Empty<UserRestrictionSession>(),
                Array.Empty<UserRefreshToken>(), null, null, null);

        internal static void Clear(User user)
        {
            user.ClearAggregateChanges();
            user.ClearDomainEvents();
        }

        // Читається лише стан; приватні поля не змінюються й правила домену не обходяться.
        // State is read only; private fields are not changed and domain rules are not bypassed.
        internal static T? Child<T>(User user, string field) where T : class =>
            (T?)typeof(User).GetField(field, BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(user);

        internal static User WithTokens(User user, params DateTimeOffset[] expirations)
        {
            var tokens = expirations.Select(expiration => UserRefreshToken.Restore(
                UserRefreshTokenId.Create(), user.Id, RefreshToken.Create(), Device(), Ip(), null,
                TokenStatus.Active, expiration, null, user.CreatedAt, null)).ToArray();
            return Domain.Users.Aggregate.User.Restore(user.Id, user.CreatedAt, user.Login, user.Password,
                user.Role, user.UpdatedAt ?? user.CreatedAt, user.LastLoginAt, user.FailedPasswordAttempts,
                user.Restrictions, user.RestrictionSessions, tokens, Child<UserPendingAction>(user, "_action"),
                Child<UserDeletion>(user, "_deletion"), Child<UserPasswordReset>(user, "_resetPassword"));
        }

        internal static User Reload(User user) =>
            Domain.Users.Aggregate.User.Restore(user.Id, user.CreatedAt, user.Login, user.Password,
                user.Role, user.UpdatedAt, user.LastLoginAt, user.FailedPasswordAttempts, user.Restrictions,
                user.RestrictionSessions, user.RefreshTokens, Child<UserPendingAction>(user, "_action"),
                Child<UserDeletion>(user, "_deletion"), Child<UserPasswordReset>(user, "_resetPassword"));
    }

    /// <summary>
    /// Зберігає скалярні копії стану та черги, щоб виявити часткові зміни при відмові.
    ///
    /// (Captures scalar state and queues to detect partial mutations on rejection.)
    /// </summary>
    internal sealed class UserSnapshot
    {
        private readonly string _state;
        private readonly IDomainEvent[] _events;
        private readonly IAggregateChange[] _changes;

        internal UserSnapshot(User user)
        {
            _state = Capture(user);
            _events = user.DomainEvents.ToArray();
            _changes = user.AggregateChanges.ToArray();
        }

        internal void AssertUnchanged(User user)
        {
            Assert.Equal(_state, Capture(user));
            Assert.Equal(_events, user.DomainEvents);
            Assert.Equal(_changes, user.AggregateChanges);
        }

        private static string Capture(User user)
        {
            var reset = DomainTestData.Child<UserPasswordReset>(user, "_resetPassword");
            var action = DomainTestData.Child<UserPendingAction>(user, "_action");
            var deletion = DomainTestData.Child<UserDeletion>(user, "_deletion");
            return JsonSerializer.Serialize(new
            {
                Id = user.Id.Value,
                user.CreatedAt,
                user.UpdatedAt,
                user.LastLoginAt,
                user.FailedPasswordAttempts,
                Login = user.Login.Value,
                Password = user.Password.Hash.Value,
                user.Role,
                Tokens = user.RefreshTokens.Select(x => new
                {
                    Id = x.Id.Value,
                    x.TokenStatus,
                    x.CreatedAt,
                    x.ExpiresAt,
                    x.ConsumedAt,
                    x.RevokedAt
                }),
                Restrictions = user.Restrictions.Select(x => new
                {
                    Id = x.Id.Value,
                    x.Status,
                    x.RestrictionType,
                    x.CreatedAt,
                    x.RevokedAt
                }),
                Sessions = user.RestrictionSessions.Select(x => new
                {
                    Id = x.Id.Value,
                    x.TotalBlockedMinutes,
                    Ids = x.ActiveRestrictionIds.Select(id => id.Value).OrderBy(id => id)
                }),
                Reset = reset is null ? null : new
                {
                    Id = reset.Id.Value,
                    reset.Status,
                    reset.CreatedAt,
                    reset.ExpiresAt,
                    reset.ConfirmationTime,
                    reset.CancelledTime,
                    reset.ExpiredAt,
                    Token = reset.PasswordResetFlowToken.Value
                },
                Action = action is null ? null : new
                {
                    Id = action.Id.Value,
                    action.Status,
                    action.CreatedAt,
                    action.ExpiresAt,
                    action.ConfirmationTime,
                    action.CancelledTime,
                    action.ExpiredAt,
                    Token = action.ConfirmationToken.Value
                },
                Deletion = deletion is null ? null : new
                {
                    Id = deletion.Id.Value,
                    deletion.Status,
                    deletion.UpdatedAt,
                    deletion.RestoredAt
                }
            });
        }
    }
}
