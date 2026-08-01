using Microsoft.Extensions.Caching.Memory;
using Z1.Model;
using Z1.Model.APIs;
using Z3.DataAccess;

namespace Z2.Servicos
{
    public interface IBairroServicos
    {
        Task<List<BairroModel>> ListarBairrosDrop(int congregacaoId);
        Task<int?> Cadastro(BairroModel model);
        Task Deletar(int id);
        Task<BairroModel> Obter(int id);
    }


    public class BairroServicos : IBairroServicos
    {
        private readonly IBairroDataAccess _daBairro;
        private readonly IMemoryCache _cache;
        private static string KeyListaBairros() => $"lista_bairros";

        public BairroServicos(IBairroDataAccess daBairro, IMemoryCache cache)
        {
            _daBairro = daBairro;
            _cache = cache;
        }

        public async Task<int?> Cadastro(BairroModel model)
        {
            if (model.ID.HasValue)
            {
                await _daBairro.Atualizar(model);
                _cache.Remove(KeyListaBairros());
                return model.ID.Value;
            }

            model.CongregacaoID = 1;
            var id = await _daBairro.Inserir(model);
            _cache.Remove(KeyListaBairros());

            return id;
        }

        public async Task Deletar(int id)
        {
            await _daBairro.Deletar(id);
            _cache.Remove(KeyListaBairros());
        }

        public async Task<List<BairroModel>> ListarBairrosDrop(int congregacaoId)
        {
            if (_cache.TryGetValue(KeyListaBairros(), out List<BairroModel>? cached))
                return cached;

            var lst = await _daBairro.ListarBairrosDrop(congregacaoId);
            _cache.Set(KeyListaBairros(), lst, TimeSpan.FromHours(12));

            return lst;
        }

        public async Task<BairroModel> Obter(int id)
        {
            var lst = await ListarBairrosDrop(1);

            var ret = lst.Where(x => x.ID == id).FirstOrDefault();

            return ret ?? new();
        }
    }
}
