using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Common.AggregateChanges;
using Authorization.Domain.Users.AggregateChanges.SessionRestriction;
using MediatR;

namespace Authorization.Application.AggregateChanges.UserRestrictionSession
{
    public sealed class CreateUserRestrictionSessionHandler
        : IRequestHandler<AggregateChangeRequest<UserRestrictionSessionCreated>>
    {
        private readonly IUserRestrictionSessionWriteRepository _userRestrictionSessionWriteRepository;

        public CreateUserRestrictionSessionHandler(
            IUserRestrictionSessionWriteRepository userRestrictionSessionWriteRepository)
        {
            _userRestrictionSessionWriteRepository = userRestrictionSessionWriteRepository;
        }

        public async Task Handle(
            AggregateChangeRequest<UserRestrictionSessionCreated> change,
            CancellationToken cancellationToken = default)
        {
            await _userRestrictionSessionWriteRepository.CreateRestrictionSessionAsync(
                change.AggregateChange.UserRestrictionSession,
                cancellationToken
            );
        }
    }
}
