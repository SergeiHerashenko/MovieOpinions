using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Common.AggregateChanges;
using Authorization.Domain.Users.AggregateChanges.ResetPassword;
using MediatR;

namespace Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset.AggregateChanges
{
    internal sealed class CreateUserPasswordResetHandler
        : IRequestHandler<AggregateChangeRequest<UserPasswordResetCreated>>
    {
        private readonly IUserPasswordResetWriteRepository _userPasswordResetWriteRepository;

        public CreateUserPasswordResetHandler(IUserPasswordResetWriteRepository userPasswordResetWriteRepository)
        {
            _userPasswordResetWriteRepository = userPasswordResetWriteRepository;
        }

        public async Task Handle(
            AggregateChangeRequest<UserPasswordResetCreated> change,
            CancellationToken cancellationToken = default)
        {
            await _userPasswordResetWriteRepository.CreateAsync(
                change.AggregateChange.UserPasswordReset,
                cancellationToken
            );
        }
    }
}
