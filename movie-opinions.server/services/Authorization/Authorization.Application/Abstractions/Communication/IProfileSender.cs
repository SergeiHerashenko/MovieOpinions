using Authorization.Application.Contracts.Profiles;
using Authorization.Domain.Common.Results;

namespace Authorization.Application.Abstractions.Communication
{
    public interface IProfileSender
    {
        Task<Result> SendCreateProfileRequestAsync<TId>(
            CreateProfileRequest<TId> profileCommand,
            CancellationToken cancellationToken = default);

        Task<Result> SendDeleteProfileRequestAsync<TId>(
            DeleteProfileRequest<TId> profileCommand,
            CancellationToken cancellationToken = default);
    }
}
