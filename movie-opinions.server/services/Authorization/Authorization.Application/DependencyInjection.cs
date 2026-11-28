using Authorization.Application.Abstractions.Orchestrator;
using Authorization.Application.Abstractions.Services;
using Authorization.Application.Abstractions.Services.AccessService;
using Authorization.Application.Behaviors;
using Authorization.Application.Features.Authentication.SignIn;
using Authorization.Application.Features.Authentication.SignIn.Marker;
using Authorization.Application.Features.Registration.ConfirmRegistration;
using Authorization.Application.Features.Registration.ConfirmRegistration.Handler;
using Authorization.Application.Features.Registration.ConfirmRegistration.Steps;
using Authorization.Application.Features.Registration.StartRegistration;
using Authorization.Application.Services.Access;
using Authorization.Application.Services.Access.Step;
using Authorization.Application.Services.Orchestration;
using Authorization.Application.Services.Passwords;
using Authorization.Application.Services.Tokens;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Authorization.Application
{
    /// <summary>
    /// Містить реєстрацію компонентів нового шару Application у контейнері залежностей.
    ///
    /// (Provides dependency-container registration for the new application layer.)
    /// </summary>
    public static class DependencyInjection
    {
        /// <summary>
        /// Реєструє MediatR, валідатори, конвеєр валідації
        /// та компоненти сценаріїв реєстрації, входу й виходу.
        ///
        /// (Registers MediatR, validators, the validation pipeline,
        /// and components for registration, sign-in, and logout workflows.)
        /// </summary>
        /// <remarks>
        /// Для входу додає сервіс перевірки пароля та кроки доступу з ISignInMarker. Інтеграційні кроки підтвердження
        /// реєстрації містять профіль і контакти; вітання обробляється доменною подією після commit.
        ///
        /// (For sign-in, registers password verification and the ISignInMarker access steps. Registration-confirmation
        /// integration steps include profile and contacts; a domain event handles the welcome notification after
        /// commit.)
        /// </remarks>
        /// <param name="services">
        /// Колекція реєстрацій залежностей.
        ///
        /// (The dependency-registration collection.)
        /// </param>
        /// <returns>
        /// Передана колекція сервісів із доданими реєстраціями.
        ///
        /// (The supplied service collection with the registrations added.)
        /// </returns>
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
            });

            services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

            services.AddScoped<StartRegistrationFlowCoordinator>();
            services.AddScoped<ConfirmRegistrationPreconditions>();
            services.AddScoped<ConfirmRegistrationPreparation>();

            services.AddScoped<SignInFlowCoordinator>();

            services.AddScoped(typeof(IOrchestrator<>), typeof(Orchestrator<>));

            services.AddTransient<IOrchestratorStep<ConfirmRegistrationContext>, ProfileStep>();
            services.AddTransient<IOrchestratorStep<ConfirmRegistrationContext>, ContactsStep>();

            services.AddScoped<ITokenService, TokenService>();

            services.AddScoped(typeof(IAccessService<>), typeof(AccessService<>));

            services.AddScoped(typeof(IAccessStep<ISignInMarker>), typeof(BlockCheck<ISignInMarker>));
            services.AddScoped(typeof(IAccessStep<ISignInMarker>), typeof(DeletionCheck<ISignInMarker>));

            services.AddScoped<IUserPasswordAttemptService, UserPasswordAttemptService>();

            return services;
        }
    }
}
