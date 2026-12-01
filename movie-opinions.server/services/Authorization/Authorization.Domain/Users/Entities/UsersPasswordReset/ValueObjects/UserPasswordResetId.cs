using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Models;

namespace Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects
{
    public sealed class UserPasswordResetId : StronglyTypedId<Guid>
    {
        public override Guid Value { get; }

        private UserPasswordResetId(Guid value)
        {
            Value = value;
        }
        #region Creation
        internal static UserPasswordResetId Create()
        {
            return new UserPasswordResetId(Guid.CreateVersion7());
        }
        #endregion

        #region Restoration
        public static UserPasswordResetId Restore(Guid value)
        {
            if (value == Guid.Empty)
            {
                throw DomainDataInconsistencyException.Empty<UserPasswordResetId>(nameof(value));
            }

            return new(value);
        }
        #endregion

        public static implicit operator Guid(UserPasswordResetId data)
            => data.Value;
    }
}
