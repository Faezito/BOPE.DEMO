using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Z2.Servicos.Externo;

namespace Z2.Servicos.Lib
{
    public class UpdatesBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<UpdatesBackgroundService> _logger;

        public UpdatesBackgroundService(
            IServiceProvider serviceProvider,
            ILogger<UpdatesBackgroundService> logger)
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

                    var service = scope.ServiceProvider
                        .GetRequiredService<IDevUpdateServicos>();

                    await service.Listar();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Erro no background de updates");
                }

                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
        }
    }
}