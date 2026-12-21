using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Common.AggregateChanges;
using Authorization.Domain.Users.AggregateChanges.Deletion;
using MediatR;

namespace Authorization.Application.AggregateChanges.UserDeletion
{
    public sealed class UpdateUserDeletionHandler
        : IRequestHandler<AggregateChangeRequest<UserDeletionUpdated>>
    {
        private readonly IUserDeletionWriteRepository _userDeletedWriteRepository;

        public UpdateUserDeletionHandler(IUserDeletionWriteRepository userDeletedWriteRepository)
        {
            _userDeletedWriteRepository = userDeletedWriteRepository;
        }

        public async Task Handle(
            AggregateChangeRequest<UserDeletionUpdated> change,
            CancellationToken cancellationToken = default)
        {
            await _userDeletedWriteRepository.UpdateUserDeletionAsync(
                change.AggregateChange.UserDeletion,
                cancellationToken
            );
        }
    }
}
