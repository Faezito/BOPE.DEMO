using BOPE.Extensions;
using BOPE.Libraries.Filtros;
using BOPE.Libraries.Login;
using BOPE.Libraries.Sessao;
using BOPE.Libraries.Validacoes;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Z1.Model;
using Z2.Services.Externo;
using Z2.Servicos;

namespace BOPE.Controllers
{
    [Autorizacoes]
    public class InteressadoController : Controller
    {
        #region CTOR e DI
        private readonly IUsuarioServicos _seUsuario;
        private readonly IEmailServicos _email;
        private readonly IEnderecoServicos _seEndereco;
        private readonly ICloudinaryServicos _cloudinary;
        private readonly IInteressadoServicos _interessado;
        private readonly IViaCepServicos _cep;

        [Autorizacoes]
        [ValidateHttpRefererAttributes]
        public InteressadoController(
                IUsuarioServicos seUsuario,
                IEmailServicos email,
                Sessao sessao,
                LoginUsuario login,
                IEnderecoServicos seEndereco,
                ICloudinaryServicos cloudinary,
                IInteressadoServicos interessado,
                IViaCepServicos cep
                )
        {
            _seUsuario = seUsuario;
            _email = email;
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

        [HttpPost]
        public async Task<IActionResult> Pesquisar(UsuarioRQModel model)
        {
            try
            {
                List<InteressadoModel> lst = await _interessado.Listar(model);
                return PartialView("_TabelaInteressados", lst);
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpGet]
        [Autorizacoes(Tipos = "-1,1,2,3,4,5,6,7,8,9,10")]
        public IActionResult Cadastro()
        {
            InteressadoCadastroModel interessado = new();
            return View(interessado);
        }

        [HttpPost]
        public async Task<IActionResult> Cadastro(InteressadoCadastroModel model)
        {
            try
            {
                ModelStateHelper.ValidarModelState(ModelState);

                model.Normalizar();
                model.DadosPadrao();
                model.NormalizaEndereco();

                model.UsuarioLogado = this.User.GetUserId();
                model.Professor = this.User.GetUserName();
                model.ProfessorID = model.ProfessorID ?? this.User.GetUserId();

                #region Foto
                (string? url, string? pubicId) url = (string.Empty, string.Empty);

                if (model.Foto != null)
                {
                    url = await _cloudinary.UploadFotoPerfil(model.Foto, model.Usuario);
                    model.FotoPerfilURL = url.url;
                    model.FotoPerfilPublicID = url.pubicId;
                    model.Foto = null; // definir a foto como null para funcionar o model.clone no services
                }
                #endregion

                await _interessado.Cadastrar(model);

                if (this.User.GetUserTipoId() < 5)
                {
                    return Json(new { success = true, redirectUrl = Url.Action("Index", "Interessado") });
                }
                return Json(new { success = true, redirectUrl = Url.Action("Index", "Menu") });
            }
            catch (Exception ex)
            {
                if (model.FotoPerfilPublicID != null)
                    await _cloudinary.DeletarImagem(model.FotoPerfilPublicID);

                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Detalhes(int id)
        {
            try
            {
                InteressadoModel model = await _interessado.Obter(id);
                return PartialView("_ModalDetalhes", model);
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Integrar(int id)
        {
            InteressadoModel interessado = await _interessado.Obter(id);
            UsuarioModel usuario = ConverterInteressadoUsuario(interessado);
            usuario.SituacaoID = 1;
            usuario.TipoID = 20;

            EnderecoModel endereco = await _interessado.ObterEndereco(interessado.PessoaID.Value);
            var enderecoJson = JsonConvert.SerializeObject(endereco);

            ViewBag.EnderecoJson = enderecoJson;
            ViewBag.InteressadoID = id;
            return View("/Views/Usuario/Editar.cshtml", usuario);
        }

        [HttpPost]
        public async Task<IActionResult> Integrar(UsuarioModel model)
        {
            try
            {
                int? id;
                (string? url, string? pubicId) url = (string.Empty, string.Empty);

                model.Normalizar();
                model.DadosPadrao();

                model.Senha = KeyGenerator.GetUniqueKey(6);
                model.UsuarioLogado = this.User.GetUserId();
                model.ProfessorID = model.ProfessorID ?? this.User.GetUserId();

                if (model.Foto != null)
                {
                    url = await _cloudinary.UploadFotoPerfil(model.Foto, model.Usuario);
                    model.FotoPerfilURL = url.url;
                    model.FotoPerfilPublicID = url.pubicId;
                }

                id = await _seUsuario.Integrar(model);

                return Json(new { success = true, redirectUrl = Url.Action("Index", "Menu") });
            }
            catch (Exception ex)
            {
                if (model.FotoPerfilPublicID != null)
                    await _cloudinary.DeletarImagem(model.FotoPerfilPublicID);
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Deletar(int interessadoId)
        {
            try
            {
                await _interessado.Deletar(interessadoId);
                return Ok(new { success = true, detail = "Deletado com sucesso!" });

            }
            catch (Exception)
            {
                throw;
            }
        }

        private UsuarioModel ConverterInteressadoUsuario(InteressadoModel interessado)
        {
            UsuarioModel usuario = new()
            {
                NomeCompleto = interessado.NomeCompleto,
                Usuario = interessado.Usuario,
                Email = interessado.Email,
                CPF = interessado.CPF,
                Telefone = interessado.Telefone,
                Genero = interessado.Genero,
                Foto = interessado.Foto,
                FotoPerfilURL = interessado.FotoPerfilURL,
                FotoPerfilPublicID = interessado.FotoPerfilPublicID,
                DataNascimento = interessado.DataNascimento,
                DiasEstudoIDs = interessado.DiasEstudoIDs,
                ProjetoIndicacaoID = interessado.ProjetoIndicacaoID,
                ProfessorID = interessado.ProfessorID,
                Professor = interessado.Professor,
                Enderecos = interessado.Enderecos,
                interessadoId = interessado.PessoaID,
                StatusCivilID = interessado.StatusCivilID
            };
            return usuario;
        }
    }
}


