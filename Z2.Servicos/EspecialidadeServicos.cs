using Microsoft.Extensions.Caching.Memory;
using Z1.Model;
using Z3.DataAccess;

namespace Z2.Servicos
{
    public interface IEspecialidadeServicos
    {
        public Task<int?> Cadastro(EspecialidadeModel model);
        public Task<int?> Cadastro(TiposModel model);
        public Task Deletar(int id);
        public Task<List<EspecialidadeModel>> Listar(EspecialidadeModel model);
        public Task<EspecialidadeModel> Obter(int id);
        public Task<List<TiposModel>> ListarAreas();
        public Task<List<EspecialistaModel>> ListarEspecialistas(int? areaId);
    }
    public class EspecialidadeServicos : IEspecialidadeServicos
    {
        private readonly IEspecialidadeDataAccess _daEspecialidade;
        private readonly IMemoryCache _cache;

        public EspecialidadeServicos(IEspecialidadeDataAccess daEspecialidade, IMemoryCache cache)
        {
            _daEspecialidade = daEspecialidade;
            _cache = cache;
        }

        private static string KeyEspecialidades() => "especialidades";
        private static string KeyAreas() => "areas";

        public async Task<int?> Cadastro(EspecialidadeModel model)
        {
            if (!model.ID.HasValue)
            {
                return await _daEspecialidade.InserirEspecialidade(model);
            }
            await _daEspecialidade.Atualizar(model);

            _cache.Remove(KeyEspecialidades());
            return model.ID;
        }

        public async Task<int?> Cadastro(TiposModel model)
        {
            if (!model.ID.HasValue)
            {
                return await _daEspecialidade.InserirArea(model);
            }
            await _daEspecialidade.Atualizar(model);

            _cache.Remove(KeyAreas());
            return model.ID;
        }

        public async Task Deletar(int id)
        {
            await _daEspecialidade.Deletar(id);
            _cache.Remove(KeyEspecialidades());
        }

        public async Task<List<EspecialidadeModel>> Listar(EspecialidadeModel model)
        {
            if(_cache.TryGetValue(KeyEspecialidades(), out List<EspecialidadeModel>? lst))
                return lst;

            var especialidades = await _daEspecialidade.Listar(model);
            _cache.Set(KeyEspecialidades(), especialidades, TimeSpan.FromDays(15));
            return especialidades;
        }

        public async Task<List<TiposModel>> ListarAreas()
        {
            if (_cache.TryGetValue(KeyAreas(), out List<TiposModel>? lst))
                return lst;

            var areas = await _daEspecialidade.ListarAreas();
            _cache.Set(KeyAreas(), areas, TimeSpan.FromDays(15));
            return areas;
        }

        public async Task<List<EspecialistaModel>> ListarEspecialistas(int? areaId)
        {
            return await _daEspecialidade.ListarEspecialistas(areaId);
        }

        public async Task<EspecialidadeModel> Obter(int id)
        {
            EspecialidadeModel model = new();
            List<EspecialidadeModel> lst = await Listar(model);

            return lst.Where(x => x.ID == id).SingleOrDefault() ?? new();
        }
    }
}
