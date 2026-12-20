using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Common.AggregateChanges;
using Authorization.Domain.Users.AggregateChanges.Users;
using MediatR;

namespace Authorization.Application.AggregateChanges.Users
{
    internal sealed class UpdateUserHandler
        : IRequestHandler<AggregateChangeRequest<UserUpdated>>
    {
        private readonly IUserWriteRepository _userWriteRepository;

        public UpdateUserHandler(IUserWriteRepository userWriteRepository)
        {
            _userWriteRepository = userWriteRepository;
        }

        public async Task Handle(
            AggregateChangeRequest<UserUpdated> change,
            CancellationToken cancellationToken = default)
        {
            await _userWriteRepository.UpdateUserAsync(change.AggregateChange, cancellationToken);
        }
    }
}
