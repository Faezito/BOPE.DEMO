using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Z1.Model;
using Z1.Model.APIs;
using Z2.Services.Externo;
using Z2.Servicos.Lib;

namespace Z2.Servicos.Externo
{
    public interface IDevToolsServicos
    {
        Task<List<ChamadoModel>> ListarChamados();
        Task InserirChamado(DevToolsChamadoModel model);

        // UPDATES
        Task<List<DevToolsUpdateModel>> ListarAtualizacoes();
        Task<DevToolsUpdateModel> ObterAtualizacao(int id);
        Task Cadastro(DevToolsUpdateModel att);
        Task DeletarAtualizacao(string id);
    }

    public class DevToolsServicos : IDevToolsServicos
    {
        private readonly IClientFactoryPost _post;
        private readonly IClientFactoryGet _get;
        private readonly IClientFactoryDelete _delete;
        private readonly IClientFactoryPut _put;
        private readonly IMemoryCache _cache;
        private readonly ILogger<DevToolsServicos> _logger;

        private static string KeyListaUpdates() => $"notas_de_atualizacao";
        private static string KeyChamados() => $"chamados";

        public DevToolsServicos(IClientFactoryPost post, IClientFactoryGet get, IClientFactoryDelete delete, IClientFactoryPut put, IMemoryCache cache, ILogger<DevToolsServicos> logger)
        {
            _post = post;
            _get = get;
            _delete = delete;
            _put = put;
            _cache = cache;
            _logger = logger;
        }

        public async Task<List<ChamadoModel>> ListarChamados()
        {
            if (_cache.TryGetValue(KeyChamados(), out List<ChamadoModel>? cached))
                return cached;

            try
            {
                var lst = await _get.Get<List<ChamadoModel>>("/chamados/Listar?sistemaId=2", 151);

                _cache.Set(KeyChamados(), lst, TimeSpan.FromHours(4));

                return lst ?? new List<ChamadoModel>();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task InserirChamado(DevToolsChamadoModel model)
        {
            try
            {
                await _post.Post("/chamados/Cadastrar", model, 151);
                _cache.Remove(KeyChamados());
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<DevToolsUpdateModel>> ListarAtualizacoes()
        {
            _logger.LogInformation("ListarAtualizacoes: Iniciando");

            if (_cache.TryGetValue(KeyListaUpdates(), out List<DevToolsUpdateModel>? cached))
            {
                _logger.LogInformation("ListarAtualizacoes: Obtido no cache");
                return cached;
            }

            try
            {
                var lst = await _get.Get<List<DevToolsUpdateModel>>("/updates/Listar/2", 151) ?? new();

                _logger.LogInformation("ListarAtualizacoes: Obtido da API");
                _cache.Set(KeyListaUpdates(), lst, TimeSpan.FromDays(30));
                return lst;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ListarAtualizacoes: Erro ao obter da API");
                return new List<DevToolsUpdateModel>();
            }
        }

        public async Task<DevToolsUpdateModel> ObterAtualizacao(int id)
        {
            try
            {
                var att = await _get.Get<DevToolsUpdateModel>($"/updates/Obter/{id}", 151);
                return att ?? new DevToolsUpdateModel();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task Cadastro(DevToolsUpdateModel att)
        {
            try
            {
                if (att.id.HasValue)
                {
                    await _put.Put<DevToolsUpdateModel>("/updates/Editar", att, 151);
                }
                else
                {
                    await _post.Post<DevToolsUpdateModel>("/updates/Inserir", att, 151);
                }
                _cache.Remove(KeyListaUpdates());
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task DeletarAtualizacao(string id)
        {
            await _delete.Delete<object>($"/updates/Deletar?id={id}", apiId: 151);
            _cache.Remove(KeyListaUpdates());
        }
    }
}
