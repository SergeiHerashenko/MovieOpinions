using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Common.AggregateChanges;
using Authorization.Domain.Users.AggregateChanges.SessionRestriction;
using MediatR;

namespace Authorization.Application.AggregateChanges.UserRestrictionSession
{
    public sealed class DeleteUserRestrictionSessionHandler
        : IRequestHandler<AggregateChangeRequest<UserRestrictionSessionDeleted>>
    {
        private readonly IUserRestrictionSessionWriteRepository _userRestrictionSessionWriteRepository;

        public DeleteUserRestrictionSessionHandler(
            IUserRestrictionSessionWriteRepository userRestrictionSessionWriteRepository)
        {
            _userRestrictionSessionWriteRepository = userRestrictionSessionWriteRepository;
        }

        public async Task Handle(
            AggregateChangeRequest<UserRestrictionSessionDeleted> change,
            CancellationToken cancellationToken = default)
        {
            await _userRestrictionSessionWriteRepository.DeleteRestrictionSessionAsync(
                change.AggregateChange.UserRestrictionSessionId,
                cancellationToken
            );
        }
    }
}
