using Authorization.Application.Common.Errors;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Application.Features.Registration.ResendRegistrationConfirmation.Errors
{
    public static class ResendRegistrationConfirmationErrors
    {
        public static Error RegistrationNotFound<TType>()
            => new(
                ApplicationErrorCodes.ResendRegistration.RegistrationNotFound,
                "Pending registration was not found for the supplied flow token. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.NotFound
            );

        public static Error RegistrationIsExpired<TType>()
            => new(
                ApplicationErrorCodes.ResendRegistration.RegistrationIsExpired,
                "Pending registration has expired. Confirmation cannot be resent. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Forbidden
            );
    }
}
