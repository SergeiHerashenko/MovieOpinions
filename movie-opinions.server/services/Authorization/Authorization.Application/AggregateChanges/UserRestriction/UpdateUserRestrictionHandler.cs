using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Common.AggregateChanges;
using Authorization.Domain.Users.AggregateChanges.Restriction;
using MediatR;

namespace Authorization.Application.AggregateChanges.UserRestriction
{
    public sealed class UpdateUserRestrictionHandler
        : IRequestHandler<AggregateChangeRequest<UserRestrictionUpdated>>
    {
        private readonly IUserRestrictionWriteRepository _userRestrictionWriteRepository;

        public UpdateUserRestrictionHandler(IUserRestrictionWriteRepository userRestrictionWriteRepository)
        {
            _userRestrictionWriteRepository = userRestrictionWriteRepository;
        }

        public async Task Handle(
            AggregateChangeRequest<UserRestrictionUpdated> change,
            CancellationToken cancellationToken = default)
        {
            await _userRestrictionWriteRepository.UpdateRestrictionAsync(
                change.AggregateChange.UserRestriction,
                cancellationToken
            );
        }
    }
}
