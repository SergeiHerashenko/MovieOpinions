using Authorization.Domain.Common.Results;
using MediatR;

namespace Authorization.Application.Features.Authentication.RefreshTokens
{
    /// <summary>
    /// Представляє запит на оновлення токенів сесії
    /// за значенням переданого refresh-токена.
    ///
    /// (Represents a request to renew session tokens
    /// using a supplied refresh-token value.)
    /// </summary>
    /// <remarks>
    /// Власник сесії визначається за refresh-токеном;
    /// ідентифікатор користувача не передається командою.
    ///
    /// (The session owner is resolved from the refresh token;
    /// the user identifier is not supplied by the command.)
    /// </remarks>
    public class RefreshTokensCommand : IRequest<Result<RefreshTokensResponse<Guid>>>
    {
        /// <summary>
        /// Сире значення refresh-токена для оновлення сесії.
        /// Конфіденційне значення не повинно потрапляти до логів.
        ///
        /// (The raw refresh-token value for session renewal.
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
        public RefreshTokensCommand(string refreshToken)
        {
            RefreshToken = refreshToken;
        }
    }
}
