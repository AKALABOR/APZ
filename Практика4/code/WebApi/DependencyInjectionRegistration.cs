using ArchPZ.Demo.Application.Events;
using ArchPZ.Demo.Application.Orders;
using ArchPZ.Demo.Application.Orders.CreateOrder;
using Microsoft.Extensions.DependencyInjection;

namespace ArchPZ.Demo.WebApi;

public static class DependencyInjectionRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddTransient<CreateOrderHandler>();
        services.AddTransient<INotificationSender, EmailNotificationSender>();
        services.AddSingleton<IEventBus, InProcessEventBus>();
        return services;
    }
}
