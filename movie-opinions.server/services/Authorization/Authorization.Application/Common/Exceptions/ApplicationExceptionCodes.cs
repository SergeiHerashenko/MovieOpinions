namespace Authorization.Application.Common.Exceptions
{
    internal static class ApplicationExceptionCodes
    {
        public static class ApplicationDataInconsistency
        {
            private static string ErrorPrefix = "APPLICATION.DATA_INCONSISTENCY";

            public static readonly ApplicationExceptionCode EmptyValue =
                new($"{ErrorPrefix}.EMPTY_VALUE");
        }
    }
}
