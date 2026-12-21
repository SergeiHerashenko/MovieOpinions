using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Common.AggregateChanges;
using Authorization.Domain.Users.AggregateChanges.Restriction;
using MediatR;

namespace Authorization.Application.AggregateChanges.UserRestriction
{
    public sealed class CreateUserRestrictionHandler
        : IRequestHandler<AggregateChangeRequest<UserRestrictionCreated>>
    {
        private readonly IUserRestrictionWriteRepository _userRestrictionWriteRepository;

        public CreateUserRestrictionHandler(IUserRestrictionWriteRepository userRestrictionWriteRepository)
        {
            _userRestrictionWriteRepository = userRestrictionWriteRepository;
        }

        public async Task Handle(
            AggregateChangeRequest<UserRestrictionCreated> change,
            CancellationToken cancellationToken = default)
        {
            await _userRestrictionWriteRepository.CreateRestrictionAsync(
                change.AggregateChange.Restriction,
                cancellationToken
            );
        }
    }
}
