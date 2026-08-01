using BOPE.Libraries.Login;
using CloudinaryDotNet.Core;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Transactions;
using Z1.Model;
using Z2.Services.Externo;
using Z3.DataAccess;
using bC = BCrypt.Net.BCrypt;

namespace Z2.Servicos
{
    public interface IUsuarioServicos
    {
        Task<List<UsuarioModel>> Listar(UsuarioRQModel model);
        Task<List<UsuarioModel>> ListarAniversariantes();
        Task<List<UsuarioModel>> ListarDrop(int? tipoID, string nome);
        Task<PaginacaoModel<UsuarioModel>> ListarPaginado(UsuarioRQModel model, int pagina, int quantidade);
        Task<int?> Cadastrar(UsuarioCadastroModel model);
        Task<int?> Integrar(UsuarioModel model);
        Task Deletar(UsuarioModel model);
        Task<UsuarioModel?> Obter(UsuarioRQModel model);
        Task<UsuarioModel> Login(string? usuario, string Senha);
        Task AtualizarSenha(UsuarioModel model);
        Task AtualizarSessao(int usuarioId);
        Task DeletarImagem(int pessoaId);
    }

    public class UsuarioServicos : IUsuarioServicos
    {
        #region Construtor-DI
        private readonly IUsuarioDataAccess _daUsuario;
        private readonly IEnderecoDataAccess _daEndereco;
        private readonly IEstudoServicos _estudo;
        private readonly IInteressadoServicos _interessado;
        private readonly IPessoaJuridicaDataAccess _pj;
        private readonly IProfessorDataAccess _professor;
        private readonly ICloudinaryServicos _cloudinary;
        private readonly IMemoryCache _cache;
        private readonly ILogger<UsuarioServicos> _logger;
        private readonly IEmailServicos _email;
        private readonly IPresencaDataAccess _presenca;

        public UsuarioServicos(IUsuarioDataAccess daUsuario,
            IEnderecoDataAccess daEndereco,
            IEstudoServicos estudo,
            IInteressadoServicos interessado,
            IPessoaJuridicaDataAccess pj,
            IProfessorDataAccess professor,
            ICloudinaryServicos cloudinary,
            IMemoryCache cache,
            ILogger<UsuarioServicos> logger,
            IEmailServicos email,
            IPresencaDataAccess presenca
            )
        {
            _daUsuario = daUsuario;
            _daEndereco = daEndereco;
            _estudo = estudo;
            _interessado = interessado;
            _pj = pj;
            _professor = professor;
            _cloudinary = cloudinary;
            _cache = cache;
            _logger = logger;
            _email = email;
            _presenca = presenca;
        }
        #endregion

        private static string KeyAniversariantes() => "aniversariantes";

        public async Task AtualizarSenha(UsuarioModel model)
        {
            var usuario = await Obter(new UsuarioRQModel { Email = model.Email?.Trim().ToLower() });

            if (usuario == null) 
                throw new Exception("Nenhum usuário encontrado com o e-mail informado.");

            var senhaOriginal = usuario.Senha;

            try
            {
                var objEmail = usuario.Clone();

                var senhaNova = KeyGenerator.GetUniqueKey(6);
                usuario.Senha = bC.HashPassword(senhaNova);
                objEmail.Senha = senhaNova;

                await _daUsuario.AtualizarSenha(usuario);
                await _email.EnviarSenhaPorEmail(false, objEmail);
            }
            catch (Exception ex)
            {
                usuario.Senha = senhaOriginal;
                await _daUsuario.AtualizarSenha(usuario);
                throw new Exception("Ocorreu um erro ao enviar o e-mail. Tente novamente mais tarde.", ex);
            }
        }

        public async Task<int?> Cadastrar(UsuarioCadastroModel model)
        {
            int? pessoaId;
            int? enderecoId;

            (string? url, string? pubicId) url = (string.Empty, string.Empty);

            if (model.Foto != null)
            {
                url = await _cloudinary.UploadFotoPerfil(model.Foto, model.Usuario);
                model.FotoPerfilURL = url.url;
                model.FotoPerfilPublicID = url.pubicId;
                model.Foto = null;
            }

            UsuarioModel usuario = model.Clone();
            EnderecoModel enderecoNovo = EnderecoModel.ExtrairEndereco(null, model);

            using (var scope = new TransactionScope(TransactionScopeOption.Required, TransactionScopeAsyncFlowOption.Enabled))
            {
                try
                {

                    if (model.PessoaID.HasValue) // EDIÇÃO
                    {
                        if (!string.IsNullOrWhiteSpace(usuario.Senha))
                            usuario.Senha = bC.HashPassword(usuario.Senha);

                        pessoaId = await _daUsuario.Atualizar(usuario);
                    }
                    else // CADASTRO
                    {
                        if (string.IsNullOrWhiteSpace(model.Senha))
                        {
                            usuario.Senha = KeyGenerator.GetUniqueKey(6);
                            usuario.SenhaTemporaria = true;
                        }
                        usuario.Senha = bC.HashPassword(usuario.Senha);

                        pessoaId = await _daUsuario.Adicionar(usuario);
                        enderecoId = await _daEndereco.Inserir(enderecoNovo);
                        await _daEndereco.AtribuirEndereco(pessoaId.Value, enderecoId.Value, model.EnderecoTipoID.Value);
                    }

                    if (usuario.TipoID == 20) // 20 = aluno
                    {
                        await _daUsuario.RemoverProfessor(usuario);
                        usuario.PessoaID = pessoaId;
                        await _daUsuario.AdicionarProfessor(usuario);
                        await _estudo.AtualizarDias(usuario, pessoaId.Value);
                    }

                    if (model.EnviaSenhaPorEmail)
                        await _email.EnviarSenhaPorEmail(true, model);

                    scope.Complete();
                    return pessoaId;
                }
                catch (Exception)
                {
                    if (model.FotoPerfilPublicID != null)
                        await _cloudinary.DeletarImagem(model.FotoPerfilPublicID);

                    scope.Dispose();
                    throw;
                }
            }
        }

        public async Task Deletar(UsuarioModel model)
        {
            using (var scope = new TransactionScope(TransactionScopeOption.Required, TransactionScopeAsyncFlowOption.Enabled))
            {
                try
                {
                    var usuario = await Obter(new UsuarioRQModel { PessoaID = model.PessoaID.Value });
                    var enderecos = await _daEndereco.ListarEnderecosDoUsuario(usuario.PessoaID.Value);
                    await _daEndereco.DeletarEnderecosDaPessoa(usuario.PessoaID.Value); // Deleta os endereços da tabela de relacionamento usuario x endereço
                    foreach (var endereco in enderecos) // deleta cada endereço da tabela de endereços
                    { // TODO: Estudar forma de deletar em lote para evitar loop
                        await _daEndereco.Deletar(endereco.ID.Value);
                    }
                    await _daUsuario.RemoverProfessor(usuario);
                    await _estudo.LimparDiasDeEstudo(usuario.PessoaID.Value);
                    await _professor.LimparChamada(usuario.PessoaID.Value);
                    await _presenca.RemoverRegistro(usuario.PessoaID.Value);

                    if (!string.IsNullOrWhiteSpace(usuario.FotoPerfilPublicID))
                    {
                        await _cloudinary.DeletarImagem(usuario.FotoPerfilPublicID);
                    }
                    await _daUsuario.Deletar(model);
                    scope.Complete();
                }
                catch (Exception)
                {
                    scope.Dispose();
                    throw;
                }
            }
        }

        public async Task<List<UsuarioModel>> Listar(UsuarioRQModel model)
        {
            List<UsuarioModel> lst = await _daUsuario.Listar(model);

            var enderecos = await _daEndereco.Listar();
            var diasEstudo = await _estudo.ListarDiasDeEstudo();

            foreach (var usuario in lst)
            {
                List<EnderecoModel> enderecosDoUsuario = enderecos.Where(e => e.PessoaID == usuario.PessoaID).ToList();
                List<DiasEstudoModel> diasEstudoDoUsuario = diasEstudo.Where(d => d.PessoaID == usuario.PessoaID).ToList();

                usuario.Enderecos = enderecosDoUsuario;
                usuario.DiasEstudoIDs = diasEstudoDoUsuario.Select(d => d.DiaID).ToArray();
            }
            return lst;
        }

        public async Task<PaginacaoModel<UsuarioModel>> ListarPaginado(UsuarioRQModel model, int pagina, int quantidade)
        {
            var usuarios = await _daUsuario.ListarPaginado(model, pagina, quantidade);
            int total = usuarios.FirstOrDefault()?.TotalRegistros ?? 0;
            var enderecos = await _daEndereco.Listar();

            var diasEstudo = usuarios.Any(x=> x.TipoID == 20) ? await _estudo.ListarDiasDeEstudo() : new List<DiasEstudoModel>();

            foreach (var usuario in usuarios)
            {
                List<EnderecoModel> enderecosDoUsuario = enderecos.Where(e => e.PessoaID == usuario.PessoaID).ToList();
                List<DiasEstudoModel> diasEstudoDoUsuario = diasEstudo.Where(d => d.PessoaID == usuario.PessoaID).ToList();

                usuario.Enderecos = enderecosDoUsuario;
                usuario.DiasEstudoIDs = diasEstudoDoUsuario.Select(d => d.DiaID).ToArray();
            }

            PaginacaoModel<UsuarioModel> paginado = new()
            {
                PaginaAtual = pagina,
                Quantidade = quantidade,
                Dados = usuarios,
                Total = total
            };

            return paginado;
        }

        public async Task<UsuarioModel> Login(string? usuario, string Senha)
        {
            LoggerExtensions.LogInformation(_logger,$"Tentativa de login para o usuário: {usuario}");

            var user = await _daUsuario.Obter(null, usuario);

            if (user != null)
            {
                if (bC.Verify(Senha, user.Senha))
                {
                    List<EnderecoModel> enderecos = await _daEndereco.ListarEnderecosDoUsuario(user.PessoaID.Value);
                    foreach (var endereco in enderecos)
                    {
                        var enderecoCompleto = $"{endereco.Rua}, {endereco.Numero}, {endereco.Bairro}, {endereco.Cidade} - {endereco.Estado}, {endereco.CEP}";
                        var enderecoEncoded = Uri.EscapeDataString(enderecoCompleto);

                        user.Enderecos.Add(endereco);
                    }

                    LoggerExtensions.LogInformation(_logger, $"Login bem-sucedido para o usuário: {usuario}");
                    return user;
                }
            }

            LoggerExtensions.LogError(_logger, $"Falha no login para o usuário: {usuario}");
            return null;
        }

        public async Task<UsuarioModel?> Obter(UsuarioRQModel model)
        {
            var lst = await ListarPaginado(model, 1, 1);
            var usuarios = lst.Dados;

            if (usuarios.Count() > 1)
            {
                _logger.LogError($"Ocorreu um erro ao localizar o usuário. A consulta retornou mais de um usuário. Quantidade encontrada: {usuarios.Count()}");
                throw new Exception(
                    "Ocorreu um erro ao localizar o usuário.",
                    new Exception("A consulta retornou mais de um usuário. Quantidade encontrada: " + usuarios.Count())
                );
            }

            UsuarioModel usuario = usuarios.FirstOrDefault();

            if (usuario == null)
                return null;

            if (usuario.PessoaID.HasValue)
            {
                var empresa = await _pj.Listar(new PessoaJuridicaRQModel { PessoaID = usuario.PessoaID.Value });
                if (empresa.Count() > 0)
                    usuario.Empresa = true;
            }

            return usuario;
        }

        public async Task DeletarImagem(int pessoaId)
        {
            await _daUsuario.DeletarImagem(pessoaId);
        }

        public async Task<int?> Integrar(UsuarioModel model)
        {
            using (var scope = new TransactionScope(TransactionScopeOption.Required, TransactionScopeAsyncFlowOption.Enabled))
            {
                try
                {
                    // Cadastra usuário com os dados do interessado
                    var usuario = await MontarIntegracao(model);

                    int? pessoaId = await Cadastrar(usuario);
                    model.PessoaID = pessoaId;

                    // Deleta endereço e usuário da tabela anterior
                    await _interessado.Deletar(model.interessadoId.Value);

                    scope.Complete();
                    return model.PessoaID;
                }
                catch (Exception ex)
                {
                    scope.Dispose();
                    throw;
                }
            }
        }

        private async Task<UsuarioCadastroModel> MontarIntegracao(UsuarioModel usuario)
        {
            var usuarioJson = JsonConvert.SerializeObject(usuario);
            var usuarioNovo = JsonConvert.DeserializeObject<UsuarioCadastroModel>(usuarioJson);

            EnderecoModel enderecoOriginal = await _interessado.ObterEndereco(usuarioNovo.interessadoId.Value) ?? new();
            usuarioNovo.Bairro = enderecoOriginal.Bairro;
            usuarioNovo.CEP = enderecoOriginal.CEP;
            usuarioNovo.Rua = enderecoOriginal.Rua;
            usuarioNovo.Numero = enderecoOriginal.Numero;
            usuarioNovo.Complemento = enderecoOriginal.Complemento;
            usuarioNovo.Referencia = enderecoOriginal.Referencia;
            usuarioNovo.Cidade = enderecoOriginal.Cidade;
            usuarioNovo.Estado = enderecoOriginal.Estado;
            usuarioNovo.UF = enderecoOriginal.UF;
            usuarioNovo.Pais = enderecoOriginal.Pais;
            usuarioNovo.Regiao = enderecoOriginal.Regiao;
            usuarioNovo.TipoID = 20;
            usuarioNovo.EnderecoTipoID = 1;

            return usuarioNovo;
        }


        public async Task<List<UsuarioModel>> ListarDrop(int? tipoID, string nome)
        {
            return await _daUsuario.ListarDrop(tipoID, nome);
        }

        public async Task<List<UsuarioModel>> ListarAniversariantes()
        {
            if (_cache.TryGetValue(KeyAniversariantes(), out List<UsuarioModel>? cache))
                return cache;

            var lst = await _daUsuario.ListarAniversariantes();
            _cache.Set(KeyAniversariantes(), lst, TimeSpan.FromDays(1));

            return lst;
        }

        public async Task AtualizarSessao(int usuarioId)
        {
            await _daUsuario.AtualizarSessao(usuarioId);
        }
    }
}