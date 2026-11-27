using Authorization.Application.Features.Authentication.SignIn.Response;
using Authorization.Domain.Results;
using MediatR;

namespace Authorization.Application.Features.Authentication.SignIn.WithEmail
{
    /// <summary>
    /// Передає вхідні дані для входу за email.
    ///
    /// (Carries the input for email sign-in.)
    /// </summary>
    public sealed class SignInWithEmailCommand : IRequest<Result<SignInResponse<Guid>>>
    {
        /// <summary>
        /// Email, переданий для входу.
        ///
        /// (The email address supplied for sign-in.)
        /// </summary>
        public string Email { get; }

        /// <summary>
        /// Пароль у відкритому вигляді, переданий для перевірки.
        ///
        /// (The plaintext password supplied for verification.)
        /// </summary>
        public string Password { get; }

        /// <summary>
        /// Зберігає введені email і пароль для подальшої перевірки.
        ///
        /// (Stores the supplied email and password for subsequent verification.)
        /// </summary>
        /// <param name="email">
        /// Введена email-адреса.
        ///
        /// (The supplied email address.)
        /// </param>
        /// <param name="password">
        /// Пароль у відкритому вигляді.
        ///
        /// (The plaintext password.)
        /// </param>
        public SignInWithEmailCommand(
            string email,
            string password)
        {
            Email = email;
            Password = password;
        }
    }
}
