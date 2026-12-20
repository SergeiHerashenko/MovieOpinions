using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Common.AggregateChanges;
using Authorization.Domain.Users.AggregateChanges.Users;
using MediatR;

namespace Authorization.Application.Features.Registration.ConfirmRegistration.AggregateChanges
{
    internal sealed class CreateUserHandler
        : IRequestHandler<AggregateChangeRequest<UserCreated>>
    {
        private readonly IUserWriteRepository _userWriteRepository;

        public CreateUserHandler(IUserWriteRepository userWriteRepository)
        {
            _userWriteRepository = userWriteRepository;
        }

        public async Task Handle(
            AggregateChangeRequest<UserCreated> change,
            CancellationToken cancellationToken = default)
        {
            await _userWriteRepository.CreateUserAsync(change.AggregateChange.User, cancellationToken);
        }
    }
}
