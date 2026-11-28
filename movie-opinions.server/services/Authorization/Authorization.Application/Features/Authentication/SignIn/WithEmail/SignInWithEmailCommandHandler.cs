using Authorization.Application.Features.Authentication.SignIn.Response;
using Authorization.Domain.Common.ValueObjects.EmailUser;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Results;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Authentication.SignIn.WithEmail
{
    /// <summary>
    /// Перетворює email на доменний логін і запускає спільний флоу входу.
    ///
    /// (Converts the email address to a domain login and invokes the shared sign-in workflow.)
    /// </summary>
    public class SignInWithEmailCommandHandler : IRequestHandler<SignInWithEmailCommand, Result<SignInResponse<Guid>>>
    {
        private readonly SignInFlowCoordinator _signInFlowCoordinator;
        private readonly ILogger<SignInWithEmailCommandHandler> _logger;

        /// <summary>
        /// Приймає спільний координатор сценарію входу.
        ///
        /// (Accepts the shared sign-in workflow coordinator.)
        /// </summary>
        /// <param name="signInFlowCoordinator">
        /// Спільний координатор входу за email і телефоном.
        ///
        /// (The shared coordinator for email and phone sign-in.)
        /// </param>
        /// <param name="logger">
        /// Журнал відмов перевірки email-логіна.
        ///
        /// (The logger for email-login validation failures.)
        /// </param>
        public SignInWithEmailCommandHandler(
            SignInFlowCoordinator signInFlowCoordinator,
            ILogger<SignInWithEmailCommandHandler> logger)
        {
            _signInFlowCoordinator = signInFlowCoordinator;
            _logger = logger;
        }

        /// <summary>
        /// Перевіряє доменне представлення логіна й передає команду до спільного координатора входу.
        ///
        /// (Validates the domain login representation and delegates to the shared sign-in coordinator.)
        /// </summary>
        /// <param name="command">
        /// Вхідна команда сценарію.
        ///
        /// (The workflow request command.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Відповідь координатора або помилки створення доменного логіна.
        ///
        /// (The coordinator response or domain login-creation errors.)
        /// </returns>
        public async Task<Result<SignInResponse<Guid>>> Handle(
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

                return Result<SignInResponse<Guid>>.Failure(emailResult.Errors);
            }

            var login = Login.From(emailResult.Value);

            var flowResult = await _signInFlowCoordinator.ProcessAsync(
                login,
                command.Password,
                cancellationToken
            );

            if (flowResult.IsFailure)
            {
                return Result<SignInResponse<Guid>>.Failure(flowResult.Errors);
            }

            return flowResult;
        }
    }
}
