using CleanCart.Application.Common.Behaviours;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace CleanCart.Application;

/// <summary>
/// Registers all Application layer services into the DI container.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        // MediatR — scans this assembly for all IRequestHandler and INotificationHandler implementations
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));
        });

        // FluentValidation — scans this assembly for all AbstractValidator<T> implementations
        services.AddValidatorsFromAssembly(assembly);

        // AutoMapper — scans this assembly for all Profile implementations
        services.AddAutoMapper(cfg => cfg.AddMaps(assembly));

        return services;
    }
}
