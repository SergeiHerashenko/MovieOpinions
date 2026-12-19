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
    }
}
