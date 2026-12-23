using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Common.AggregateChanges;
using Authorization.Domain.Users.AggregateChanges.ResetPassword;
using MediatR;

namespace Authorization.Application.Features.Authentication.PasswordReset.AggregateChanges
{
    internal sealed class UpdateUserPasswordResetHandler
        : IRequestHandler<AggregateChangeRequest<UserPasswordResetUpdated>>
    {
        private readonly IUserPasswordResetWriteRepository _userPasswordResetWriteRepository;

        public UpdateUserPasswordResetHandler(IUserPasswordResetWriteRepository userPasswordResetWriteRepository)
        {
            _userPasswordResetWriteRepository = userPasswordResetWriteRepository;
        }

        public async Task Handle(
            AggregateChangeRequest<UserPasswordResetUpdated> change,
            CancellationToken cancellationToken = default)
        {
            await _userPasswordResetWriteRepository.UpdateAsync(change.AggregateChange, cancellationToken);
        }
    }
}
