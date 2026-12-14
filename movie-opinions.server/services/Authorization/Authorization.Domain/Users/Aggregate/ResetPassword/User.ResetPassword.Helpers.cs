using Authorization.Domain.Users.Entities.UsersPasswordReset;

namespace Authorization.Domain.Users.Aggregate
{
    public partial class User
    {
        /// <summary>
        /// Встановлює посилання на поточний запит скидання пароля; перевірки й запис змін
        /// виконує зовнішній сценарій.
        ///
        /// (Sets the current password reset reference; the enclosing operation performs
        /// validation and change recording.)
        /// </summary>
        /// <param name="paswwordReset">
        /// Поточний запит скидання пароля.
        ///
        /// (The current password reset request.)
        /// </param>
        private void SetResetPassword(UserPasswordReset paswwordReset)
        {
            _resetPassword = paswwordReset;
        }
    }
}
