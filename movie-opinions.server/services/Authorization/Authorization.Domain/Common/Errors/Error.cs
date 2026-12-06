using Authorization.Domain.Common.Errors.Enums;
using Authorization.Domain.Common.Errors.Interfaces;
using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Guard;

namespace Authorization.Domain.Common.Errors
{
    /// <summary>
    /// Описує очікувану помилку виконання доменної або прикладної операції.
    /// Використовується всередині Result і не є винятком.
    ///
    /// (Describes an expected failure of a domain or application operation.
    /// Used within Result and does not represent an exception.)
    /// </summary>
    public sealed class Error
    {
        #region Properties
        /// <summary>
        /// Типізований код, рядкове значення якого доступне через Code.
        ///
        /// (The typed code whose string value is exposed through Code.)
        /// </summary>
        private readonly IErrorCode _code;

        /// <summary>
        /// Рядкове значення стабільного коду помилки.
        /// Використовується для мапінгу, локалізації та формування відповіді.
        ///
        /// (The string value of the stable error code.
        /// Used for mapping, localization, and response construction.)
        /// </summary>
        public string Code => _code.Value;

        /// <summary>
        /// Внутрішній нелокалізований опис помилки.
        /// Не повинен безпосередньо повертатися користувачеві.
        ///
        /// (Internal non-localized error description.
        /// Must not be returned directly to the client.)
        /// </summary>
        public string Message { get; }

        /// <summary>
        /// Семантична категорія очікуваної помилки.
        ///
        /// (Semantic category of the expected error.)
        /// </summary>
        public ErrorType ErrorType { get; }
        #endregion

        /// <summary>
        /// Створює опис очікуваної помилки з типізованим кодом,
        /// внутрішнім повідомленням і категорією.
        ///
        /// (Creates an expected error description with a typed code,
        /// an internal message, and a category.)
        /// </summary>
        /// <param name="code">
        /// Ненульовий об'єкт коду з непорожнім рядковим значенням.
        ///
        /// (A non-null code object with a non-blank string value.)
        /// </param>
        /// <param name="message">
        /// Непорожній внутрішній нелокалізований опис помилки.
        ///
        /// (A non-blank internal, non-localized error description.)
        /// </param>
        /// <param name="errorType">
        /// Визначене значення категорії очікуваної помилки.
        ///
        /// (A defined category of the expected error.)
        /// </param>
        /// <exception cref="DomainDataInconsistencyException">
        /// Об'єкт коду відсутній; його значення або повідомлення відсутнє,
        /// порожнє чи складається лише з пробільних символів;
        /// або категорія помилки не є визначеним значенням ErrorType.
        ///
        /// (The code object is null; its value or the message is null,
        /// empty, or whitespace-only; or the error category
        /// is not a defined ErrorType value.)
        /// </exception>
        public Error(IErrorCode code, string message, ErrorType errorType)
        {
            if (code is null || string.IsNullOrWhiteSpace(code.Value))
            {
                throw DomainDataInconsistencyException.Empty<Error>(
                    nameof(code),
                    OperationType.Create
                );
            }

            if (string.IsNullOrWhiteSpace(message))
            {
                throw DomainDataInconsistencyException.Empty<Error>(
                    nameof(message),
                    OperationType.Create
                );
            }

            DomainGuard.AgainstUndefinedEnum<Error>(
                OperationType.Create,
                (errorType, nameof(errorType))
            );

            _code = code;
            Message = message;
            ErrorType = errorType;
        }
    }
}
