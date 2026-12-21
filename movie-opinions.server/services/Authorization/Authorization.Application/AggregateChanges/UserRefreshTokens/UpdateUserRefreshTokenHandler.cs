using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Common.AggregateChanges;
using Authorization.Domain.Users.AggregateChanges.RefreshTokens;
using MediatR;

namespace Authorization.Application.AggregateChanges.UserRefreshTokens
{
    public sealed class UpdateUserRefreshTokenHandler
        : IRequestHandler<AggregateChangeRequest<UserRefreshTokenUpdated>>
    {
        private readonly IUserRefreshTokenWriteRepository _userRefreshTokenWriteRepository;

        public UpdateUserRefreshTokenHandler(IUserRefreshTokenWriteRepository userRefreshTokenWriteRepository)
        {
            _userRefreshTokenWriteRepository = userRefreshTokenWriteRepository;
        }

        public async Task Handle(
            AggregateChangeRequest<UserRefreshTokenUpdated> change,
            CancellationToken cancellationToken = default)
        {
            await _userRefreshTokenWriteRepository.UpdateRefreshTokenAsync(
                change.AggregateChange,
                cancellationToken
            );
        }
    }
}
