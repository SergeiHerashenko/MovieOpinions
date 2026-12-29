using Authorization.Domain.Common.Models;

namespace Authorization.Application.Contracts.Verification
{
    /// <summary>
    /// Містить дані запиту перевірки коду для конкретного запису та сценарію.
    ///
    /// (Contains code verification request data for a specific record and workflow.)
    /// </summary>
    /// <typeparam name="TId">
    /// Тип значення ідентифікатора.
    ///
    /// (The identifier value type.)
    /// </typeparam>
    public class VerificationRequest<TId>
    {
        /// <summary>
        /// Ідентифікатор пов’язаного запису: незавершеної реєстрації або запиту на відновлення пароля залежно
        /// від виду перевірки.
        ///
        /// (The associated record identifier: a pending registration or a password reset request, depending on
        /// the verification type.)
        /// </summary>
        public TId ReferenceId { get; }

        /// <summary>
        /// Призначення перевірки коду.
        ///
        /// (The code verification purpose.)
        /// </summary>
        public VerificationType VerificationType { get; }

        /// <summary>
        /// Код, переданий на перевірку.
        ///
        /// (The code supplied for verification.)
        /// </summary>
        public string Code { get; }

        /// <summary>
        /// Ініціалізує контракт перевірки коду.
        ///
        /// (Initializes the code verification contract.)
        /// </summary>
        /// <param name="referenceId">
        /// Значення ідентифікатора пов’язаного запису.
        ///
        /// (The associated record identifier value.)
        /// </param>
        /// <param name="verificationType">
        /// Призначення перевірки.
        ///
        /// (The verification purpose.)
        /// </param>
        /// <param name="code">
        /// Код, який необхідно перевірити.
        ///
        /// (The code to verify.)
        /// </param>
        internal VerificationRequest(TId referenceId, VerificationType verificationType, string code)
        {
            ReferenceId = referenceId;
            VerificationType = verificationType;
            Code = code;
        }
    }

    /// <summary>
    /// Містить фабрику контракту перевірки коду.
    ///
    /// (Contains the code verification contract factory.)
    /// </summary>
    public static class VerificationRequest
    {
        /// <summary>
        /// Створює запит перевірки коду, витягуючи значення типізованого ідентифікатора.
        ///
        /// (Creates a code verification request by extracting the strongly typed identifier value.)
        /// </summary>
        /// <typeparam name="TId">
        /// Тип значення ідентифікатора.
        ///
        /// (The identifier value type.)
        /// </typeparam>
        /// <param name="referenceId">
        /// Типізований ідентифікатор пов’язаного запису.
        ///
        /// (The strongly typed identifier of the associated record.)
        /// </param>
        /// <param name="verificationType">
        /// Призначення перевірки.
        ///
        /// (The verification purpose.)
        /// </param>
        /// <param name="code">
        /// Код, який необхідно перевірити.
        ///
        /// (The code to verify.)
        /// </param>
        /// <returns>
        /// Створений запит перевірки.
        ///
        /// (The created verification request.)
        /// </returns>
        public static VerificationRequest<TId> Create<TId>(
            StronglyTypedId<TId> referenceId,
            VerificationType verificationType,
            string code)
            => new(referenceId.Value, verificationType, code);
    }
}
