namespace Authorization.Domain.Common.Errors
{
    /// <summary>
    /// Містить централізований каталог стабільних кодів
    /// очікуваних доменних помилок.
    ///
    /// Коди використовуються для ідентифікації, мапінгу та локалізації
    /// помилок незалежно від їхніх текстових повідомлень.
    ///
    /// (Provides a centralized catalog of stable codes
    /// for expected domain errors.
    ///
    /// The codes are used for error identification, mapping, and localization
    /// independently of their text messages.)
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
        /// Коди помилок валідації локальної частини email-адреси.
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

        /// <summary>
        /// Коди помилок валідації токена процесу підтвердження.
        ///
        /// (Validation error codes for a confirmation flow token.)
        /// </summary>
        public static class ConfirmationFlowToken
        {
            private static string ErrorPrefix = "CONFIRMATION_FLOW_TOKEN";

            public static readonly DomainErrorCode Empty =
                new($"{ErrorPrefix}.EMPTY");

            public static readonly DomainErrorCode InvalidLength =
                new($"{ErrorPrefix}.INVALID_LENGTH");

            public static readonly DomainErrorCode InvalidFormat =
                new($"{ErrorPrefix}.INVALID_FORMAT");

            public static readonly DomainErrorCode ConfirmationTokenMismatch =
                new($"{ErrorPrefix}.CONFIRMATION_TOKEN_MISMATCH");
        }

        /// <summary>
        /// Коди помилок операцій із відкладеними діями.
        ///
        /// (Error codes for operations on pending actions.)
        /// </summary>
        public static class PendingAction
        {
            private static string ErrorPrefix = "PENDING_ACTION";

            public static readonly DomainErrorCode ExpiredAction =
                new($"{ErrorPrefix}.EXPIRED_ACTION");

            public static readonly DomainErrorCode ActionAlreadyExists =
                new($"{ErrorPrefix}.ACTION_ALREADY_EXISTS");

            public static readonly DomainErrorCode NoUpdateNeeded =
                new($"{ErrorPrefix}.NO_UPDATE_NEEDED");

            public static readonly DomainErrorCode EmptyAction =
                new($"{ErrorPrefix}.EMPTY_ACTION");

            public static readonly DomainErrorCode NotFoundAction =
                new($"{ErrorPrefix}.NOT_FOUND_ACTION");

            public static readonly DomainErrorCode InvalidActionType =
                new($"{ErrorPrefix}.INVALID_ACTION_TYPE");
        }

        /// <summary>
        /// Коди помилок валідації інформації про пристрій.
        ///
        /// (Validation error codes for device information.)
        /// </summary>
        public static class DeviceInfo
        {
            private static string ErrorPrefix = "DEVICE_INFO";

            public static readonly DomainErrorCode EmptyOperatingSystem =
                new($"{ErrorPrefix}.EMPTY_OPERATING_SYSTEM");

            public static readonly DomainErrorCode EmptyBrowser =
                new($"{ErrorPrefix}.EMPTY_BROWSER");

            public static readonly DomainErrorCode EmptyDeviceModel =
                new($"{ErrorPrefix}.EMPTY_DEVICE_MODEL");

            public static readonly DomainErrorCode InvalidDeviceType =
                new($"{ErrorPrefix}.INVALID_DEVICE_TYPE");

            public static readonly DomainErrorCode TooLongOperatingSystem =
                new($"{ErrorPrefix}.TOO_LONG_OPERATING_SYSTEM");

            public static readonly DomainErrorCode TooLongBrowser =
                new($"{ErrorPrefix}.TOO_LONG_BROWSER");

            public static readonly DomainErrorCode TooLongDeviceModel =
                new($"{ErrorPrefix}.TOO_LONG_DEVICE_MODEL");
        }

        /// <summary>
        /// Коди помилок валідації IP-адреси.
        ///
        /// (Validation error codes for an IP address.)
        /// </summary>
        public static class IpAddress
        {
            private static string ErrorPrefix = "IP_ADDRESS";

            public static readonly DomainErrorCode Empty =
                new($"{ErrorPrefix}.EMPTY");

            public static readonly DomainErrorCode InvalidFormat =
                new($"{ErrorPrefix}.INVALID_FORMAT");
        }

        /// <summary>
        /// Коди помилок перевірки, пошуку та строку дії refresh-токенів.
        ///
        /// (Error codes for refresh token validation, lookup, and expiration.)
        /// </summary>
        public static class RefreshToken
        {
            private static string ErrorPrefix = "REFRESH_TOKEN";

            public static readonly DomainErrorCode Empty =
                new($"{ErrorPrefix}.EMPTY");

            public static readonly DomainErrorCode InvalidParseLength =
                new($"{ErrorPrefix}.INVALID_PERSER_LENGTH");

            public static readonly DomainErrorCode InvalidParseFormat =
                new($"{ErrorPrefix}.INVALID_PERSER_FORMAT");

            public static readonly DomainErrorCode ExpiredToken =
                new($"{ErrorPrefix}.EXPIRED_TOKEN");

            public static readonly DomainErrorCode NotFoundToken =
                new($"{ErrorPrefix}.NOT_FOUND_TOKEN");

            public static readonly DomainErrorCode UnexpiredToken =
                new($"{ErrorPrefix}.UNEXPIRED_TOKEN");
        }

        /// <summary>
        /// Коди помилок переходів між статусами refresh-токена.
        ///
        /// (Error codes for refresh token status transitions.)
        /// </summary>
        public static class TokenStatus
        {
            private static string ErrorPrefix = "TOKEN_STATUS";

            public static readonly DomainErrorCode InvalidStatusTransition =
                new($"{ErrorPrefix}.INVALID_STATUS_TRANSITION");
        }

        /// <summary>
        /// Коди очікуваних помилок правила обмеження.
        ///
        /// (Expected error codes for the restriction rule.)
        /// </summary>
        public static class RestrictionRule
        {
            private static string ErrorPrefix = "RESTRICTION_RULE";

            public static readonly DomainErrorCode EmptyNameRestriction =
                new($"{ErrorPrefix}.EMPTY_NAME_RESTRICTION");

            public static readonly DomainErrorCode InvalidNumberMinutes =
                new($"{ErrorPrefix}.INVALID_NUMBER_MINUTES");
        }

        /// <summary>
        /// Коди помилок пошуку обмежень і повторюваних ідентифікаторів.
        ///
        /// (Error codes for restriction lookup and duplicate identifiers.)
        /// </summary>
        public static class Restriction
        {
            private static string ErrorPrefix = "RESTRICTION";

            public static readonly DomainErrorCode DuplicateRestrictionIdentifiers =
                new($"{ErrorPrefix}.DUPLICATED_RESTRICTION_IDENTIFIERS");

            public static readonly DomainErrorCode NotFoundRestriction =
                new($"{ErrorPrefix}.NOT_FOUND_RESTRICTION");
        }

        /// <summary>
        /// Коди очікуваних помилок токена скидання пароля.
        ///
        /// (Expected error codes for the password reset token.)
        /// </summary>
        public static class PasswordResetFlowToken
        {
            private static string ErrorPrefix = "PASSWORD_RESET_FLOW_TOKEN";

            public static readonly DomainErrorCode Empty =
                new($"{ErrorPrefix}.EMPTY");

            public static readonly DomainErrorCode InvalidLength =
                new($"{ErrorPrefix}.INVALID_LENGTH");

            public static readonly DomainErrorCode InvalidFormat =
                new($"{ErrorPrefix}.INVALID_FORMAT");

            public static readonly DomainErrorCode ResetTokenMismatch =
                new($"{ErrorPrefix}.RESET_TOKEN_MISMATCH");
        }

        /// <summary>
        /// Коди очікуваних помилок запиту скидання пароля.
        ///
        /// (Expected error codes for the password reset request.)
        /// </summary>
        public static class PasswordReset
        {
            private static string ErrorPrefix = "PASSWORD_RESET";

            public static readonly DomainErrorCode EmptyReset =
                new($"{ErrorPrefix}.EMPTY_RESET");

            public static readonly DomainErrorCode ExpiredReset =
                new($"{ErrorPrefix}.EXPIRED_RESET");

            public static readonly DomainErrorCode ResetAlreadyExists =
                new($"{ErrorPrefix}.RESET_ALREADY_EXISTS");

            public static readonly DomainErrorCode NotFoundReset =
                new($"{ErrorPrefix}.NOT_FOUND_RESET");
        }

        /// <summary>
        /// Коди помилок доступу користувача відповідно до стану облікового запису.
        ///
        /// (Error codes for user access based on account state.)
        /// </summary>
        public static class AccessUser
        {
            private static string ErrorPrefix = "ACCESS_USER";

            public static readonly DomainErrorCode UserDeleted =
                new($"{ErrorPrefix}.USER_DELETED");

            public static readonly DomainErrorCode UserBlocked =
                new($"{ErrorPrefix}.USER_BLOCKED");
        }

        /// <summary>
        /// Коди помилок запитів щодо обмежень користувача.
        ///
        /// (Error codes for requests concerning user restrictions.)
        /// </summary>
        public static class RestrictionUser
        {
            private static string ErrorPrefix = "RESTRICTION_USER";

            public static readonly DomainErrorCode EmptyRestrictionList =
                new($"{ErrorPrefix}.EMPTY_RESTRICTION_LIST");

        }

        /// <summary>
        /// Коди очікуваних помилок сесії обмежень.
        ///
        /// (Expected error codes for the restriction session.)
        /// </summary>
        public static class RestrictionSession
        {
            private static string ErrorPrefix = "RESTRICTION_SESSION";

            public static readonly DomainErrorCode NotFoundSession =
                new($"{ErrorPrefix}.NOT_FOUND_SESSION");
        }

        /// <summary>
        /// Коди очікуваних помилок ідентифікатора запису скидання пароля.
        ///
        /// (Expected error codes for the password reset record identifier.)
        /// </summary>
        public static class UserPasswordResetId
        {
            private static string ErrorPrefix = "USER_PASSWORD_RESET_ID";

            public static readonly DomainErrorCode Empty =
                new($"{ErrorPrefix}.EMPTY");
        }
    }
}
