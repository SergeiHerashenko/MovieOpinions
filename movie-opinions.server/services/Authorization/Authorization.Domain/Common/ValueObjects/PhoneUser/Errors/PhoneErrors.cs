using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Domain.Common.ValueObjects.PhoneUser.Errors
{
    /// <summary>
    /// Містить фабрики очікуваних доменних помилок,
    /// пов’язаних із повним телефонним номером.
    ///
    /// (Provides factories for expected domain errors
    /// related to a complete telephone number.)
    /// </summary>
    public static class PhoneErrors
    {
        /// <summary>
        /// Створює очікувану помилку для випадку відсутнього або неповного номера
        /// телефону.
        ///
        /// (Creates an expected error for a missing or incomplete phone number.)
        /// </summary>
        /// <typeparam name="TType">
        /// Доменний тип, для якого формується результат або діагностика.
        ///
        /// (The domain type for which the result or diagnostics is created.)
        /// </typeparam>
        /// <returns>
        /// Помилка категорії Validation зі стабільним доменним кодом.
        ///
        /// (An error in the Validation category with a stable domain code.)
        /// </returns>
        public static Error EmptyPhone<TType>()
            => new(
                DomainErrorCodes.Phone.EmptyPhone,
                $"Phone number is empty or incomplete. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку номера телефону, забороненого поточною
        /// політикою.
        ///
        /// (Creates an expected error for a phone number disallowed by the current
        /// policy.)
        /// </summary>
        /// <typeparam name="TType">
        /// Доменний тип, для якого формується результат або діагностика.
        ///
        /// (The domain type for which the result or diagnostics is created.)
        /// </typeparam>
        /// <returns>
        /// Помилка категорії BusinessRule зі стабільним доменним кодом.
        ///
        /// (An error in the BusinessRule category with a stable domain code.)
        /// </returns>
        public static Error NotAllowedPhone<TType>()
            => new(
                DomainErrorCodes.Phone.NotAllowedPhone,
                $"Phone number is not allowed by the current account policy. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.BusinessRule
            );

        /// <summary>
        /// Створює очікувану помилку для випадку невідповідності міжнародного коду й
        /// довжини національної частини вбудованому каталогу.
        ///
        /// (Creates an expected error for a calling-code/national-length combination
        /// unsupported by the embedded catalog.)
        /// </summary>
        /// <typeparam name="TType">
        /// Доменний тип, для якого формується результат або діагностика.
        ///
        /// (The domain type for which the result or diagnostics is created.)
        /// </typeparam>
        /// <param name="reason">
        /// Причина, що використовується відповідною операцією або діагностикою.
        ///
        /// (The reason used by the corresponding operation or diagnostic.)
        /// </param>
        /// <returns>
        /// Помилка категорії Validation зі стабільним доменним кодом.
        ///
        /// (An error in the Validation category with a stable domain code.)
        /// </returns>
        public static Error InvalidNumberingPlan<TType>(string reason)
            => new(
                DomainErrorCodes.Phone.InvalidNumberingPlan,
                "The country calling code and national number length " +
                "do not match a supported phone numbering plan. " +
                $"Reason: '{reason}'. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку номера, який поточний каталог не
        /// класифікує однозначно як мобільний.
        ///
        /// (Creates an expected error for a number that the current catalog does not
        /// classify as unambiguously mobile.)
        /// </summary>
        /// <typeparam name="TType">
        /// Доменний тип, для якого формується результат або діагностика.
        ///
        /// (The domain type for which the result or diagnostics is created.)
        /// </typeparam>
        /// <returns>
        /// Помилка категорії Forbidden зі стабільним доменним кодом.
        ///
        /// (An error in the Forbidden category with a stable domain code.)
        /// </returns>
        public static Error MobileNumberRequired<TType>()
            => new(
                DomainErrorCodes.Phone.MobileNumberRequired,
                "Only unambiguously mobile phone numbers are allowed.",
                ErrorType.Forbidden
            );
    }
}
