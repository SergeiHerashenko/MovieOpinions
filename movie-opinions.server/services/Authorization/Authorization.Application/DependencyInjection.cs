using Authorization.Application.Abstractions.Orchestrator;
using Authorization.Application.Abstractions.Services;
using Authorization.Application.Behaviors;
using Authorization.Application.Features.Registration.ConfirmRegistration;
using Authorization.Application.Features.Registration.ConfirmRegistration.Handler;
using Authorization.Application.Features.Registration.ConfirmRegistration.Steps;
using Authorization.Application.Features.Registration.StartRegistration;
using Authorization.Application.Services.Orchestration;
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
        /// Реєструє MediatR, валідатори, конвеєр валідації та прикладні сервіси реєстрації.
        ///
        /// (Registers MediatR, validators, the validation pipeline, and registration application services.)
        /// </summary>
        /// <remarks>
        /// Серед інтеграційних кроків ConfirmRegistration реєструються профіль і контакти; вітання обробляє доменне
        /// сповіщення після commit.
        ///
        /// (The ConfirmRegistration integration steps include profile and contacts; a domain notification handles
        /// the welcome message after commit.)
        /// </remarks>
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

            services.AddScoped(typeof(IOrchestrator<>), typeof(Orchestrator<>));

            services.AddTransient<IOrchestratorStep<ConfirmRegistrationContext>, ProfileStep>();
            services.AddTransient<IOrchestratorStep<ConfirmRegistrationContext>, ContactsStep>();

            services.AddScoped<ITokenService, TokenService>();

            return services;
        }
    }
}
