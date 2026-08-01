using Microsoft.Extensions.Caching.Memory;
using Z1.Model.APIs;
using Z3.DataAccess;

namespace Z2.Servicos
{
    public interface IDevUpdateServicos
    {
        Task<int?> Cadastrar(DevToolsUpdateModel chamado);
        Task<List<DevToolsUpdateModel>> Listar();
        Task Deletar(int id);
    }

    public class DevUpdateServicos : IDevUpdateServicos
    {
        private readonly IDevUpdateDataAccess _dataAccess;
        private readonly IMemoryCache _memoryCache;

        public DevUpdateServicos(IDevUpdateDataAccess dataAccess, IMemoryCache memoryCache)
        {
            _dataAccess = dataAccess;
            _memoryCache = memoryCache;
        }


        public Task<int?> Cadastrar(DevToolsUpdateModel chamado)
        {
            if (chamado.id.HasValue)
            {
                return _dataAccess.Atualizar(chamado);
            }
            return _dataAccess.Inserir(chamado);
        }

        public async Task<List<DevToolsUpdateModel>> Listar()
        {
            return await _dataAccess.Listar();
        }

        public async Task Deletar(int id)
        {
            await _dataAccess.Deletar(id);
        }
    }
}