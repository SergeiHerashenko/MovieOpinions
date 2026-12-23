using Authorization.Domain.Common.Results;
using MediatR;

namespace Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset.WithEmail
{
    /// <summary>
    /// Представляє команду початку відновлення пароля за електронною поштою.
    ///
    /// (Represents a command to initiate password reset by email address.)
    /// </summary>
    public class RequestPasswordResetWithEmailCommand : IRequest<Result<RequestPasswordResetResponse>>
    {
        /// <summary>
        /// Вхідна адреса електронної пошти для пошуку користувача.
        ///
        /// (The supplied email address used to look up the user.)
        /// </summary>
        public string Email { get; }

        /// <summary>
        /// Ініціалізує команду початку відновлення пароля.
        ///
        /// (Initializes the password reset initiation command.)
        /// </summary>
        /// <param name="email">
        /// Вхідна адреса електронної пошти.
        ///
        /// (The supplied email address.)
        /// </param>
        public RequestPasswordResetWithEmailCommand(string email)
        {
            Email = email;
        }
    }
}
