using ApiDocumentation.Services;

namespace ApiDocumentation.HostedServices;

/// <summary>
/// Fetches OpenAPI specs from all configured APIs at application startup.
/// </summary>
public class StartupRefreshHostedService : IHostedService
{
    private readonly IOpenApiRefreshService _refreshService;
    private readonly ILogger<StartupRefreshHostedService> _logger;

    public StartupRefreshHostedService(
        IOpenApiRefreshService refreshService,
        ILogger<StartupRefreshHostedService> logger)
    {
        _refreshService = refreshService;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Refreshing OpenAPI specs from configured APIs...");
        await _refreshService.RefreshAllAsync(cancellationToken);
        _logger.LogInformation("OpenAPI specs refresh completed.");
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
