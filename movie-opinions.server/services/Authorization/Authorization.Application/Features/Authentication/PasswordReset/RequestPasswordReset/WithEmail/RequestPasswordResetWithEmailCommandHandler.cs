using Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset.Enums;
using Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset.Interfaces;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects.EmailUser;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset.WithEmail
{
    internal class RequestPasswordResetWithEmailCommandHandler
        : IRequestHandler<RequestPasswordResetWithEmailCommand, Result<RequestPasswordResetResponse>>
    {
        private readonly IRequestPasswordResetCoordinator _requestPasswordResetCoordinator;
        private readonly ILogger<RequestPasswordResetWithEmailCommandHandler> _logger;

        public RequestPasswordResetWithEmailCommandHandler(
            IRequestPasswordResetCoordinator requestPasswordResetCoordinator,
            ILogger<RequestPasswordResetWithEmailCommandHandler> logger)
        {
            _requestPasswordResetCoordinator = requestPasswordResetCoordinator;
            _logger = logger;
        }

        public async Task<Result<RequestPasswordResetResponse>> Handle(
            RequestPasswordResetWithEmailCommand command,
            CancellationToken cancellationToken = default)
        {
            var emailResult = Email.Create(command.Email);

            if (emailResult.IsFailure)
            {
                _logger.LogInformation(
                    "Password reset request rejected during email validation. ErrorCodes: {ErrorCodes}.",
                    string.Join(", ", emailResult.Errors
                        .Select(error => error.Code)
                        .Distinct()
                    )
                );

                return Result<RequestPasswordResetResponse>.Failure(emailResult.Errors);
            }

            var login = Login.From(emailResult.Value);

            var flowResult = await _requestPasswordResetCoordinator.ProcessAsync(login, cancellationToken);

            if (flowResult.IsFailure)
            {
                return Result<RequestPasswordResetResponse>.Failure(flowResult.Errors);
            }

            return Result<RequestPasswordResetResponse>.Success(
                new RequestPasswordResetResponse(
                    PasswordResetNextStep.Email,
                    flowResult.Value.PasswordResetFlowToken.Value
                )
            );
        }
    }
}
