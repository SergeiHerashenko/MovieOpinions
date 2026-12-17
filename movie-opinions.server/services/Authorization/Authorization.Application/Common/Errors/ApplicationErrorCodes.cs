namespace Authorization.Application.Common.Errors
{
    public static class ApplicationErrorCodes
    {
        public static class StartRegistration
        {
            private static string ErrorPrefix = "START_REGISTRATION";

            public static readonly ApplicationErrorCode UserAlreadyExists =
                new($"{ErrorPrefix}.USER_ALREADY_EXISTS");
        }
    }
}
