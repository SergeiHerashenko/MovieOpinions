using Authorization.Domain.Common.Models;

namespace Authorization.Application.Contracts.Verification
{
    /// <summary>
    /// Містить ідентифікатор об’єкта, призначення перевірки та наданий код підтвердження.
    ///
    /// (Contains a reference ID, verification purpose, and the supplied confirmation code.)
    /// </summary>
    public class VerificationRequest<TId>
    {
        /// <summary>
        /// Скалярний ідентифікатор об’єкта перевірки; під час реєстрації це PendingRegistrationId.
        ///
        /// (The scalar verification reference ID; during registration it is the PendingRegistrationId.)
        /// </summary>
        public TId UserId { get; }

        /// <summary>
        /// Призначення перевірки, до якого має належати код.
        ///
        /// (The verification purpose to which the code must belong.)
        /// </summary>
        public VerificationType VerificationType { get; }

        /// <summary>
        /// Надане клієнтом значення підтвердження для перевірки.
        ///
        /// (The client-supplied confirmation value to verify.)
        /// </summary>
        public string Code { get; }

        /// <summary>
        /// Ініціалізує запит перевірки ідентифікатором об’єкта, призначенням і кодом.
        ///
        /// (Initializes a verification request with its reference ID, purpose, and code.)
        /// </summary>
        internal VerificationRequest(
            TId userId,
            VerificationType verificationType,
            string code)
        {
            UserId = userId;
            VerificationType = verificationType;
            Code = code;
        }
    }

    /// <summary>
    /// Формує запити перевірки зі скалярного значення доменного ідентифікатора.
    ///
    /// (Builds verification requests using the scalar value of a domain identifier.)
    /// </summary>
    public static class VerificationRequest
    {
        /// <summary>
        /// Формує дані запиту для перевірки коду в заданому контексті.
        ///
        /// (Builds request data for verifying a code in the specified context.)
        /// </summary>
        public static VerificationRequest<TId> Create<TId>(
            StronglyTypedId<TId> referenceId,
            VerificationType verificationType,
            string code)
            => new(
                referenceId.Value,
                verificationType,
                code
            );
    }
}
