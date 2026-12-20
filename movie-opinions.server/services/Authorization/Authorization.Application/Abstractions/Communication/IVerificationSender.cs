using Authorization.Application.Contracts.Verification;
using Authorization.Domain.Common.Results;

namespace Authorization.Application.Abstractions.Communication
{
    public interface IVerificationSender
    {
        Task<Result> VerifyCodeAsync<TId>(
            VerificationRequest<TId> verificationCommand,
            CancellationToken cancellationToken = default);
    }
}
