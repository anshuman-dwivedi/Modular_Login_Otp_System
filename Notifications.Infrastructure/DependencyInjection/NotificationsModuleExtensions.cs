using Microsoft.Extensions.DependencyInjection;
using Notifications.Application.Interfaces;
using Notifications.Infrastructure.Services;

namespace Notifications.Infrastructure.DependencyInjection;

public static class NotificationsModuleExtensions
{
    public static IServiceCollection AddNotificationsModule(
        this IServiceCollection services)
    {
        services.AddScoped<ISmsService, FakeSmsService>();
        return services;
    }
}
