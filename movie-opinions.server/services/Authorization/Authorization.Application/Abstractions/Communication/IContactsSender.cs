using Authorization.Application.Contracts.Contacts;
using Authorization.Domain.Common.Results;

namespace Authorization.Application.Abstractions.Communication
{
    public interface IContactsSender
    {
        Task<Result> SendCreateContactRequestAsync<TId>(
            CreateContactRequest<TId> request,
            CancellationToken cancellationToken = default);

        Task<Result> SendDeleteContactRequestAsync<TId>(
            DeleteContactRequest<TId> request,
            CancellationToken cancellationToken = default);
    }
}
