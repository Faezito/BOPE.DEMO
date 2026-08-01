using BOPE.Extensions;
using BOPE.Libraries.Filtros;
using BOPE.Libraries.Login;
using BOPE.Libraries.Sessao;
using BOPE.Libraries.Validacoes;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Z1.Model;
using Z2.Services.Externo;
using Z2.Servicos;
using Z4.Bibliotecas;

namespace BOPE.Controllers
{
    [Autorizacoes]
    #region Construtor
    public class UsuarioController : Controller
    {
        private readonly IUsuarioServicos _seUsuario;
        private readonly IEnderecoServicos _seEndereco;
        private readonly IEmailServicos _emailServicos;
        private readonly Sessao _sessao;
        private readonly LoginUsuario _login;
        private readonly ICloudinaryServicos _cloudinary;
        private readonly IInteressadoServicos _interessado;
        private readonly IViaCepServicos _cep;

        public UsuarioController(
            IUsuarioServicos seUsuario,
            IEmailServicos emailServicos,
            Sessao sessao,
            LoginUsuario login,
            IEnderecoServicos seEndereco,
            ICloudinaryServicos cloudinary,
            IInteressadoServicos interessado,
            IViaCepServicos cep
            )
        {
            _seUsuario = seUsuario;
            _emailServicos = emailServicos;
            _sessao = sessao;
            _login = login;
            _seEndereco = seEndereco;
            _cloudinary = cloudinary;
            _interessado = interessado;
            _cep = cep;
        }
        #endregion

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Cadastro(int? id, bool? senhaTemporaria, UsuarioModel? user = null)
        {
            try
            {
                var usuario = user ?? await _seUsuario.Obter(new UsuarioRQModel { PessoaID = id.Value }) ?? new();

                usuario.SenhaTemporaria = senhaTemporaria ?? false;
                return View(usuario);
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Cadastro(UsuarioCadastroModel model)
        {
            try
            {
                if (model.PessoaID.HasValue)
                {
                    ModelState.Remove("Bairro");
                    if(this.User.GetUserId() == model.PessoaID)
                    {
                        ModelState.Remove("TipoID");
                        model.TipoID = this.User.GetUserTipoId();
                    }
                }

                ModelStateHelper.ValidarModelState(ModelState);

                bool digitouSenha = string.IsNullOrWhiteSpace(model.Senha) ? false : true;
                bool interessado = model.interessadoId.HasValue ? true : false;
                bool trocouSenha = false;

                model.UsuarioLogado = this.User.GetUserId();

                model.DadosPadrao();
                model.Normalizar();
                model.NormalizaEndereco();

                model.EnviaSenhaPorEmail = model.TipoID <= 5 && !digitouSenha;

                if (model.PessoaID.HasValue)
                {
                    var usuario = await _seUsuario.Obter(new UsuarioRQModel { PessoaID = model.PessoaID });
                    if (!string.IsNullOrWhiteSpace(model.Senha) && usuario.Senha != model.Senha)
                    {
                        model.SenhaTemporaria = false;
                        trocouSenha = true;
                    }
                }

                var pessoaId = interessado ? await _seUsuario.Integrar(model) : await _seUsuario.Cadastrar(model);

                if (trocouSenha == true)
                {
                    await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                    HttpContext.Session.Clear();
                    var mensagem = "Senha alterada com sucesso, será necessário efetuar o login novamente com a nova senha.";
                    return Json(new { success = true, redirectUrl = Url.Action("Login", "Home"), detail = mensagem });
                }

                if (interessado) return Json(new { success = true, redirectUrl = Url.Action("Index", "Interessado") });

                if (model.Empresa == true)
                {
                    return Json(new { success = true, redirectUrl = Url.Action("Cadastro", "PessoaJuridica", new { id = model.PessoaID }), pergunta = true });
                }

                if (model.TipoID == 20)
                {
                    return Json(new { success = true, redirectUrl = Url.Action("Usuarios", "Admin", new { rotaId = 2 }), pergunta = true });
                }

                return Json(new { success = true, redirectUrl = Url.Action("Usuarios", "Admin", new { rotaId = 1 }), pergunta = true });

            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpGet]
        [ValidateHttpRefererAttributes]
        public async Task<IActionResult> Editar(int pessoaId, UsuarioModel? user = null)
        {
            try
            {
                var usuario = new UsuarioModel();
                usuario = user != null && user.interessadoId.HasValue ? user : await _seUsuario.Obter(new UsuarioRQModel { PessoaID = pessoaId }) ?? new();
                usuario.Senha = null;
                return View(usuario);
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message, statusCode: StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost]
        public async Task<IActionResult> ListarUsuarios(UsuarioRQModel model, int? rotaId, int pagina = 1, int quantidade = 10)
        {
            model.UsuarioTipoID = this.User.GetUserTipoId();

            switch (rotaId)
            {
                case null: // se for null, listará os usuários
                    model.TipoIDs = "-1,1,2,3,4,5,10,15,30";
                    break;
                case 1: // Usuários do sistema
                    model.TipoIDs = "-1,1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,30";
                    break;
                case 2: // Estudantes
                    model.TipoID = 20;
                    break;
                default:
                    break;
            }

            PaginacaoModel<UsuarioModel> usuarios = await _seUsuario.ListarPaginado(model, pagina, quantidade);
            usuarios.RotaId = rotaId ?? 2;

            return PartialView("_TabelaUsuarios", usuarios);
        }

        [HttpPost]
        public async Task<IActionResult> UsuarioDetalhes(int id)
        {
            try
            {
                var usuario = await _seUsuario.Obter(new UsuarioRQModel { PessoaID = id, UsuarioTipoID = this.User.GetUserTipoId() });
                if (usuario == null) throw new Exception("Usuário não encontrado.");
                usuario.Senha = null;
                return PartialView("_ModalUsuario", usuario);
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeletarUsuario(int id)
        {
            try
            {
                UsuarioModel usuario = new UsuarioModel
                {
                    DataDeletado = DateTime.Now,
                    PessoaID = id,
                    UsuarioLogado = this.User.GetUserId(),
                    DataAlteracao = DateTime.Now
                };

                await _seUsuario.Deletar(usuario);
                return Json(new { success = true, detail = "Deletado com sucesso!" });
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeletarImagem(UsuarioCadastroModel model)
        {
            try
            {
                bool result = false;

                if (model.FotoPerfilPublicID != null && model.PessoaID.HasValue)
                    result = await _cloudinary.DeletarImagem(model.FotoPerfilPublicID);
                await _seUsuario.DeletarImagem(model.PessoaID.Value);

                return Json(new { success = true, reloadPage = true });
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> ResetarSenha(int id)
        {
            try
            {
                await _seUsuario.AtualizarSenha(new UsuarioModel
                {
                    Senha = KeyGenerator.GetUniqueKey(6),
                    PessoaID = id,
                    UsuarioLogado = this.User.GetUserId()
                });

                return Json(new
                {
                    success = true,
                    redirectUrl = Url.Action("Usuarios", "Admin", new { rotaId = 1 }),
                    detail = "A nova senha temporária foi enviada para o e-mail cadastrado."
                });
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GerarPDF(UsuarioRQModel model, int? rotaId)
        {
            try
            {
                var titulo = "Listagem de usuários";

                switch (rotaId)
                {
                    case null: // se for null, listará os usuários
                        model.TipoIDs = "-1,1,2,3,4,5,10,15,30";
                        break;
                    case 1: // Usuários do sistema
                        model.TipoIDs = "-1,1,2,3,4,5,10,15,30";
                        break;
                    case 2: // Estudantes
                        model.TipoID = 20;
                        titulo = "Listagem de alunos";
                        break;
                    default:
                        break;
                }

                var usuarios = await _seUsuario.Listar(model);

                var pdf = PDFExtensions.GerarTabelaPDF(
                     usuarios,
                     titulo,
                     colunas:
                     [
                        ("Nome", x => x.NomeCompleto),
                        ("Idade", x => x.DataNascimento.CalcularIdadeString()),
                        ("Telefone", x => x.Telefone),
                        ("Endereço", x =>
                        {
                            var endereco = x.Enderecos?.FirstOrDefault(e => e.TipoID == 1);
                            return endereco?.EnderecoReduzido ?? "Sem endereço cadastrado";
                        })
                     ]
                );
                return File(pdf, "application/pdf", $"Usuarios_lista.pdf");
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }
    }
}
