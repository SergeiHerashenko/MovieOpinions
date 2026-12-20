using Authorization.Domain.Common.Models;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Users.Enums;

namespace Authorization.Application.Contracts.Profiles
{
    public sealed class DeleteProfileRequest<TId>
    {
        public TId UserId { get; }

        public string Login { get; }

        public Role Role { get; }

        internal DeleteProfileRequest(TId userId, string login, Role role)
        {
            UserId = userId;
            Login = login;
            Role = role;
        }
    }

    public static class DeleteProfileRequest
    {
        public static DeleteProfileRequest<TId> Create<TId>(StronglyTypedId<TId> aggregateId, Login login, Role role)
            => new(aggregateId.Value, login.Value, role);
    }
}
