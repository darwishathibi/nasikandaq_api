using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NasiKandaq.Application.Services;
using NasiKandaq.Domain.Interfaces;
using NasiKandaq.Infrastructure.Data;
using NasiKandaq.Infrastructure.Repositories;

namespace NasiKandaq.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        
        // Register other infrastructure services here (e.g., DbContext, repositories, etc.)
        
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<AuthService>();
        services.AddScoped<IBlacklistedTokenRepository, BlacklistedTokenRepository>();
        
        services.AddHostedService<TokenCleanupService>();
        
        return services;
    }
}