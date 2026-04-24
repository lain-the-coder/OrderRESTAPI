using Microsoft.Extensions.DependencyInjection;
using OrderManagement.Services.BusinessLogic;
using OrderManagement.Services.Mappings;

namespace OrderManagement.Services;

/// <summary>
/// Registers services layer dependencies including AutoMapper and business logic services.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adds services layer registrations: AutoMapper profiles and business logic services.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddServicesLayer(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(AutoMapperProfile).Assembly);
        services.AddScoped<IOrderService, OrderService>();

        return services;
    }
}