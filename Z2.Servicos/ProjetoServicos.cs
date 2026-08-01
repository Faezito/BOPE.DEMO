using Microsoft.Extensions.Caching.Memory;
using Z3.DataAccess;
using Z4.Bibliotecas.Exceptions;

namespace Z1.Model
{
    public interface IProjetoServicos
    {
        Task<List<ProjetoModel>> Listar(int? id);
        Task<ProjetoModel> Obter(int id);
        Task Cadastro(ProjetoModel model);
        Task Deletar(ProjetoModel model);
    }

    public class ProjetoServicos : IProjetoServicos
    {
        private readonly IProjetoDataAccess _projeto;
        private readonly IUsuarioDataAccess _usuario;
        private readonly IMemoryCache _cache;
        private static string KeyLista() => $"lista_projetos";

        public ProjetoServicos(IProjetoDataAccess Projeto, IUsuarioDataAccess usuario, IMemoryCache cache)
        {
            _projeto = Projeto;
            _usuario = usuario;
            _cache = cache;
        }

        public async Task Cadastro(ProjetoModel model)
        {
            if (model.PROJETOID.HasValue)
            {
                await _projeto.Atualizar(model);
            }
            else
            {
                await _projeto.Inserir(model);
            }
            _cache.Remove(KeyLista());
        }

        public async Task Deletar(ProjetoModel model)
        {
            var usuarios = await _usuario.Listar(model.PROJETOID.Value, null);
            if (usuarios.Count() > 0)
            {
                List<string>? usuariosNomes = usuarios.Select(x => x.NomeCompleto).ToList();
                throw new ListException("Não é possível excluir Projetos que contém pessoas participando", usuariosNomes);
            }

            await _projeto.Deletar(model);
            _cache.Remove(KeyLista());
        }

        public async Task<List<ProjetoModel>> Listar(int? id)
        {
            if (_cache.TryGetValue(KeyLista(), out List<ProjetoModel>? cached))
                return cached;

            var lst = await _projeto.Listar(id);
            _cache.Set(KeyLista(), lst, TimeSpan.FromDays(15));

            return lst ?? new();
        }

        public async Task<ProjetoModel> Obter(int id)
        {
            var lst = await Listar(id);
            var projeto = lst.SingleOrDefault();
            
            return projeto ?? new();
        }
    }
}
