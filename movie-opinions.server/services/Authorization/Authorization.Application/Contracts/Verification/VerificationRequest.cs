using Authorization.Domain.Common.Models;

namespace Authorization.Application.Contracts.Verification
{
    public class VerificationRequest<TId>
    {
        public TId UserId { get; }

        public VerificationType VerificationType { get; }

        public string Code { get; }

        internal VerificationRequest(TId userId, VerificationType verificationType, string code)
        {
            UserId = userId;
            VerificationType = verificationType;
            Code = code;
        }
    }

    public static class VerificationRequest
    {
        public static VerificationRequest<TId> Create<TId>(
            StronglyTypedId<TId> referenceId,
            VerificationType verificationType,
            string code)
            => new(referenceId.Value, verificationType, code);
    }
}
