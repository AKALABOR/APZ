using ArchPZ.Demo.Application.Analytics;
using ArchPZ.Demo.Application.Common;
using ArchPZ.Demo.Application.Events;
using ArchPZ.Demo.Application.Notifications;
using ArchPZ.Demo.Application.Orders;
using ArchPZ.Demo.Application.Orders.CreateOrder;
using ArchPZ.Demo.Application.Orders.Events;
using ArchPZ.Demo.Application.Orders.Queries;
using ArchPZ.Demo.Application.Orders.UpdateOrder;
using ArchPZ.Demo.Infrastructure.Persistence;
using Enyim.Caching;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseDefaultServiceProvider(opt =>
{
    opt.ValidateScopes = true;
    opt.ValidateOnBuild = true;
});

// Controllers + FluentValidation automatic validation (Lab 8)
builder.Services
    .AddControllers()
    .AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CreateOrderCommandValidator>();

// Persistence: Scoped DbContext, Repository and Unit of Work (Labs 4, 5)
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("ArchPZDemoDb"));
builder.Services.AddScoped<IOrderRepository, EfOrderRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Application use cases and services (Labs 2, 3, 4)
builder.Services.AddTransient<CreateOrderHandler>();
builder.Services.AddTransient<UpdateOrderHandler>();
builder.Services.AddTransient<OrderQueryService>();
builder.Services.AddTransient<INotificationSender, LoggingNotificationSender>();

// Event bus (Scoped so it resolves scoped/transient handlers safely) & Event handlers (Lab 2)
builder.Services.AddScoped<IEventBus, InProcessEventBus>();
builder.Services.AddTransient<IEventHandler<OrderCreated>, OrderCreatedNotificationHandler>();
builder.Services.AddTransient<IEventHandler<OrderCreated>, OrderCreatedAnalyticsHandler>();

// Distributed cache: Memcached (Lab 9)
builder.Services.AddEnyimMemcached(builder.Configuration);

var app = builder.Build();

app.MapControllers();
app.Run();
