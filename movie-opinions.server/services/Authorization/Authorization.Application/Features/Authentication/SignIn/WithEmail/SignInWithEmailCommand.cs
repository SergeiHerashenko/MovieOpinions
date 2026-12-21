using Authorization.Application.Common.Models;
using Authorization.Application.Features.Authentication.SignIn.Response;
using Authorization.Domain.Common.Results;
using MediatR;

namespace Authorization.Application.Features.Authentication.SignIn.WithEmail
{
    /// <summary>
    /// Запит входу користувача за електронною адресою.
    ///
    /// (User sign-in request using an email address.)
    /// </summary>
    public sealed class SignInWithEmailCommand : IRequest<Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>>>
    {
        /// <summary>
        /// Електронна адреса, передана користувачем.
        ///
        /// (The email address supplied by the user.)
        /// </summary>
        public string Email { get; }

        /// <summary>
        /// Пароль у відкритому вигляді.
        ///
        /// (The plaintext password.)
        /// </summary>
        public string Password { get; }

        /// <summary>
        /// Зберігає облікові дані для спроби входу.
        ///
        /// (Stores credentials for the sign-in attempt.)
        /// </summary>
        /// <param name="email">
        /// Електронна адреса, передана користувачем.
        ///
        /// (The email address supplied by the user.)
        /// </param>
        /// <param name="password">
        /// Пароль у відкритому вигляді.
        ///
        /// (The plaintext password.)
        /// </param>
        public SignInWithEmailCommand(string email, string password)
        {
            Email = email;
            Password = password;
        }
    }
}
