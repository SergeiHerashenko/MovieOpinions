using Authorization.Domain.Users.Entities.UsersPasswordReset;

namespace Authorization.Domain.Users.Aggregate
{
    public partial class User
    {
        private void SetResetPassword(UserPasswordReset paswwordReset)
        {
            _resetPassword = paswwordReset;
        }
    }
}
