using CloudinaryDotNet.Core;
using Microsoft.Extensions.Caching.Memory;
using System.Transactions;
using Z1.Model;
using Z2.Services.Externo;
using Z3.DataAccess;

namespace Z2.Servicos
{

    public interface IInteressadoServicos
    {
        Task<List<InteressadoModel>> Listar(UsuarioRQModel model);
        Task<int?> Cadastrar(InteressadoCadastroModel model);
        Task Deletar(int id);
        Task<InteressadoModel> Obter(int? id);
        Task<EnderecoModel> ObterEndereco(int pessoaId);
    }

    public class InteressadoServicos : IInteressadoServicos
    {
        #region CTOR E DI

        private readonly IUsuarioDataAccess _daUsuario;
        private readonly IInteressadoDataAccess _interessado;
        private readonly IEnderecoDataAccess _daEndereco;
        private readonly IEstudoServicos _estudo;
        private readonly ICloudinaryServicos _cloudinary;
        private readonly IMemoryCache _cache;
        private readonly IViaCepServicos _cep;
        private readonly IEmailServicos _email;


        public InteressadoServicos
            (IUsuarioDataAccess daUsuario,
            IEnderecoDataAccess daEndereco,
            IEstudoServicos estudo,
            IInteressadoDataAccess interessado,
            ICloudinaryServicos cloudinary,
            IMemoryCache cache,
            IViaCepServicos cep,
            IEmailServicos email
            )
        {
            _daUsuario = daUsuario;
            _daEndereco = daEndereco;
            _estudo = estudo;
            _interessado = interessado;
            _cloudinary = cloudinary;
            _cache = cache;
            _cep = cep;
            _email = email;
        }

        #endregion

        private static string KeyListaInteressados() => "lista_interessados";

        public async Task<int?> Cadastrar(InteressadoCadastroModel model)
        {
            int? pessoaId;
            int? enderecoId;

            InteressadoModel usuario = model.Clone();
            usuario.DataAlteracao = DateTime.Now;
            usuario.Usuario = model.Usuario.ToLower().Trim();

            EnderecoModel endereco = EnderecoModel.ExtrairEndereco(usuario.PessoaID, model);

            if (string.IsNullOrWhiteSpace(endereco.CEP) || endereco.CEP == "00000000")
            {
                endereco.CEP = await _cep.EncontrarCEP(endereco.UF, endereco.Cidade, endereco.Rua);
            }

            using (var scope = new TransactionScope(TransactionScopeOption.Required, TransactionScopeAsyncFlowOption.Enabled))
            {
                try
                {
                    pessoaId = await _interessado.Adicionar(usuario);

                    endereco.PessoaID = pessoaId;
                    enderecoId = await _interessado.InserirEndereco(endereco);

                    await _email.EnviarInteressadoPorEmail(model);
                    scope.Complete();
                }
                catch (Exception ex)
                {
                    scope.Dispose();
                    throw ex;
                }
            }

            _cache.Remove(KeyListaInteressados());
            return pessoaId;
        }

        public async Task Deletar(int id)
        {
            using (var scope = new TransactionScope(TransactionScopeOption.Required, TransactionScopeAsyncFlowOption.Enabled))
            {
                try
                {
                    InteressadoModel model = await Obter(id);

                    await _interessado.Deletar(id, null);
                    await _interessado.DeletarEndereco(id);

                    if (!string.IsNullOrWhiteSpace(model.FotoPerfilPublicID))
                    {
                        await _cloudinary.DeletarImagem(model.FotoPerfilPublicID);
                    }

                    _cache.Remove(KeyListaInteressados());
                    scope.Complete();
                }
                catch (Exception)
                {
                    scope.Dispose();
                    throw;
                }
            }
        }

        public async Task<List<InteressadoModel>> Listar(UsuarioRQModel model)
        {
            if (_cache.TryGetValue(KeyListaInteressados(), out List<InteressadoModel>? cache))
                return cache;

            List<InteressadoModel> interessados = await _interessado.ListarInteressados(model);
            List<EnderecoModel> enderecos = await _interessado.ListarEnderecos();

            foreach (var usuario in interessados)
            {
                EnderecoModel endereco = enderecos.Where(x => x.PessoaID == usuario.PessoaID).FirstOrDefault() ?? new();
                usuario.Enderecos.Add(endereco);
            }

            _cache.Set(KeyListaInteressados(), interessados, TimeSpan.FromHours(6));
            return interessados ?? new();
        }

        public async Task<InteressadoModel> Obter(int? id)
        {
            UsuarioRQModel model = new() { PessoaID = id };
            var lst = await Listar(model);
            var interessado = lst.Where(x => x.PessoaID == id).SingleOrDefault();
            return interessado ?? new();
        }

        public async Task<EnderecoModel> ObterEndereco(int pessoaId)
        {
            return await _interessado.ObterEndereco(pessoaId);
        }
    }

}