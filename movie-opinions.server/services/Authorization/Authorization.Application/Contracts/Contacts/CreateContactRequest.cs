using Authorization.Application.Contracts.Common;
using Authorization.Domain.Common.Models;
using Authorization.Domain.Common.ValueObjects.LoginUser;

namespace Authorization.Application.Contracts.Contacts
{
    public sealed class CreateContactRequest<TId>
    {
        public TId UserId { get; }

        public string ContactValue { get; }

        public CommunicationChannel Channel { get; }

        internal CreateContactRequest(TId userId, string contactValue, CommunicationChannel communicationChannel)
        {
            UserId = userId;
            ContactValue = contactValue;
            Channel = communicationChannel;
        }
    }

    public static class CreateContactRequest
    {
        public static CreateContactRequest<TId> Create<TId>(
            StronglyTypedId<TId> aggregateId,
            Login login,
            CommunicationChannel channel)
        {
            return new(aggregateId.Value, login.Value, channel);
        }

    }
}
