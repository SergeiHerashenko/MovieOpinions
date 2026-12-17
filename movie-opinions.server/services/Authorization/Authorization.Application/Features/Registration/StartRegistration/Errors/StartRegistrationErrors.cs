using Authorization.Application.Common.Errors;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Application.Features.Registration.StartRegistration.Errors
{
    public static class StartRegistrationErrors
    {
        public static Error UserAlreadyExists<TType>()
            => new(
                ApplicationErrorCodes.StartRegistration.UserAlreadyExists,
                "Registration cannot be started because a user with the specified login already exists. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Conflict
            );
    }
}
