using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace EnterpriseGatewayPortal.Core.Utilities
{
    public class BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<BackgroundService> _logger;

        public BackgroundService(IServiceScopeFactory scopeFactory,
            ILogger<BackgroundService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        public void FireAndForget<T>(Action<T> action) where T : notnull
        {
            _logger.LogInformation("FireAndForget start...");

            Task.Run(() =>
            {
                using var scope = _scopeFactory.CreateScope();
                var dependency = scope.ServiceProvider.GetRequiredService<T>();
                try
                {
                    action(dependency);
                }
                catch (Exception ex)
                {
                    string errorMessage = $"FireAndForget failed: {ex.Message}";
                    _logger.LogError(ex, errorMessage);
                }

                _logger.LogInformation("FireAndForget end...");
            });
        }

        public void FireAndForgetAsync<T>(Func<T, Task> action) where T : notnull
        {
            _logger.LogInformation("FireAndForgetAsync start...");

            Task.Run(async () =>
            {
                using var scope = _scopeFactory.CreateScope();
                var dependency = scope.ServiceProvider.GetRequiredService<T>();
                try
                {
                    await action(dependency);
                }
                catch (Exception ex)
                {
                    string errorMessage = $"FireAndForgetAsync failed: {ex.Message}";
                    _logger.LogError(ex, errorMessage);
                }

                _logger.LogInformation("FireAndForgetAsync end...");
            });
        }
    }

}
