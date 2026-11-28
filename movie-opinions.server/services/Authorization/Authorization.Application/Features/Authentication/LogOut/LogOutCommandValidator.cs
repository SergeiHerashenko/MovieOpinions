using Authorization.Application.Common.Validation;
using Authorization.Domain.Common.Errors;
using FluentValidation;

namespace Authorization.Application.Features.Authentication.LogOut
{
    /// <summary>
    /// Перевіряє наявність refresh-токена в команді виходу.
    ///
    /// (Checks that a refresh token is supplied in the logout command.)
    /// </summary>
    /// <remarks>
    /// Структуру значення перевіряє RefreshToken.Parse в обробнику команди.
    ///
    /// (RefreshToken.Parse validates the value structure in the command handler.)
    /// </remarks>
    public class LogOutCommandValidator : AbstractValidator<LogOutCommand>
    {
        /// <summary>
        /// Додає правило обов’язкового refresh-токена
        /// з доменним кодом помилки порожнього значення.
        ///
        /// (Adds the required-refresh-token rule
        /// with the domain error code for an empty value.)
        /// </summary>
        public LogOutCommandValidator()
        {
            RuleFor(x => x.RefreshToken)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.RefreshToken.Empty);
        }
    }
}
