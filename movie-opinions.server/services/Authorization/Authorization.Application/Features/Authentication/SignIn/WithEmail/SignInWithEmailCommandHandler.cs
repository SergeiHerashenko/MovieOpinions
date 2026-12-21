using Authorization.Application.Common.Models;
using Authorization.Application.Features.Authentication.SignIn.Interfaces;
using Authorization.Application.Features.Authentication.SignIn.Response;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects.EmailUser;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Authentication.SignIn.WithEmail
{
    internal class SignInWithEmailCommandHandler
        : IRequestHandler<SignInWithEmailCommand, Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>>>
    {
        private readonly ISignInFlowCoordinator _signInFlowCoordinator;
        private readonly ILogger<SignInWithEmailCommandHandler> _logger;

        public SignInWithEmailCommandHandler(
            ISignInFlowCoordinator signInFlowCoordinator,
            ILogger<SignInWithEmailCommandHandler> logger)
        {
            _signInFlowCoordinator = signInFlowCoordinator;
            _logger = logger;
        }

        public async Task<Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>>> Handle(
            SignInWithEmailCommand command,
            CancellationToken cancellationToken = default)
        {
            var emailResult = Email.Create(command.Email);

            if (emailResult.IsFailure)
            {
                _logger.LogInformation(
                    "Sign-in request rejected during login validation. " +
                    "LoginType: {LoginType}, ErrorCodes: {ErrorCodes}.",
                    "Email",
                    string.Join(", ", emailResult.Errors
                        .Select(error => error.Code)
                        .Distinct()
                    )
                );

                return Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>>.Failure(emailResult.Errors);
            }

            var login = Login.From(emailResult.Value);

            var flowResult = await _signInFlowCoordinator.ProcessAsync(login, command.Password, cancellationToken);

            if (flowResult.IsFailure)
            {
                return Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>>.Failure(flowResult.Errors);
            }

            return flowResult;
        }
    }
}
