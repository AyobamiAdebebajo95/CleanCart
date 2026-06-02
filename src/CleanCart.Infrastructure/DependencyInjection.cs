using CleanCart.Application.Interfaces;
using CleanCart.Domain.Interfaces;
using CleanCart.Infrastructure.BackgroundServices;
using CleanCart.Infrastructure.Persistence;
using CleanCart.Infrastructure.Persistence.Repositories;
using CleanCart.Infrastructure.Reports;
using CleanCart.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace CleanCart.Infrastructure;

/// <summary>
/// Registers all Infrastructure layer services into the DI container.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // EF Core — SQL Server
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)));

        // Unit of Work + Repositories
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // JWT token service
        services.AddScoped<IJwtTokenService, JwtTokenService>();

        // Mock payment gateway
        services.AddScoped<IPaymentGateway, MockPaymentGateway>();

        // Mock notification service
        services.AddScoped<INotificationService, MockNotificationService>();

        // Dapper report service (read side)
        services.AddScoped<IReportService, DapperReportService>();

        // Token revocation store
        services.AddScoped<ITokenRevocationRepository, TokenRevocationRepository>();

        // In-app notification store + service
        services.AddScoped<IUserNotificationRepository, UserNotificationRepository>();
        services.AddScoped<IInAppNotificationService, InAppNotificationService>();

        // Background services
        services.AddHostedService<TokenCleanupService>();
        services.AddHostedService<NotificationCleanupService>();

        return services;
    }
}
