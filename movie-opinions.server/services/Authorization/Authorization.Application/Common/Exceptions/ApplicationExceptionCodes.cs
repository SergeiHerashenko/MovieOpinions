namespace Authorization.Application.Common.Exceptions
{
    /// <summary>
    /// Містить стабільні рядкові ідентифікатори винятків Application.
    ///
    /// (Contains stable string identifiers for application exceptions.)
    /// </summary>
    internal static class ApplicationExceptionCodes
    {
        /// <summary>
        /// Коди винятків для некоректних внутрішніх даних Application.
        ///
        /// (Exception codes for inconsistent internal application data.)
        /// </summary>
        public static class ApplicationDataInconsistency
        {
            public const string EmptyValue =
                "APPLICATION.DATA_INCONSISTENCY.EMPTY_VALUE";
        }

        /// <summary>
        /// Коди винятків для недопустимих операцій Application.
        ///
        /// (Exception codes for invalid application operations.)
        /// </summary>
        public static class ApplicationInvalidOperation
        {
            public const string ValueAccessOnFailure =
                "APPLICATION.INVALID_OPERATION.VALUE_ACCESS_ON_FAILURE";

            public const string UnsupportedValue =
                "APPLICATION.INVALID_OPERATION.UNSUPPORTED_VALUE";
        }
    }
}
