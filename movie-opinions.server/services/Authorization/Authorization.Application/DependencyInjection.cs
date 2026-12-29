using Authorization.Application.Abstractions.Orchestrator;
using Authorization.Application.Abstractions.Services;
using Authorization.Application.Abstractions.Services.AccessService;
using Authorization.Application.Abstractions.Services.PasswordServices;
using Authorization.Application.Behaviors;
using Authorization.Application.Features.Authentication.PasswordReset.ConfirmPasswordResetRequest.Marker;
using Authorization.Application.Features.Authentication.PasswordReset.ConfirmPasswordResetRequest.Preparation;
using Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset;
using Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset.Interfaces;
using Authorization.Application.Features.Authentication.SignIn;
using Authorization.Application.Features.Authentication.SignIn.Interfaces;
using Authorization.Application.Features.Authentication.SignIn.Marker;
using Authorization.Application.Features.Registration.ConfirmRegistration;
using Authorization.Application.Features.Registration.ConfirmRegistration.Orchestration;
using Authorization.Application.Features.Registration.ConfirmRegistration.Orchestration.Steps;
using Authorization.Application.Features.Registration.ConfirmRegistration.Preparation;
using Authorization.Application.Features.Registration.StartRegistration;
using Authorization.Application.Features.Registration.StartRegistration.Interfaces;
using Authorization.Application.Orchestration;
using Authorization.Application.Services.AccessServices;
using Authorization.Application.Services.AccessServices.Step;
using Authorization.Application.Services.PasswordServices;
using Authorization.Application.Services.RateLimitingService;
using Authorization.Application.Services.TokenServices;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Authorization.Application
{
    /// <summary>
    /// Містить реєстрацію внутрішніх залежностей прикладного шару.
    ///
    /// (Contains application-layer internal dependency registration.)
    /// </summary>
    /// <remarks>
    /// Обробники та валідатори виявляються скануванням збірки. Кроки перевірки видалення й бану
    /// реєструються за маркерами ISignInMarker та IConfirmPasswordResetRequestMarker.
    /// Реалізації зовнішніх портів реєструються відповідними зовнішніми шарами.
    ///
    /// (Handlers and validators are discovered by assembly scanning. Deletion and ban checks are registered
    /// for the ISignInMarker and IConfirmPasswordResetRequestMarker workflow markers.
    /// External layers register their port implementations.)
    /// </remarks>
    public static class DependencyInjection
    {
        /// <summary>
        /// Додає MediatR, валідацію, координатори та прикладні сервіси.
        ///
        /// (Registers MediatR, validation, coordinators, and application
        /// services.)
        /// </summary>
        /// <param name="services">
        /// Колекція сервісів для реєстрації залежностей.
        ///
        /// (The service collection for dependency registration.)
        /// </param>
        /// <returns>
        /// Передана колекція сервісів після реєстрації.
        ///
        /// (The supplied service collection after registration.)
        /// </returns>
        /// <remarks>
        /// Обробники виявляються скануванням збірки. Для входу реєструються
        /// кроки видалення та бану за маркером ISignInMarker.
        ///
        /// (Handlers are discovered by assembly scanning. Deletion and ban
        /// checks are registered for the ISignInMarker marker.)
        /// </remarks>
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
            });

            services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

            services.AddScoped<ISignInFlowCoordinator, SignInFlowCoordinator>();
            services.AddScoped<IStartRegistrationFlowCoordinator, StartRegistrationFlowCoordinator>();
            services.AddScoped<IRequestPasswordResetCoordinator, RequestPasswordResetCoordinator>();
            services.AddScoped<ConfirmRegistrationPreconditions>();
            services.AddScoped<ConfirmRegistrationPreparation>();
            services.AddScoped<ConfirmRegistrationTransactions>();
            services.AddScoped<ConfirmPasswordResetRequestPreconditions>();
            services.AddScoped<ConfirmPasswordResetRequestPreparation>();

            services.AddScoped(typeof(IOrchestrator<>), typeof(Orchestrator<>));

            services.AddTransient<IOrchestratorStep<ConfirmRegistrationContext>, ProfileStep>();
            services.AddTransient<IOrchestratorStep<ConfirmRegistrationContext>, ContactsStep>();

            services.AddScoped<IRequestRateLimitService, RequestRateLimitService>();
            services.AddScoped<IPasswordCreationService, PasswordService>();
            services.AddScoped<IUserPasswordAttemptService, PasswordService>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped(typeof(IAccessService<>), typeof(AccessService<>));

            services.AddScoped(typeof(IAccessStep<ISignInMarker>), typeof(BlockCheck<ISignInMarker>));
            services.AddScoped(typeof(IAccessStep<ISignInMarker>), typeof(DeletionCheck<ISignInMarker>));

            services.AddScoped(
                typeof(IAccessStep<IConfirmPasswordResetRequestMarker>),
                typeof(BlockCheck<IConfirmPasswordResetRequestMarker>)
            );
            services.AddScoped(
                typeof(IAccessStep<IConfirmPasswordResetRequestMarker>),
                typeof(DeletionCheck<IConfirmPasswordResetRequestMarker>)
            );

            return services;
        }
    }
}
