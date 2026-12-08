namespace Authorization.Domain.Common.Errors
{
    /// <summary>
    /// Містить централізований каталог стабільних машинозчитуваних
    /// кодів очікуваних доменних помилок.
    ///
    /// Коди використовуються для ідентифікації, мапінгу та локалізації
    /// помилок незалежно від їхнього текстового повідомлення.
    ///
    /// (Provides a centralized catalog of stable machine-readable codes
    /// for expected domain errors.
    ///
    /// The codes are used for error identification, mapping, and localization
    /// independently of their human-readable messages.)
    /// </summary>
    /// <remarks>
    /// Після використання коду в API-контрактах, логах або клієнтських
    /// застосунках його значення слід вважати стабільним.
    ///
    /// (Once a code is used in API contracts, logs, or client applications,
    /// its value should be treated as stable.)
    /// </remarks>
    public static class DomainErrorCodes
    {
        /// <summary>
        /// Коди помилок валідації локальної частини електронної адреси.
        ///
        /// (Validation error codes for the local part of an email address.)
        /// </summary>
        public static class EmailLocal
        {
            private static string ErrorPrefix = "EMAIL_LOCAL";

            public static readonly DomainErrorCode EmptyEmailLocal =
                new($"{ErrorPrefix}.EMPTY_EMAIL_LOCAL");

            public static readonly DomainErrorCode InvalidFormatEmailLocal =
                new($"{ErrorPrefix}.INVALID_FORMAT_EMAIL_LOCAL");

            public static readonly DomainErrorCode TooLongEmailLocal =
                new($"{ErrorPrefix}.TOO_LONG_EMAIL_LOCAL");

            public static readonly DomainErrorCode TooShortEmailLocal =
                new($"{ErrorPrefix}.TOO_SHORT_EMAIL_LOCAL");
        }

        /// <summary>
        /// Коди помилок валідації доменної частини електронної адреси.
        ///
        /// (Validation error codes for the domain part of an email address.)
        /// </summary>
        public static class EmailDomain
        {
            private static string ErrorPrefix = "EMAIL_DOMAIN";

            public static readonly DomainErrorCode EmptyDomainPart =
                new($"{ErrorPrefix}.EMPTY_DOMAIN_PART");

            public static readonly DomainErrorCode NotAllowedDomainPart =
                new($"{ErrorPrefix}.NOT_ALLOWED_DOMAIN_PART");

            public static readonly DomainErrorCode InvalidFormatEmailDomain =
                new($"{ErrorPrefix}.INVALID_FORMAT_EMAIL_DOMAIN");

            public static readonly DomainErrorCode TooLongEmailDomain =
                new($"{ErrorPrefix}.TOO_LONG_EMAIL_DOMAIN");

            public static readonly DomainErrorCode TooShortEmailDomain =
                new($"{ErrorPrefix}.TOO_SHORT_EMAIL_DOMAIN");
        }

        /// <summary>
        /// Коди помилок валідації електронної адреси.
        ///
        /// (Validation error codes for an email address.)
        /// </summary>
        public static class Email
        {
            private static string ErrorPrefix = "EMAIL";

            public static readonly DomainErrorCode EmptyEmail =
                new($"{ErrorPrefix}.EMPTY_EMAIL");

            public static readonly DomainErrorCode InvalidFormatEmail =
                new($"{ErrorPrefix}.INVALID_FORMAT_EMAIL");

            public static readonly DomainErrorCode TooLongEmail =
                new($"{ErrorPrefix}.TOO_LONG_EMAIL");
        }

        /// <summary>
        /// Коди помилок валідації телефонного коду країни.
        ///
        /// (Validation error codes for a telephone country code.)
        /// </summary>
        public static class CountryCode
        {
            private static string ErrorPrefix = "COUNTRY_CODE";

            public static readonly DomainErrorCode EmptyCountryCode =
                new($"{ErrorPrefix}.EMPTY_COUNTRY_CODE");

            public static readonly DomainErrorCode InvalidFormatCountryCode =
                new($"{ErrorPrefix}.INVALID_FORMAT_COUNTRY_CODE");

            public static readonly DomainErrorCode TooLongCountryCode =
                new($"{ErrorPrefix}.TOO_LONG_COUNTRY_CODE");

            public static readonly DomainErrorCode TooShortCountryCode =
                new($"{ErrorPrefix}.TOO_SHORT_COUNTRY_CODE");
        }

        /// <summary>
        /// Коди помилок валідації національної частини телефонного номера.
        ///
        /// (Validation error codes for the national part of a telephone number.)
        /// </summary>
        public static class NationalNumber
        {
            private static string ErrorPrefix = "NATIONAL_NUMBER";

            public static readonly DomainErrorCode EmptyNationalNumber =
                new($"{ErrorPrefix}.EMPTY_NATIONAL_NUMBER");

            public static readonly DomainErrorCode InvalidFormatNationalNumber =
                new($"{ErrorPrefix}.INVALID_FORMAT_NATIONAL_NUMBER");

            public static readonly DomainErrorCode TooLongNationalNumber =
                new($"{ErrorPrefix}.TOO_LONG_NATIONAL_NUMBER");

            public static readonly DomainErrorCode TooShortNationalNumber =
                new($"{ErrorPrefix}.TOO_SHORT_NATIONAL_NUMBER");
        }

        /// <summary>
        /// Коди помилок валідації телефонного номера.
        ///
        /// (Validation error codes for a telephone number.)
        /// </summary>
        public static class Phone
        {
            private static string ErrorPrefix = "PHONE";

            public static readonly DomainErrorCode EmptyPhone =
                new($"{ErrorPrefix}.EMPTY_PHONE");

            public static readonly DomainErrorCode NotAllowedPhone =
                new($"{ErrorPrefix}.NOT_ALLOWED_PHONE");

            public static readonly DomainErrorCode InvalidNumberingPlan =
                new($"{ErrorPrefix}.INVALID_NUMBERING_PLAN");

            public static readonly DomainErrorCode MobileNumberRequired =
                new($"{ErrorPrefix}.MOBILE_NUMBER_REQUIRED");
        }

        /// <summary>
        /// Коди помилок валідації незахешованого пароля.
        ///
        /// (Validation error codes for a plain password.)
        /// </summary>
        public static class PlainPassword
        {
            private static string ErrorPrefix = "PLAIN_PASSWORD";

            public static readonly DomainErrorCode EmptyPlainPassword =
                new($"{ErrorPrefix}.EMPTY_PLAIN_PASSWORD");

            public static readonly DomainErrorCode MissingLowercaseLetterPlainPassword =
                new($"{ErrorPrefix}.MISSING_LOWERCASE_LETTER_PLAIN_PASSWORD");

            public static readonly DomainErrorCode MissingUppercaseLetterPlainPassword =
                new($"{ErrorPrefix}.MISSING_UPPERCASE_LETTER_PLAIN_PASSWORD");

            public static readonly DomainErrorCode MissingNumberPlainPassword =
                new($"{ErrorPrefix}.MISSING_NUMBER_PLAIN_PASSWORD");

            public static readonly DomainErrorCode TooLongPlainPassword =
                new($"{ErrorPrefix}.TOO_LONG_PLAIN_PASSWORD");

            public static readonly DomainErrorCode TooShortPlainPassword =
                new($"{ErrorPrefix}.TOO_SHORT_PLAIN_PASSWORD");
        }

        /// <summary>
        /// Коди помилок валідації токена процесу реєстрації.
        ///
        /// (Validation error codes for a registration flow token.)
        /// </summary>
        public static class RegistrationFlowToken
        {
            private static string ErrorPrefix = "REGISTRATION_FLOW_TOKEN";

            public static readonly DomainErrorCode Empty =
                new($"{ErrorPrefix}.EMPTY");

            public static readonly DomainErrorCode InvalidLength =
                new($"{ErrorPrefix}.INVALID_LENGTH");

            public static readonly DomainErrorCode InvalidFormat =
                new($"{ErrorPrefix}.INVALID_FORMAT");
        }

        /// <summary>
        /// Коди помилок підтвердження та переходів стану незавершеної реєстрації.
        ///
        /// (Error codes for pending registration confirmation and status transitions.)
        /// </summary>
        public static class PendingRegistration
        {
            private static string ErrorPrefix = "PENDING_REGISTRATION";

            public static readonly DomainErrorCode InvalidFlowToken =
                new($"{ErrorPrefix}.INVALID_FLOW_TOKEN");

            public static readonly DomainErrorCode ExpiredRegistration =
                new($"{ErrorPrefix}.EXPIRED_REGISTRATION");

            public static readonly DomainErrorCode InvalidStatusTransition =
                new($"{ErrorPrefix}.INVALID_STATUS_TRANSITION");

            public static readonly DomainErrorCode RegistrationNotExpired =
                new($"{ErrorPrefix}.REGISTRATION_NOT_EXPIRED");
        }

        /// <summary>
        /// Містить коди доменних помилок валідації
        /// причини видалення користувача.
        ///
        /// (Contains domain error codes for validating
        /// a user deletion reason.)
        /// </summary>
        public static class DeletionReason
        {
            private static string ErrorPrefix = "DELETION_REASON";

            public static readonly DomainErrorCode TooLongReason =
                new($"{ErrorPrefix}.TOO_LONG_REASON");
        }

        /// <summary>
        /// Коди помилок видалення та відновлення користувача.
        ///
        /// (Error codes for user deletion and restoration.)
        /// </summary>
        public static class UserDeletion
        {
            private static string ErrorPrefix = "USER_DELETION";

            public static readonly DomainErrorCode UserNotDeleted =
                new($"{ErrorPrefix}.USER_NOT_DELETED");

            public static readonly DomainErrorCode UserAlreadyRestored =
                new($"{ErrorPrefix}.USER_ALREADY_RESTORED");

            public static readonly DomainErrorCode RestorationPeriodExpired =
                new($"{ErrorPrefix}.RESTORATION_PERIOD_EXPIRED");

            public static readonly DomainErrorCode UserAlreadyDeleted =
                new($"{ErrorPrefix}.USER_ALREADY_DELETED");

            public static readonly DomainErrorCode CannotPermanentlyDeleted =
                new($"{ErrorPrefix}.CANNOT_PERMANENTLY_DELETED");

            public static readonly DomainErrorCode AlreadyPermanentlyDeleted =
                new($"{ErrorPrefix}.ALREADY_PERMANENTLYDELETED");
        }
    }
}
