using Microsoft.Extensions.Caching.Memory;
using Z1.Model.APIs;
using Z3.DataAccess.Externo;

namespace Z2.Services.Externo
{
    public interface IAPIsServicos
    {
        Task<APIModel> Obter(int? id, int? cod);
        Task<int?> Cadastro(APIModel model);
        Task Deletar(int id);
        Task<List<APIModel>> Listar(int? id);
    }

    public class APIsServicos : IAPIsServicos
    {
        private readonly IAPIsDataAccess _apis;
        private readonly IMemoryCache _cache;

        public APIsServicos(IAPIsDataAccess apis, IMemoryCache cache)
        {
            _apis = apis;
            _cache = cache;
        }

        private static string KeyAPIs() => "api";

        public async Task<int?> Cadastro(APIModel model)
        {
            int? APIid = null;

            if (model.ID == null)
            {
                APIid = await _apis.Inserir(model);
                return APIid;
            }
            await _apis.Atualizar(model);
            _cache.Remove(KeyAPIs());
            return APIid;
        }

        public async Task Deletar(int id)
        {
            await _apis.Deletar(id);
            _cache.Remove(KeyAPIs());
        }

        public async Task<List<APIModel>> Listar(int? id)
        {
            if (_cache.TryGetValue(KeyAPIs(), out List<APIModel>? cached))
                return cached;

            var lst = await _apis.Listar(id);
            _cache.Set(KeyAPIs(), lst, TimeSpan.FromHours(12));

            return lst ?? new();
        }

        public async Task<APIModel> Obter(int? id, int? cod)
        {
            var api = await _apis.Obter(id, cod);
            return api ?? new();
        }
    }
}
