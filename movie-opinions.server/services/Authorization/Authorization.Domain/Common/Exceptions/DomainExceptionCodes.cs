namespace Authorization.Domain.Common.Exceptions
{
    /// <summary>
    /// Містить стабільні коди доменних винятків
    /// для ідентифікації порушень і внутрішньої діагностики.
    ///
    /// (Contains stable domain-exception codes
    /// for identifying violations and internal diagnostics.)
    /// </summary>
    internal static class DomainExceptionCodes
    {
        /// <summary>
        /// Діагностичні коди винятків неузгодженості доменних даних.
        ///
        /// (Diagnostic codes for domain data inconsistency exceptions.)
        /// </summary>
        public static class DomainDataInconsistency
        {
            private static string ErrorPrefix = "DOMAIN.DATA_INCONSISTENCY";

            public static readonly DomainExceptionCode EmptyValue =
                new($"{ErrorPrefix}.EMPTY_VALUE");

            public static readonly DomainExceptionCode InvalidFormat =
                new($"{ErrorPrefix}.INVALID_FORMAT");

            public static readonly DomainExceptionCode UnsupportedType =
                new($"{ErrorPrefix}.UNSUPPORTED_TYPE");

            public static readonly DomainExceptionCode OutOfRange =
                new($"{ErrorPrefix}.OUT_OF_RANGE");
        }

        /// <summary>
        /// Діагностичні коди винятків некоректного виконання доменних операцій.
        ///
        /// (Diagnostic codes for invalid domain operation exceptions.)
        /// </summary>
        public static class DomainInvalidOperation
        {
            private static string ErrorPrefix = "DOMAIN.INVALID_OPERATION";

            public static readonly DomainExceptionCode ValueAccessOnFailure =
                new($"{ErrorPrefix}.VALUE_ACCESS_ON_FAILURE");

            public static readonly DomainExceptionCode NullCallback =
                new($"{ErrorPrefix}.NULL_CALLBACK");

            public static readonly DomainExceptionCode PreconditionFailed =
                new($"{ErrorPrefix}.PRECONDITION_FAILED");
        }

        /// <summary>
        /// Діагностичні коди винятків порушення доменних інваріантів.
        ///
        /// (Diagnostic codes for domain invariant violation exceptions.)
        /// </summary>
        public static class DomainInvariantViolation
        {
            private static string ErrorPrefix = "DOMAIN.INVARIANT_VIOLATION";

            public static readonly DomainExceptionCode InvalidState =
                new($"{ErrorPrefix}.INVALID_STATE");
        }
    }
}
