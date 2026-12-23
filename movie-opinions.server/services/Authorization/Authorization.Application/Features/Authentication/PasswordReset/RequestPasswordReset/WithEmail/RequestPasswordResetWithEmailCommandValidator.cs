using Authorization.Application.Common.Validation;
using Authorization.Domain.Common.Errors;
using FluentValidation;

namespace Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset.WithEmail
{
    /// <summary>
    /// Перевіряє обов'язковість адреси електронної пошти.
    ///
    /// (Checks that the email address is provided.)
    /// </summary>
    /// <remarks>
    /// Повна перевірка значень виконується доменними фабриками в обробнику команди.
    ///
    /// (Full value validation is performed by domain factories in the command handler.)
    /// </remarks>
    public class RequestPasswordResetWithEmailCommandValidator
        : AbstractValidator<RequestPasswordResetWithEmailCommand>
    {
        /// <summary>
        /// Налаштовує правила перевірки обов'язкових полів і відповідні доменні коди помилок.
        ///
        /// (Configures required-field validation rules and the corresponding domain error codes.)
        /// </summary>
        public RequestPasswordResetWithEmailCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.Email.EmptyEmail);
        }
    }
}
