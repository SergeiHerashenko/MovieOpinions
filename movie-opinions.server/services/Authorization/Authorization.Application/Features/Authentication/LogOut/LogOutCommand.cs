using Authorization.Domain.Common.Results;
using MediatR;

namespace Authorization.Application.Features.Authentication.LogOut
{
    /// <summary>
    /// Запит на завершення сесії за refresh-токеном поточного
    /// автентифікованого користувача.
    ///
    /// (Requests termination of a session identified by the current
    /// authenticated user’s refresh token.)
    /// </summary>
    /// <remarks>
    /// Команда не повертає даних сесії. Ідентифікатор користувача
    /// визначається з контексту запиту, а не передається командою.
    ///
    /// (The command returns no session data. The user identifier is
    /// resolved from the request context rather than supplied by the command.)
    /// </remarks>
    public sealed class LogOutCommand : IRequest<Result>
    {
        /// <summary>
        /// Сире значення refresh-токена сесії, яку потрібно завершити.
        /// Конфіденційне значення не повинно потрапляти до логів.
        ///
        /// (The raw refresh-token value identifying the session to terminate.
        /// This confidential value must not be logged.)
        /// </summary>
        public string RefreshToken { get; }

        /// <summary>
        /// Зберігає передане значення токена для подальшої валідації.
        ///
        /// (Stores the supplied token value for subsequent validation.)
        /// </summary>
        /// <param name="refreshToken">
        /// Сире значення refresh-токена.
        ///
        /// (The raw refresh-token value.)
        /// </param>
        public LogOutCommand(string refreshToken)
        {
            RefreshToken = refreshToken;
        }
    }
}
