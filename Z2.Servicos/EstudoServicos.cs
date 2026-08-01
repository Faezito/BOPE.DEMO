using Microsoft.Extensions.Caching.Memory;
using Z3.DataAccess;
using Z4.Bibliotecas.Exceptions;

namespace Z1.Model
{
    public interface IEstudoServicos
    {
        Task<List<EstudoModel>> Listar(int? id);
        Task<EstudoModel> Obter(int id);
        Task Cadastro(EstudoModel model);
        Task InserirDiasDeEstudo(DiasEstudoModel model);
        Task LimparDiasDeEstudo(int pessoaId);
        Task<List<DiasEstudoModel>> ListarDiasDeEstudoDaPessoa(int pessoaId);
        Task<List<DiasEstudoModel>> ListarDiasDeEstudo();
        Task AtualizarDias(UsuarioModel model, int pessoaId);
        Task Deletar(EstudoModel model);
    }

    public class EstudoServicos : IEstudoServicos
    {
        private readonly IEstudoDataAccess _estudo;
        private readonly IUsuarioDataAccess _usuario;
        private readonly IMemoryCache _cache;
        private static string KeyLista() => $"lista_estudos";

        public EstudoServicos(IEstudoDataAccess estudo, IUsuarioDataAccess usuario, IMemoryCache cache)
        {
            _estudo = estudo;
            _usuario = usuario;
            _cache = cache;
        }

        public async Task Cadastro(EstudoModel model)
        {
            await _estudo.Inserir(model);
            _cache.Remove(KeyLista());
        }

        public async Task InserirDiasDeEstudo(DiasEstudoModel model)
        {
            await _estudo.InserirDiasDeEstudo(model);
        }

        public async Task LimparDiasDeEstudo(int pessoaId)
        {
            await _estudo.LimparDiasDeEstudo(pessoaId);
        }

        public async Task<List<EstudoModel>> Listar(int? id)
        {
            if (_cache.TryGetValue(KeyLista(), out List<EstudoModel>? cached))
                return cached;

            var lst = await _estudo.Listar(id);
            _cache.Set(KeyLista(), lst, TimeSpan.FromDays(5));

            return lst ?? new();
        }

        public async Task<List<DiasEstudoModel>> ListarDiasDeEstudoDaPessoa(int pessoaId)
        {
            return await _estudo.ListarDiasDeEstudoDaPessoa(pessoaId);
        }

        public async Task<EstudoModel> Obter(int id)
        {
            var lst = await _estudo.Listar(id);
            var estudo = lst.SingleOrDefault();

            return estudo ?? new();
        }

        public async Task AtualizarDias(UsuarioModel model, int pessoaId)
        {
            DiasEstudoModel dias = new();
            if (model.DiasEstudoIDs != null && model.DiasEstudoIDs.Length > 0)
            {
                await _estudo.LimparDiasDeEstudo(pessoaId);
                foreach (int dia in model.DiasEstudoIDs)
                {
                    dias.PessoaID = pessoaId;
                    dias.DiaID = dia;
                    await _estudo.InserirDiasDeEstudo(dias);
                }
            }
        }

        public async Task Deletar(EstudoModel model)
        {
            var usuarios = await _usuario.Listar(null, model.ESTUDOID.Value);
            if (usuarios.Count() > 0)
            {
                List<string>? usuariosNomes = usuarios.Select(x => x.NomeCompleto).ToList();
                throw new ListException("Não é possível excluir Estudos que contém pessoas participando", usuariosNomes);
            }

            await _estudo.Deletar(model);
            _cache.Remove(KeyLista());
        }

        public async Task<List<DiasEstudoModel>> ListarDiasDeEstudo()
        {
            return await _estudo.ListarDiasDeEstudo();
        }
    }
}
