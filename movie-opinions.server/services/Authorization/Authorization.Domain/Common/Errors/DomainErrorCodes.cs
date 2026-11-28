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
        /// Коди помилок валідації телефонного коду країни.
        ///
        /// (Validation error codes for a telephone country code.)
        /// </summary>
        public static class CountryCode
        {
            public static readonly DomainErrorCode EmptyCountryCode =
                new("COUNTRY_CODE.EMPTY_COUNTRY_CODE");

            public static readonly DomainErrorCode InvalidFormatCountryCode =
                new("COUNTRY_CODE.INVALID_FORMAT_COUNTRY_CODE");

            public static readonly DomainErrorCode TooLongCountryCode =
                new("COUNTRY_CODE.TOO_LONG_COUNTRY_CODE");

            public static readonly DomainErrorCode TooShortCountryCode =
                new("COUNTRY_CODE.TOO_SHORT_COUNTRY_CODE");
        }

        /// <summary>
        /// Коди помилок валідації національної частини телефонного номера.
        ///
        /// (Validation error codes for the national part of a telephone number.)
        /// </summary>
        public static class NationalNumber
        {
            public static readonly DomainErrorCode EmptyNationalNumber =
                new("NATIONAL_NUMBER.EMPTY_NATIONAL_NUMBER");

            public static readonly DomainErrorCode InvalidFormatNationalNumber =
                new("NATIONAL_NUMBER.INVALID_FORMAT_NATIONAL_NUMBER");

            public static readonly DomainErrorCode TooLongNationalNumber =
                new("NATIONAL_NUMBER.TOO_LONG_NATIONAL_NUMBER");

            public static readonly DomainErrorCode TooShortNationalNumber =
                new("NATIONAL_NUMBER.TOO_SHORT_NATIONAL_NUMBER");
        }

        /// <summary>
        /// Коди помилок валідації телефонного номера.
        ///
        /// (Validation error codes for a telephone number.)
        /// </summary>
        public static class Phone
        {
            public static readonly DomainErrorCode EmptyPhone =
                new("PHONE.EMPTY_PHONE");

            public static readonly DomainErrorCode NotAllowedPhone =
                new("PHONE.NOT_ALLOWED_PHONE");

            public static readonly DomainErrorCode InvalidNumberingPlan =
                new("PHONE.INVALID_NUMBERING_PLAN");
        }

        /// <summary>
        /// Коди помилок валідації доменної частини електронної адреси.
        ///
        /// (Validation error codes for the domain part of an email address.)
        /// </summary>
        public static class EmailDomain
        {
            public static readonly DomainErrorCode EmptyDomainPart =
                new("EMAIL_DOMAIN.EMPTY_DOMAIN_PART");

            public static readonly DomainErrorCode NotAllowedDomainPart =
                new("EMAIL_DOMAIN.NOT_ALLOWED_DOMAIN_PART");

            public static readonly DomainErrorCode InvalidFormatEmailDomain =
                new("EMAIL_DOMAIN.INVALID_FORMAT_EMAIL_DOMAIN");

            public static readonly DomainErrorCode TooLongEmailDomain =
                new("EMAIL_DOMAIN.TOO_LONG_EMAIL_DOMAIN");

            public static readonly DomainErrorCode TooShortEmailDomain =
                new("EMAIL_DOMAIN.TOO_SHORT_EMAIL_DOMAIN");
        }

        /// <summary>
        /// Коди помилок валідації локальної частини електронної адреси.
        ///
        /// (Validation error codes for the local part of an email address.)
        /// </summary>
        public static class EmailLocal
        {
            public static readonly DomainErrorCode EmptyEmailLocal =
                new("EMAIL_LOCAL.EMPTY_EMAIL_LOCAL");

            public static readonly DomainErrorCode InvalidFormatEmailLocal =
                new("EMAIL_LOCAL.INVALID_FORMAT_EMAIL_LOCAL");

            public static readonly DomainErrorCode TooLongEmailLocal =
                new("EMAIL_LOCAL.TOO_LONG_EMAIL_LOCAL");

            public static readonly DomainErrorCode TooShortEmailLocal =
                new("EMAIL_LOCAL.TOO_SHORT_EMAIL_LOCAL");
        }

        /// <summary>
        /// Коди помилок валідації електронної адреси.
        ///
        /// (Validation error codes for an email address.)
        /// </summary>
        public static class Email
        {
            public static readonly DomainErrorCode EmptyEmail =
                new("EMAIL.EMPTY_EMAIL");

            public static readonly DomainErrorCode InvalidFormatEmail =
                new("EMAIL.INVALID_FORMAT_EMAIL");

            public static readonly DomainErrorCode TooLongEmail =
                new("EMAIL.TOO_LONG_EMAIL");
        }

        /// <summary>
        /// Коди помилок валідації незахешованого пароля.
        ///
        /// (Validation error codes for a plain password.)
        /// </summary>
        public static class PlainPassword
        {
            public static readonly DomainErrorCode EmptyPlainPassword =
                new("PLAIN_PASSWORD.EMPTY_PLAIN_PASSWORD");

            public static readonly DomainErrorCode MissingLowercaseLetterPlainPassword =
                new("PLAIN_PASSWORD.MISSING_LOWERCASE_LETTER_PLAIN_PASSWORD");

            public static readonly DomainErrorCode MissingUppercaseLetterPlainPassword =
                new("PLAIN_PASSWORD.MISSING_UPPERCASE_LETTER_PLAIN_PASSWORD");

            public static readonly DomainErrorCode MissingNumberPlainPassword =
                new("PLAIN_PASSWORD.MISSING_NUMBER_PLAIN_PASSWORD");

            public static readonly DomainErrorCode TooLongPlainPassword =
                new("PLAIN_PASSWORD.TOO_LONG_PLAIN_PASSWORD");

            public static readonly DomainErrorCode TooShortPlainPassword =
                new("PLAIN_PASSWORD.TOO_SHORT_PLAIN_PASSWORD");
        }

        /// <summary>
        /// Коди помилок валідації токена процесу реєстрації.
        ///
        /// (Validation error codes for a registration flow token.)
        /// </summary>
        public static class RegistrationFlowToken
        {
            public static readonly DomainErrorCode Empty =
                new("REGISTRATION_FLOW_TOKEN.EMPTY");

            public static readonly DomainErrorCode InvalidLength =
                new("REGISTRATION_FLOW_TOKEN.INVALID_LENGTH");

            public static readonly DomainErrorCode InvalidFormat =
                new("REGISTRATION_FLOW_TOKEN.INVALID_FORMAT");
        }

        /// <summary>
        /// Коди помилок видалення та відновлення користувача.
        ///
        /// (Error codes for user deletion and restoration.)
        /// </summary>
        public static class UserDeletion
        {
            public static readonly DomainErrorCode UserNotDeleted =
                new("USER_DELETION.USER_NOT_DELETED");

            public static readonly DomainErrorCode TooLongReason =
                new("USER_DELETION.TOO_LONG_REASON");

            public static readonly DomainErrorCode UserAlreadyRestored =
                new("USER_DELETION.USER_ALREADY_RESTORED");

            public static readonly DomainErrorCode RestorationPeriodExpired =
                new("USER_DELETION.RESTORATION_PERIOD_EXPIRED");

            public static readonly DomainErrorCode UserAlreadyDeleted =
                new("USER_DELETION.USER_ALREADY_DELETED");
        }

        /// <summary>
        /// Коди помилок валідації токена процесу підтвердження.
        ///
        /// (Validation error codes for a confirmation flow token.)
        /// </summary>
        public static class ConfirmationFlowToken
        {
            public static readonly DomainErrorCode Empty =
                new("CONFIRMATION_FLOW_TOKEN.EMPTY");

            public static readonly DomainErrorCode InvalidLength =
                new("CONFIRMATION_FLOW_TOKEN.INVALID_LENGTH");

            public static readonly DomainErrorCode InvalidFormat =
                new("CONFIRMATION_FLOW_TOKEN.INVALID_FORMAT");
        }

        /// <summary>
        /// Коди помилок операцій із відкладеними діями.
        ///
        /// (Error codes for operations on pending actions.)
        /// </summary>
        public static class PendingAction
        {
            public static readonly DomainErrorCode EmptyAction =
                new("PENDING_ACTION.EMPTY_ACTION");

            public static readonly DomainErrorCode NotFoundAction =
                new("PENDING_ACTION.NOT_FOUND_ACTION");

            public static readonly DomainErrorCode InvalidActionType =
                new("PENDING_ACTION.INVALID_ACTION_TYPE");

            public static readonly DomainErrorCode ExpiredAction =
                new("PENDING_ACTION.EXPIRED_ACTION");

            public static readonly DomainErrorCode InvalidConfirmationToken =
                new("PENDING_ACTION.INVALID_CONFIRMATION_TOKEN");

            public static readonly DomainErrorCode NoUpdateNeeded =
                new("PENDING_ACTION.NO_UPDATE_NEEDED");

            public static readonly DomainErrorCode ActionAlreadyExists =
                new("PENDING_ACTION.ACTION_ALREADY_EXISTS");
        }

        /// <summary>
        /// Коди помилок пошуку токена, його строку дії та переходів між статусами.
        ///
        /// (Error codes for token lookup, expiration, and status transitions.)
        /// </summary>
        public static class TokenStatus
        {
            public static readonly DomainErrorCode NotFoundToken =
                new("TOKEN_STATUS.NOT_FOUND_TOKEN");

            public static readonly DomainErrorCode ExpiredToken =
                new("TOKEN_STATUS.EXPIRED_TOKEN");

            public static readonly DomainErrorCode InvalidStatusTransition =
                new("TOKEN_STATUS.INVALID_STATUS_TRANSITION");
        }

        /// <summary>
        /// Коди помилок перетворення вхідного refresh-токена.
        ///
        /// (Error codes for parsing an incoming refresh token.)
        /// </summary>
        public static class RefreshToken
        {
            public static readonly DomainErrorCode Empty =
                new("REFRESH_TOKEN.EMPTY");

            public static readonly DomainErrorCode InvalidParseLength =
                new("REFRESH_TOKEN.INVALID_PERSER_LENGTH");

            public static readonly DomainErrorCode InvalidParseFormat =
                new("REFRESH_TOKEN.INVALID_PERSER_FORMAT");
        }

        /// <summary>
        /// Коди помилок валідації інформації про пристрій.
        ///
        /// (Validation error codes for device information.)
        /// </summary>
        public static class DeviceInfo
        {
            public static readonly DomainErrorCode EmptyOperatingSystem =
                new("DEVICE_INFO.EMPTY_OPERATING_SYSTEM");

            public static readonly DomainErrorCode EmptyBrowser =
                new("DEVICE_INFO.EMPTY_BROWSER");

            public static readonly DomainErrorCode EmptyDeviceModel =
                new("DEVICE_INFO.EMPTY_DEVICE_MODEL");

            public static readonly DomainErrorCode InvalidDeviceType =
                new("DEVICE_INFO.INVALID_DEVICE_TYPE");

            public static readonly DomainErrorCode TooLongOperatingSystem =
                new("DEVICE_INFO.TOO_LONG_OPERATING_SYSTEM");

            public static readonly DomainErrorCode TooLongBrowser =
                new("DEVICE_INFO.TOO_LONG_BROWSER");

            public static readonly DomainErrorCode TooLongDeviceModel =
                new("DEVICE_INFO.TOO_LONG_DEVICE_MODEL");
        }

        /// <summary>
        /// Коди помилок валідації IP-адреси.
        ///
        /// (Validation error codes for an IP address.)
        /// </summary>
        public static class IpAddress
        {
            public static readonly DomainErrorCode Empty =
                new("IP_ADDRESS.EMPTY");

            public static readonly DomainErrorCode InvalidFormat =
                new("IP_ADDRESS.INVALID_FORMAT");
        }

        /// <summary>
        /// Коди помилок валідації та зміни стану обмеження.
        ///
        /// (Error codes for restriction validation and state changes.)
        /// </summary>
        public static class Restriction
        {
            public static readonly DomainErrorCode EmptyNameRestriction =
                new("RESTRICTION.EMPTY_NAME_RESTRICTION");

            public static readonly DomainErrorCode InvalidNumberMinutes =
                new("RESTRICTION.INVALID_NUMBER_MINUTES");

            public static readonly DomainErrorCode AlreadyRevoked =
                new("RESTRICTION.ALREADY_REVOKED");

            public static readonly DomainErrorCode AlreadyCompleted =
                new("RESTRICTION.ALREADY_COMPLETED");
        }

        /// <summary>
        /// Коди помилок роботи з обмеженнями користувача та сесією обмежень.
        ///
        /// (Error codes for user restrictions and restriction sessions.)
        /// </summary>
        public static class RestrictionUser
        {
            public static readonly DomainErrorCode EmptyRestrictionList =
                new("RESTRICTION_USER.EMPTY_RESTRICTION_LIST");

            public static readonly DomainErrorCode DuplicateRestrictionIdentifiers =
                new("RESTRICTION_USER.DUPLICATED_RESTRICTION_IDENTIFIERS");

            public static readonly DomainErrorCode NotFoundSession =
                new("RESTRICTION_USER.NOT_FOUND_SESSION");

            public static readonly DomainErrorCode NotFoundRestriction =
                new("RESTRICTION_USER.NOT_FOUND_RESTRICTION");
        }

        /// <summary>
        /// Коди помилок доступу користувача відповідно до стану облікового запису.
        ///
        /// (Error codes for user access based on account state.)
        /// </summary>
        public static class AccessUser
        {
            public static readonly DomainErrorCode UserDeleted =
                new("ACCESS_USER.USER_DELETED");

            public static readonly DomainErrorCode UserBlocked =
                new("ACCESS_USER.USER_BLOCKED");
        }

        /// <summary>
        /// Коди помилок підтвердження та переходів стану незавершеної реєстрації.
        ///
        /// (Error codes for pending registration confirmation and status transitions.)
        /// </summary>
        public static class PendingRegistration
        {
            public static readonly DomainErrorCode InvalidFlowToken =
                new("PENDING_REGISTRATION.INVALID_FLOW_TOKEN");

            public static readonly DomainErrorCode ExpiredRegistration =
                new("PENDING_REGISTRATION.EXPIRED_REGISTRATION");

            public static readonly DomainErrorCode InvalidStatusTransition =
                new("PENDING_REGISTRATION.INVALID_STATUS_TRANSITION");
        }
    }
}
