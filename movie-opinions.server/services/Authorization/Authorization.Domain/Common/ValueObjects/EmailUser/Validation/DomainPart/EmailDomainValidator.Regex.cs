using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Validation;
using Authorization.Domain.Common.Validation.Enums;
using Authorization.Domain.Common.Validation.Interfaces;
using Authorization.Domain.Common.ValueObjects.EmailUser.Errors;
using System.Text.RegularExpressions;

namespace Authorization.Domain.Common.ValueObjects.EmailUser.Validation.DomainPart
{
    internal static partial class EmailDomainValidator
    {
        /// <summary>
        /// Перевіряє структурний формат доменної частини email-адреси:
        /// наявність доменних рівнів, допустимі символи, розташування
        /// дефісів і синтаксичний формат домену верхнього рівня.
        ///
        /// Правило вимагає, щоб перевірка наявності значення
        /// правилом <see cref="RequiredRule"/> уже була успішною.
        ///
        /// (Validates the structural format of the email domain part,
        /// including domain labels, allowed characters, hyphen placement,
        /// and the syntactic format of the top-level domain.
        ///
        /// This rule requires successful presence validation by
        /// <see cref="RequiredRule"/>.)
        /// </summary>
        private sealed class RegexEmailDomainRule : IValidationRule<EmailDomainValidationData, ValidationFailure>
        {
            /// <summary>
            /// Структурний ASCII-шаблон домену: допустимі мітки через крапку та літерний
            /// суфікс.
            ///
            /// (The structural ASCII domain pattern: valid dot-separated labels and an
            /// alphabetic suffix.)
            /// </summary>
            private static readonly Regex EmailDomainRegex = new(
                @"\A(?:[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?\.)+[a-zA-Z]{2,63}\z",
                RegexOptions.Compiled
            );

            /// <inheritdoc/>
            public ValidationPriority Priority => ValidationPriority.Format;

            /// <inheritdoc/>
            public ValidationResult<ValidationFailure> Validate(EmailDomainValidationData data)
            {
                if (string.IsNullOrWhiteSpace(data.Value))
                {
                    throw DomainInvalidOperationException.PreconditionFailed<EmailDomainPart>(
                        nameof(RegexEmailDomainRule),
                        nameof(RequiredRule),
                        data.OperationType,
                        context: new Dictionary<string, object>
                        {
                            ["FieldName"] = nameof(EmailDomainPart.Value)
                        }
                    );
                }

                if (EmailDomainRegex.IsMatch(data.Value))
                {
                    return ValidationResult<ValidationFailure>.Valid();
                }

                var failure = new ValidationFailure()
                {
                    Error = EmailDomainErrors.InvalidFormatEmailDomain<EmailDomainPart>(),
                    BuildException = operationType =>
                        DomainDataInconsistencyException.InvalidFieldFormat<EmailDomainPart>(
                            nameof(EmailDomainPart.Value),
                            data.Value,
                            operationType
                        )
                };

                return ValidationResult<ValidationFailure>.Invalid(failure);
            }
        }
    }
}
