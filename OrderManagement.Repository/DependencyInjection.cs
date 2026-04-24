using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderManagement.Repository.Data;
using OrderManagement.Repository.Services;

namespace OrderManagement.Repository;

/// <summary>
/// Registers repository layer services and Entity Framework Core DbContext.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adds repository services including the <see cref="AppDbContext"/> and <see cref="IOrderRepo"/> implementation.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">Application configuration for reading connection strings.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddRepositoryServices(
        this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IOrderRepo, OrderRepo>();

        return services;
    }
}