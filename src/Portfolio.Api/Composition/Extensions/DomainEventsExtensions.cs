namespace Portfolio.Api.Composition.Extensions;

public static class DomainEventsExtensions
{
    public static IServiceCollection AddDomainEvents(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddSingleton<DomainEventDispatcher>();
        services.AddSingleton<IDomainEventDispatcher>(sp => sp.GetRequiredService<DomainEventDispatcher>());
        services.AddHostedService<DomainEventProcessorWorker>();

        services.AddScoped<IDomainEventHandler<UserRegisteredEvent>, SendWelcomeEmailHandler>();

        services.AddScoped<IEmailSender, SmtpEmailSender>();
        services.AddScoped<IDomainEventHandler<PasswordResetRequestedEvent>, SendPasswordResetEmailHandler>();

        return services;
    }
}