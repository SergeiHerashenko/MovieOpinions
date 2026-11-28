using Authorization.Domain.Results;
using MediatR;

namespace Authorization.Application.Features.Authentication.LogOut
{
    /// <summary>
    /// Запитує вихід поточного користувача
    /// із сесії, визначеної переданим refresh-токеном.
    ///
    /// (Requests logout of the current user
    /// from the session identified by the supplied refresh token.)
    /// </summary>
    public sealed class LogOutCommand : IRequest<Result>
    {
        /// <summary>
        /// Вхідне секретне значення refresh-токена сесії.
        ///
        /// (The incoming secret refresh-token value for the session.)
        /// </summary>
        public string RefreshToken { get; }

        /// <summary>
        /// Створює команду виходу з переданим значенням refresh-токена.
        ///
        /// (Creates a logout command with the supplied refresh-token value.)
        /// </summary>
        /// <param name="refreshToken">
        /// Refresh-токен сесії, яку потрібно завершити.
        ///
        /// (The refresh token of the session to terminate.)
        /// </param>
        public LogOutCommand(string refreshToken)
        {
            RefreshToken = refreshToken;
        }
    }
}
