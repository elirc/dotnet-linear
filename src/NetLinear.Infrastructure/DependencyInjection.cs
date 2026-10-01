using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NetLinear.Application.Abstractions;
using NetLinear.Infrastructure.Notifications;
using NetLinear.Infrastructure.Persistence;

namespace NetLinear.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IAppDbContext>(provider => provider.GetRequiredService<AppDbContext>());
        services.AddSingleton<NotificationFanOutChannel>();
        services.AddSingleton<INotificationFanOutQueue>(provider => provider.GetRequiredService<NotificationFanOutChannel>());
        services.AddHostedService<NotificationFanOutWorker>();
        return services;
    }
}
