using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Common.AggregateChanges;
using Authorization.Domain.Users.AggregateChanges.RefreshTokens;
using MediatR;

namespace Authorization.Application.AggregateChanges.UserRefreshTokens
{
    internal sealed class CreateUserRefreshTokenHandler
        : IRequestHandler<AggregateChangeRequest<UserRefreshTokenCreated>>
    {
        private readonly IUserRefreshTokenWriteRepository _userRefreshTokenWriteRepository;

        public CreateUserRefreshTokenHandler(IUserRefreshTokenWriteRepository userRefreshTokenWriteRepository)
        {
            _userRefreshTokenWriteRepository = userRefreshTokenWriteRepository;
        }

        public async Task Handle(
            AggregateChangeRequest<UserRefreshTokenCreated> change,
            CancellationToken cancellationToken = default)
        {
            await _userRefreshTokenWriteRepository.CreateRefreshTokenAsync(
                change.AggregateChange.UserRefreshToken,
                cancellationToken
            );
        }
    }
}
