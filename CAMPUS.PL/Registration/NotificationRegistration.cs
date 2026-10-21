using CAMPUS.BLL.Notifications;
using CAMPUS.DAL.Repositories;
using CAMPUS.DOMAIN.Repositories;
using CAMPUS.Notifications;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CAMPUS.PL.Registration;

public static class NotificationRegistration
{
    /// <summary>Registers the e-mail notifications. When Email:Enabled is false, nothing is sent.</summary>
    public static IServiceCollection AddCampusNotifications(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetSection(EmailOptions.SectionName);
        services.Configure<EmailOptions>(section);
        services.AddScoped<INotificationLogRepository, NotificationLogRepository>();

        if (section.GetValue<bool>(nameof(EmailOptions.Enabled)))
        {
            services.AddScoped<IEmailSender, SmtpEmailSender>();
            services.AddScoped<EmailTemplateBuilder>();
            services.AddScoped<INotificationService, EmailNotificationService>();
            services.TryAddSingleton(TimeProvider.System);
        }
        else
        {
            services.AddScoped<INotificationService, NullNotificationService>();
        }

        return services;
    }
}
