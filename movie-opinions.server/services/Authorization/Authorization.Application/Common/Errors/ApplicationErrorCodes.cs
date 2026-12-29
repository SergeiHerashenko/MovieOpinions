namespace Authorization.Application.Common.Errors
{
    /// <summary>
    /// Містить каталог типізованих кодів очікуваних помилок прикладного шару.
    ///
    /// (Contains the catalog of typed expected application-layer error codes.)
    /// </summary>
    public static class ApplicationErrorCodes
    {
        /// <summary>
        /// Групує коди прикладних помилок початку реєстрації.
        ///
        /// (Groups application error codes for registration start.)
        /// </summary>
        public static class StartRegistration
        {
            private static string ErrorPrefix = "START_REGISTRATION";

            public static readonly ApplicationErrorCode UserAlreadyExists =
                new($"{ErrorPrefix}.USER_ALREADY_EXISTS");

            public static readonly ApplicationErrorCode ConfirmPasswordRequired =
                new("START_REGISTRATION.CONFIRM_PASSWORD_REQUIRED");

            public static readonly ApplicationErrorCode PasswordsDoNotMatch =
                new("START_REGISTRATION.PASSWORDS_DO_NOT_MATCH");

            public static readonly ApplicationErrorCode TermsMustBeAccepted =
                new("START_REGISTRATION.TERMS_MUST_BE_ACCEPTED");
        }

        /// <summary>
        /// Групує коди прикладних помилок повторного надсилання підтвердження реєстрації.
        ///
        /// (Groups application error codes for resending registration confirmation.)
        /// </summary>
        public static class ResendRegistration
        {
            private static string ErrorPrefix = "RESEND_REGISTRATION";

            public static readonly ApplicationErrorCode RegistrationNotFound =
                new($"{ErrorPrefix}.REGISTRATION_NOT_FOUND");

            public static readonly ApplicationErrorCode RegistrationIsExpired =
                new($"{ErrorPrefix}.REGISTRATION_IS_EXPIRED");
        }

        /// <summary>
        /// Групує коди прикладних помилок підтвердження реєстрації.
        ///
        /// (Groups application error codes for registration confirmation.)
        /// </summary>
        public static class ConfirmRegistration
        {
            private static string ErrorPrefix = "CONFIRM_REGISTRATION";

            public static readonly ApplicationErrorCode EmptyVerificationCode =
                new($"{ErrorPrefix}.EMPTY_VERIFICATION_CODE");

            public static readonly ApplicationErrorCode NotFoundToken =
                new($"{ErrorPrefix}.NOT_FOUND_TOKEN");

            public static readonly ApplicationErrorCode RecoveryRequired =
                new($"{ErrorPrefix}.RECOVERY_REQUIRED");
        }

        /// <summary>
        /// Групує коди прикладних помилок виконання та компенсації зовнішніх інтеграцій.
        ///
        /// (Groups application error codes for external integration execution and compensation.)
        /// </summary>
        public static class Orchestrator
        {
            private static string ErrorPrefix = "ORCHESTRATOR";

            public static readonly ApplicationErrorCode CompensationError =
                new($"{ErrorPrefix}.COMPENSATION_ERROR");

            public static readonly ApplicationErrorCode IntegrationOutcomeUnknown =
                new($"{ErrorPrefix}.INTEGRATION_OUTCOME_UNKNOWN");
        }

        /// <summary>
        /// Групує коди прикладних помилок користувача.
        ///
        /// (Groups application-level user error codes.)
        /// </summary>
        public static class User
        {
            private static string ErrorPrefix = "USER";

            public static readonly ApplicationErrorCode NotFoundUser =
                new($"{ErrorPrefix}.NOT_FOUND_ERROR");

            public static readonly ApplicationErrorCode InvalidPassword =
                new($"{ErrorPrefix}.INVALID_PASSWORD");
        }

        /// <summary>
        /// Групує коди прикладних помилок refresh-токенів.
        ///
        /// (Groups application-level refresh-token error codes.)
        /// </summary>
        public static class RefreshToken
        {
            private static string ErrorPrefix = "REFRESH_TOKEN";

            public static readonly ApplicationErrorCode RefreshTokenNotFound =
                new($"{ErrorPrefix}.REFRESH_TOKEN_NOT_FOUND");
        }

        /// <summary>
        /// Групує коди прикладних помилок повторного надсилання сповіщення для відновлення пароля.
        ///
        /// (Groups application-level error codes for resending a password reset notification.)
        /// </summary>
        public static class ResendPasswordReset
        {
            private static string ErrorPrefix = "RESEND_PASSWORD_RESET";

            public static readonly ApplicationErrorCode PasswordResetNotFound =
                new($"{ErrorPrefix}.PASSWORD_RESET_NOT_FOUND");

            public static readonly ApplicationErrorCode PasswordResetIsExpired =
                new($"{ErrorPrefix}.PASSWORD_RESET_IS_EXPIRED");
        }

        /// <summary>
        /// Групує коди прикладних помилок підтвердження запиту на відновлення пароля.
        ///
        /// (Groups application error codes for password reset request confirmation.)
        /// </summary>
        public static class ConfirmResetPassword
        {
            private static string ErrorPrefix = "CONFIRM_RESET_PASSWORD";

            public static readonly ApplicationErrorCode EmptyVerificationCode =
                new($"{ErrorPrefix}.EMPTY_VERIFICATION_CODE");
        }

        /// <summary>
        /// Групує коди прикладних помилок завершення відновлення пароля.
        ///
        /// (Groups application error codes for password reset completion.)
        /// </summary>
        public static class CompletePasswordReset
        {
            private static string ErrorPrefix = "COMPLETE_PASSWORD_RESET";

            public static readonly ApplicationErrorCode ConfirmPasswordRequired =
                new($"{ErrorPrefix}.CONFIRM_PASSWORD_REQUIRED");

            public static readonly ApplicationErrorCode PasswordsDoNotMatch =
                new($"{ErrorPrefix}.PASSWORDS_DO_NOT_MATCH");
        }
    }
}
