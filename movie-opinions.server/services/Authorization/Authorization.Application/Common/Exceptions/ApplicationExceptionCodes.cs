namespace Authorization.Application.Common.Exceptions
{
    /// <summary>
    /// Містить каталог типізованих кодів внутрішніх винятків Application.
    ///
    /// (Contains the catalog of typed internal Application exception codes.)
    /// </summary>
    internal static class ApplicationExceptionCodes
    {
        /// <summary>
        /// Групує коди винятків неконсистентного стану.
        ///
        /// (Groups data inconsistency exception codes.)
        /// </summary>
        public static class ApplicationDataInconsistency
        {
            private static string ErrorPrefix = "APPLICATION.DATA_INCONSISTENCY";

            public static readonly ApplicationExceptionCode EmptyValue =
                new($"{ErrorPrefix}.EMPTY_VALUE");

            public static readonly ApplicationExceptionCode IdentityMismatch =
                new($"{ErrorPrefix}.IDENTITY_MISMATCH");
        }

        /// <summary>
        /// Групує коди винятків неприпустимої операції.
        ///
        /// (Groups invalid operation exception codes.)
        /// </summary>
        public static class ApplicationInvalidOperation
        {
            private static string ErrorPrefix = "APPLICATION.INVALID_OPERATION";

            public static readonly ApplicationExceptionCode ValueAccessOnFailure =
                new($"{ErrorPrefix}.VALUE_ACCESS_ON_FAILURE");

            public static readonly ApplicationExceptionCode UnsupportedValue =
                new($"{ErrorPrefix}.UNSUPPORTED_VALUE");

            public static readonly ApplicationExceptionCode UnexpectedResult =
                new($"{ErrorPrefix}.UNEXPECTED_RESULT");
        }
    }
}
