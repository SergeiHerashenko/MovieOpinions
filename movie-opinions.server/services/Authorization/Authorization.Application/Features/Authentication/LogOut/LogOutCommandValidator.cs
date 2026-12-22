using Authorization.Application.Common.Validation;
using Authorization.Domain.Common.Errors;
using FluentValidation;

namespace Authorization.Application.Features.Authentication.LogOut
{
    /// <summary>
    /// Перевіряє обов’язкові вхідні дані команди завершення сесії.
    ///
    /// (Validates the required input of the session termination command.)
    /// </summary>
    /// <remarks>
    /// Перевіряє непорожність токена. Його структура перевіряється
    /// доменним RefreshToken.Parse в обробнику команди.
    ///
    /// (Checks that the token is not empty. Its structure is validated
    /// by the domain RefreshToken.Parse in the command handler.)
    /// </remarks>
    public class LogOutCommandValidator : AbstractValidator<LogOutCommand>
    {
        /// <summary>
        /// Налаштовує перевірку refresh-токена з типізованим доменним
        /// кодом помилки для порожнього значення.
        ///
        /// (Configures refresh-token validation with a typed domain error
        /// code for an empty value.)
        /// </summary>
        public LogOutCommandValidator()
        {
            RuleFor(x => x.RefreshToken)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.RefreshToken.Empty);
        }
    }
}
