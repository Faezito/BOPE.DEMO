using Amazon.Runtime.Internal.Util;
using Azure;
using Microsoft.Extensions.Logging;
using System.Text.Json;

public interface IViaCepServicos
{
    Task<string> EncontrarCEP(string uf, string cidade, string logradouro);
}

public class ViaCepServicos : IViaCepServicos
{
    private readonly HttpClient client = new HttpClient();
    private readonly ILogger<ViaCepServicos> _logger;

    public ViaCepServicos(ILogger<ViaCepServicos> logger)
    {
        _logger = logger;
    }

    public async Task<string> EncontrarCEP(string uf, string cidade, string logradouro)
    {
        if (string.IsNullOrWhiteSpace(logradouro) || logradouro.Length < 3)
            return "Logradouro muito curto.";

        string url = $"https://viacep.com.br/ws/{uf}/{cidade}/{logradouro}/json/";

        try
        {
            HttpResponseMessage response = await client.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                string jsonResponse = await response.Content.ReadAsStringAsync();

                // A busca por logradouro SEMPRE retorna um Array []
                var enderecos = JsonSerializer.Deserialize<List<EnderecoViaCep>>(jsonResponse);

                if (enderecos != null && enderecos.Count > 0)
                {
                    return enderecos[0].cep;
                }

                return "00000000";
            }

            _logger.LogInformation($"VIACEP ERROR: Erro ao obter CEP: {response.StatusCode} {response.Content.Headers}");
            return "00000000";
        }
        catch (Exception ex)
        {
            _logger.LogInformation($"VIACEP ERROR: Erro ao obter CEP: {ex}");
            return "00000000";
        }
    }
}

// Classe para mapear o retorno do ViaCEP
public class EnderecoViaCep
{
    public string cep { get; set; }
    public string logradouro { get; set; }
    public string bairro { get; set; }
    public string localidade { get; set; }
    public string uf { get; set; }
}