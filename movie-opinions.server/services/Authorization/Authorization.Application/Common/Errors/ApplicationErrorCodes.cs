namespace Authorization.Application.Common.Errors
{
    /// <summary>
    /// Містить стабільні типізовані коди очікуваних помилок Application.
    ///
    /// (Contains stable typed codes for expected application errors.)
    /// </summary>
    public static class ApplicationErrorCodes
    {
        /// <summary>
        /// Коди помилок початку реєстрації.
        ///
        /// (Error codes for starting registration.)
        /// </summary>
        public static class StartRegistration
        {
            public static readonly ApplicationErrorCode ConfirmPasswordRequired =
                new("START_REGISTRATION.CONFIRM_PASSWORD_REQUIRED");

            public static readonly ApplicationErrorCode PasswordsDoNotMatch =
                new("START_REGISTRATION.PASSWORDS_DO_NOT_MATCH");

            public static readonly ApplicationErrorCode TermsMustBeAccepted =
                new("START_REGISTRATION.TERMS_MUST_BE_ACCEPTED");

            public static readonly ApplicationErrorCode UserAlreadyExists =
                new("START_REGISTRATION.USER_ALREADY_EXISTS");
        }

        /// <summary>
        /// Коди очікуваних відмов повторного надсилання підтвердження.
        ///
        /// (Expected error codes for resending registration confirmation.)
        /// </summary>
        public static class ResendRegistration
        {
            public static readonly ApplicationErrorCode RegistrationNotFound =
                new("RESEND_REGISTRATION.REGISTRATION_NOT_FOUND");

            public static readonly ApplicationErrorCode RegistrationIsExpired =
                new("RESEND_REGISTRATION.REGISTRATION_IS_EXPIRED");
        }

        /// <summary>
        /// Коди очікуваних відмов підтвердження реєстрації.
        ///
        /// (Expected error codes for registration confirmation.)
        /// </summary>
        public static class ConfirmRegistration
        {
            public static readonly ApplicationErrorCode EmptyVerificationCode =
                new("CONFIRM_REGISTRATION.EMPTY_VARIFICATION_CODE");

            public static readonly ApplicationErrorCode NotFoundToken =
                new("CONFIRM_REGISTRATION.NOT_FOUND_TOKEN");

            public static readonly ApplicationErrorCode RecoveryRequired =
                new("CONFIRM_REGISTRATION.RECOVERY_REQUIRED");
        }

        /// <summary>
        /// Коди помилок координації інтеграційних кроків.
        ///
        /// (Error codes for coordination of integration steps.)
        /// </summary>
        public static class Orchestrator
        {
            public static readonly ApplicationErrorCode CompensationError =
                new("ORCHESTRATOR.COMPENSATION_ERROR");
        }

        /// <summary>
        /// Код відсутнього користувача.
        ///
        /// (The code for a user who was not found.)
        /// </summary>
        public static class User
        {
            public static readonly ApplicationErrorCode NotFoundUser =
                new("USER.NOT_FOUND_ERROR");

            public static readonly ApplicationErrorCode InvalidPassword =
                new("USER.INVALID_PASSWORD");

            public static readonly ApplicationErrorCode CredentialsChanged =
                new("USER.CREDENTALS_CHANGED");
        }

        public static class RefreshToken
        {
            public static readonly ApplicationErrorCode RefreshTokenNotFound =
                new("REFRESH_TOKEN.REFRESH_TOKEN_NOT_FOUND");
        }
    }
}
