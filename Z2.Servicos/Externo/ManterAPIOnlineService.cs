using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Net.Http.Headers;
using System.Text;
using Z2.Services.Externo;

public class ManterAPIOnlineServicos : BackgroundService
{
    private readonly IHttpClientFactory _http;
    private readonly ILogger<ManterAPIOnlineServicos> _logger;

    public ManterAPIOnlineServicos(
        IHttpClientFactory http,
        ILogger<ManterAPIOnlineServicos> logger)
    {
        _http = http;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var client = _http.CreateClient();

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var response = await client.GetAsync(
                    "https://devtoolsapi.onrender.com/health",
                    stoppingToken);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation(
                        "KeepAlive enviado em {Time}. Status: {Status}",
                        DateTime.Now,
                        response.StatusCode);
                }
                else
                {
                    _logger.LogWarning(
                        "KeepAlive retornou {Status}",
                        response.StatusCode);
                }
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro no KeepAlive");
            }

            await Task.Delay(TimeSpan.FromMinutes(10), stoppingToken);
        }
    }
}
