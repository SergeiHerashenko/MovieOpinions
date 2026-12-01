using Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset.Enums;
using Authorization.Domain.Common.ValueObjects.EmailUser;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Results;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset.WithEmail
{
    public class RequestPasswordResetWithEmailCommandHandler
        : IRequestHandler<RequestPasswordResetWithEmailCommand, Result<RequestPasswordResetResponse>>
    {
        private readonly ILogger<RequestPasswordResetWithEmailCommandHandler> _logger;
        private readonly RequestPasswordResetCoordinator _requestPasswordResetCoordinator;

        public RequestPasswordResetWithEmailCommandHandler(
            ILogger<RequestPasswordResetWithEmailCommandHandler> logger,
            RequestPasswordResetCoordinator requestPasswordResetCoordinator)
        {
            _logger = logger;
            _requestPasswordResetCoordinator = requestPasswordResetCoordinator;
        }

        public async Task<Result<RequestPasswordResetResponse>> Handle(
            RequestPasswordResetWithEmailCommand command,
            CancellationToken cancellationToken = default)
        {
            var emailResult = Email.Create(command.Email);

            if (emailResult.IsFailure)
            {
                return Result<RequestPasswordResetResponse>.Failure(emailResult.Errors);
            }

            var login = Login.From(emailResult.Value);

            var flowResult = await _requestPasswordResetCoordinator.ProcessAsync(
                login,
                cancellationToken
            );

            if (flowResult.IsFailure)
            {
                return Result<RequestPasswordResetResponse>.Failure(flowResult.Errors);
            }

            return Result<RequestPasswordResetResponse>.Success(
                new RequestPasswordResetResponse(
                    PasswordResetNextStep.Email,
                    flowResult.
                )
            );
        }
    }
}
