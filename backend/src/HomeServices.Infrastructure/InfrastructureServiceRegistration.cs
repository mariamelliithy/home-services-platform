using HomeServices.Application.Interfaces;
using HomeServices.Domain.Entities;
using HomeServices.Domain.Interfaces;
using HomeServices.Infrastructure.Persistence;
using HomeServices.Infrastructure.Repositories;
using HomeServices.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace HomeServices.Infrastructure;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration config)
    {
        // Database
        services.AddDbContext<AppDbContext>(opts =>
            opts.UseNpgsql(config.GetConnectionString("DefaultConnection")));

        // Identity
        services.AddIdentityCore<ApplicationUser>(opts =>
        {
            opts.Password.RequiredLength         = 8;
            opts.Password.RequireUppercase       = true;
            opts.Password.RequireDigit           = true;
            opts.Password.RequireNonAlphanumeric = false;
            opts.User.RequireUniqueEmail         = true;
        })
        .AddRoles<IdentityRole<Guid>>()
        .AddEntityFrameworkStores<AppDbContext>()
        .AddDefaultTokenProviders();

        // Redis
        services.AddSingleton<IConnectionMultiplexer>(_ =>
            ConnectionMultiplexer.Connect(config.GetConnectionString("Redis") ?? "localhost:6379"));

        // Services
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<ICacheService, CacheService>();

        // Repositories
        services.AddScoped<IProviderRepository, ProviderRepository>();
        services.AddScoped<IBookingRepository,  BookingRepository>();

        return services;
    }
}
