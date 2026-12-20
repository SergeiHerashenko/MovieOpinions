using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Application.Common.Errors
{
    public static class ApplicationUserErrors
    {
        public static Error UserNotFound<TType>()
            => new(
                ApplicationErrorCodes.User.NotFoundUser,
                $"User was not found while processing '{typeof(TType).Name}'.",
                ErrorType.Forbidden
            );

        public static Error RefreshTokenNotFound<TType>()
            => new(
                ApplicationErrorCodes.RefreshToken.RefreshTokenNotFound,
                $"RefreshToken was not found while processing '{typeof(TType).Name}'.",
                ErrorType.Forbidden
            );

        public static Error InvalidPassword<TType>()
            => new(
                ApplicationErrorCodes.User.InvalidPassword,
                $"Password verification failed while processing '{typeof(TType).Name}'.",
                ErrorType.Forbidden
            );
    }
}
