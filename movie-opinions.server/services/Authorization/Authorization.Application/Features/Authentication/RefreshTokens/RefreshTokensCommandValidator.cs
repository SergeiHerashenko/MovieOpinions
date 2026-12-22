using Authorization.Application.Common.Validation;
using Authorization.Domain.Common.Errors;
using FluentValidation;

namespace Authorization.Application.Features.Authentication.RefreshTokens
{
    /// <summary>
    /// Перевіряє обов'язкові вхідні дані команди оновлення токенів.
    ///
    /// (Validates the required input of the token renewal command.)
    /// </summary>
    /// <remarks>
    /// Перевіряє непорожність токена; його структуру
    /// перевіряє доменний RefreshToken.Parse в обробнику.
    ///
    /// (Checks that the token is not empty; its structure
    /// is validated by the domain RefreshToken.Parse in the handler.)
    /// </remarks>
    public class RefreshTokensCommandValidator : AbstractValidator<RefreshTokensCommand>
    {
        /// <summary>
        /// Налаштовує перевірку refresh-токена з типізованим
        /// доменним кодом помилки для порожнього значення.
        ///
        /// (Configures refresh-token validation with a typed
        /// domain error code for an empty value.)
        /// </summary>
        public RefreshTokensCommandValidator()
        {
            RuleFor(x => x.RefreshToken)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.RefreshToken.Empty);
        }
    }
}
