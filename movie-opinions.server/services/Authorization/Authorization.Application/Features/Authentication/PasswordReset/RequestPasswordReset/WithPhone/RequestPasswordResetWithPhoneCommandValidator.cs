using Authorization.Application.Common.Validation;
using Authorization.Domain.Common.Errors;
using FluentValidation;

namespace Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset.WithPhone
{
    /// <summary>
    /// Перевіряє обов'язковість коду країни та національного номера телефону.
    ///
    /// (Checks that the phone country code and national number are provided.)
    /// </summary>
    /// <remarks>
    /// Повна перевірка значень виконується доменними фабриками в обробнику команди.
    ///
    /// (Full value validation is performed by domain factories in the command handler.)
    /// </remarks>
    public class RequestPasswordResetWithPhoneCommandValidator
        : AbstractValidator<RequestPasswordResetWithPhoneCommand>
    {
        /// <summary>
        /// Налаштовує правила перевірки обов'язкових полів і відповідні доменні коди помилок.
        ///
        /// (Configures required-field validation rules and the corresponding domain error codes.)
        /// </summary>
        public RequestPasswordResetWithPhoneCommandValidator()
        {
            RuleFor(x => x.CountryCode)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.CountryCode.EmptyCountryCode);

            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                    .WithDomainErrorCode(DomainErrorCodes.NationalNumber.EmptyNationalNumber);
        }
    }
}
