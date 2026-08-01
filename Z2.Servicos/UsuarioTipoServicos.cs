using Amazon.Runtime.Internal.Util;
using Microsoft.Extensions.Caching.Memory;
using Z1.Model;
using Z3.DataAccess;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;

namespace Z2.Servicos
{
    public interface IUsuarioTipoServicos
    {
        // TIPOS
        Task<List<TiposModel>> ListarTipos(int? usuarioId);
        Task<TiposModel?> ObterTipo(int? tipoId);
        Task CadastrarTipo(TiposModel model);
        Task DeletarTipo(TiposModel model);

        // SITUAÇÕES
        Task<List<TiposModel>> ListarStatusCivis();
        Task<List<TiposModel>> ListarSituacoes();
        Task<int?> CadastroSituacao(TiposModel model);

    }
    public class UsuarioTipoServicos : IUsuarioTipoServicos
    {
        #region CTOR E DI
        private readonly IUsuarioTipoDataAccess _usuarioTipoDataAccess;
        private readonly IUsuarioServicos _seUsuario;
        private readonly IMemoryCache _cache;

        public UsuarioTipoServicos(IUsuarioTipoDataAccess usuarioTipoDataAccess, IUsuarioServicos daUsuario, IMemoryCache cache)
        {
            _usuarioTipoDataAccess = usuarioTipoDataAccess;
            _seUsuario = daUsuario;
            _cache = cache;
        }
        #endregion

        private static string KeySituacoes() => "situacoes_usuarios";
        private static string KeyUsuariosTipos() => "usuarios_tipos";

        public async Task<List<TiposModel>> ListarTipos(int? usuarioId)
        {
            var usuario = await _seUsuario.Obter(new UsuarioRQModel { PessoaID = usuarioId }) 
                ?? throw new Exception("Erro: Usuário não encontrado");
            var usuarioTipoId = usuario.TipoID;

            if(_cache.TryGetValue(KeyUsuariosTipos(), out List<TiposModel>? cache))
                return cache.Where(x => usuarioTipoId == null || x.ID >= usuarioTipoId).ToList();

            var tipos = await _usuarioTipoDataAccess.ListarTipos();
            _cache.Set(KeyUsuariosTipos(), tipos, TimeSpan.FromDays(30));

            tipos = tipos.Where(x => usuarioTipoId == null || x.ID >= usuarioTipoId).ToList();
            return tipos;
        }

        public async Task<TiposModel?> ObterTipo(int? tipoId)
        {
            var lst = await _usuarioTipoDataAccess.ListarTipos();
            return lst.Where(x => x.ID == tipoId).SingleOrDefault();
        }

        public async Task CadastrarTipo(TiposModel model)
        {
            await _usuarioTipoDataAccess.InserirTipo(model);
            _cache.Remove(KeyUsuariosTipos());
        }

        public async Task DeletarTipo(TiposModel model)
        {
            UsuarioRQModel usuario = new();
            usuario.TipoID = model.ID;

            var ret = await _seUsuario.Listar(usuario);
            if (ret.Count() > 0)
            {
                throw new Exception("Não é possivel deletar Categorias que contém usuários.");
            }

            await _usuarioTipoDataAccess.DeletarTipo(model);
            _cache.Remove(KeyUsuariosTipos());
        }

        public async Task<List<TiposModel>> ListarSituacoes()
        {
            if (_cache.TryGetValue(KeySituacoes(), out List<TiposModel>? cache))
                return cache;

            var lst = await _usuarioTipoDataAccess.ListarSituacoes();
            _cache.Set(KeySituacoes(), lst, TimeSpan.FromDays(1));

            return lst;
        }

        public async Task<int?> CadastroSituacao(TiposModel model)
        {
            if (model.ID.HasValue)
            {
                _cache.Remove(KeySituacoes());
                return await _usuarioTipoDataAccess.AtualizarSituacao(model);
            }

            _cache.Remove(KeySituacoes());
            return await _usuarioTipoDataAccess.NovaSituacao(model);
        }

        public async Task<List<TiposModel>> ListarStatusCivis()
        {
            List<TiposModel> lista = new List<TiposModel> {
                    new TiposModel { ID = 1, Descricao = "Solteiro(a)" },
                    new TiposModel { ID = 2, Descricao = "Casado(a)" },
                    new TiposModel { ID = 3, Descricao = "União Estável" },
                    new TiposModel { ID = 4, Descricao = "Divorciado(a)" },
                    new TiposModel { ID = 5, Descricao = "Viúvo(a)" }
                };
            return lista;
        }

    }
}