using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Application.Common.Errors
{
    /// <summary>
    /// Формує типізовані діагностичні помилки користувача та його сесій.
    ///
    /// (Builds typed diagnostic errors for a user and their sessions.)
    /// </summary>
    /// <remarks>
    /// Повідомлення призначені для внутрішньої діагностики.
    ///
    /// (Messages are intended for internal diagnostics.)
    /// </remarks>
    public static class ApplicationUserErrors
    {
        /// <summary>
        /// Формує помилку відсутнього користувача.
        ///
        /// (Builds a missing-user error.)
        /// </summary>
        /// <typeparam name="TType">
        /// Тип, у контексті якого виникла помилка.
        ///
        /// (The type in whose context the error occurred.)
        /// </typeparam>
        /// <returns>
        /// Діагностична помилка прикладного шару.
        ///
        /// (The application-layer diagnostic error.)
        /// </returns>
        public static Error UserNotFound<TType>()
            => new(
                ApplicationErrorCodes.User.NotFoundUser,
                $"User was not found while processing '{typeof(TType).Name}'.",
                ErrorType.Forbidden
            );

        /// <summary>
        /// Формує помилку відсутнього refresh-токена.
        ///
        /// (Builds a missing refresh-token error.)
        /// </summary>
        /// <typeparam name="TType">
        /// Тип, у контексті якого виникла помилка.
        ///
        /// (The type in whose context the error occurred.)
        /// </typeparam>
        /// <returns>
        /// Діагностична помилка прикладного шару.
        ///
        /// (The application-layer diagnostic error.)
        /// </returns>
        public static Error RefreshTokenNotFound<TType>()
            => new(
                ApplicationErrorCodes.RefreshToken.RefreshTokenNotFound,
                $"RefreshToken was not found while processing '{typeof(TType).Name}'.",
                ErrorType.Forbidden
            );

        /// <summary>
        /// Формує помилку невідповідності пароля.
        ///
        /// (Builds a password-mismatch error.)
        /// </summary>
        /// <typeparam name="TType">
        /// Тип, у контексті якого виникла помилка.
        ///
        /// (The type in whose context the error occurred.)
        /// </typeparam>
        /// <returns>
        /// Діагностична помилка прикладного шару.
        ///
        /// (The application-layer diagnostic error.)
        /// </returns>
        public static Error InvalidPassword<TType>()
            => new(
                ApplicationErrorCodes.User.InvalidPassword,
                $"Password verification failed while processing '{typeof(TType).Name}'.",
                ErrorType.Forbidden
            );
    }
}
