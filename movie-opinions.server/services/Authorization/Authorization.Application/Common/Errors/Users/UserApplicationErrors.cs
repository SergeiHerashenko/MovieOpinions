using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Application.Common.Errors.Users
{
    /// <summary>
    /// Створює спільні прикладні помилки пошуку користувача та перевірки пароля.
    ///
    /// (Creates shared application errors for user lookup and password verification.)
    /// </summary>
    /// <remarks>
    /// Тексти містять внутрішню діагностику без введених облікових даних.
    ///
    /// (Messages contain internal diagnostics without the supplied credentials.)
    /// </remarks>
    public static class UserApplicationErrors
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
