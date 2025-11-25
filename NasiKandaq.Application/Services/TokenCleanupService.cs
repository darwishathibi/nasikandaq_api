using Microsoft.Extensions.DependencyInjection;
using NasiKandaq.Domain.Interfaces;
using Microsoft.Extensions.DiagnosticAdapter;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace NasiKandaq.Application.Services;

public class TokenCleanupService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<TokenCleanupService> _logger;
    private readonly TimeSpan _cleanupInterval = TimeSpan.FromHours(24);

    public TokenCleanupService(IServiceProvider serviceProvider, ILogger<TokenCleanupService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var blacklistedTokenRepository = scope.ServiceProvider.GetRequiredService<IBlacklistedTokenRepository>();
                
                await blacklistedTokenRepository.RemoveExpiredTokensAsync();
                _logger.LogInformation("Expired tokens cleaned up successfully");
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error occurred while cleaning up expired tokens");
            }
            
            await Task.Delay(_cleanupInterval, stoppingToken);
        }
    }
}