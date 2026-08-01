using BOPE.Extensions;
using BOPE.Libraries.Login;
using Microsoft.AspNetCore.Mvc;
using Z1.Model;
using Z2.Servicos;
using Z4.Bibliotecas;

namespace BOPE.Controllers
{
    [Autorizacoes]
    public class PessoaJuridicaController : Controller
    {
        private readonly IPessoaJuridicaServicos _pj;
        private readonly IEnderecoServicos _enderecos;
        private readonly IUsuarioServicos _usuarios;
        private readonly IEspecialidadeServicos _especialidade;

        public PessoaJuridicaController(IPessoaJuridicaServicos pj, IEnderecoServicos endereco, IUsuarioServicos usuarios, IEspecialidadeServicos especialidade)
        {
            _pj = pj;
            _enderecos = endereco;
            _usuarios = usuarios;
            _especialidade = especialidade;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Listar(PessoaJuridicaRQModel model)
        {
            try
            {
                var lst = await _pj.Listar(model);

                return PartialView("_TabelaEmpresas", lst);
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Cadastro(int? id)
        {
            try
            {
                PessoaJuridicaModel empresa = new();

                if (id.HasValue)
                {
                    var model = await _usuarios.Obter(new UsuarioRQModel { PessoaID = id });
                    List<PessoaJuridicaModel> empresas = await _pj.Listar(new PessoaJuridicaRQModel { PessoaID = model.PessoaID });
                    empresa = empresas.FirstOrDefault() ?? new();
                }

                return View(empresa);
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int pessoajuridicaId)
        {
            try
            {
                PessoaJuridicaModel empresa = await _pj.Obter(pessoajuridicaId);
                return View("Cadastro", empresa);
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Cadastro(PessoaJuridicaModel model)
        {
            try
            {
                EspecialidadeModel area = await _especialidade.Obter(model.EspecialidadeID.Value);
                model.AreaID = area.AreaID;
                model.UsuarioLogado = this.User.GetUserId();
                model.DataAlteracao = DateTime.Now;
                model.Endereco = $"{model.Rua}, {model.Numero}";


                if (!string.IsNullOrWhiteSpace(model.Complemento) && !string.IsNullOrWhiteSpace(model.Referencia))
                {
                    model.Endereco = $"{model.Endereco}, {model.Complemento}, {model.Referencia}";
                    goto continuar;
                }
                if (!string.IsNullOrWhiteSpace(model.Complemento))
                {
                    model.Endereco = $"{model.Endereco}, {model.Complemento}";
                }
                if (!string.IsNullOrWhiteSpace(model.Referencia))
                {
                    model.Endereco = $"{model.Endereco}, {model.Complemento}";
                }

            continuar:

                if (!string.IsNullOrWhiteSpace(model.CNPJ))
                    model.CNPJ = ManipularModels.LimparNumeros(model.CNPJ);

                if (!string.IsNullOrWhiteSpace(model.Telefone))
                    model.Telefone = ManipularModels.LimparNumeros(model.Telefone);

                if (string.IsNullOrWhiteSpace(model.Email))
                    model.Email = ManipularModels.GerarUsuario(model.RazaoSocial) + "@bopemail.com";

                await _pj.Cadastro(model);
                return Json(new { success = true, redirectUrl = Url.Action(nameof(Index)) });
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Detalhes(int id)
        {
            try
            {
                PessoaJuridicaModel model = await _pj.Obter(id);
                return PartialView("_modalEmpresa", model);
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Deletar(int id)
        {
            try
            {
                var pj = await _pj.Obter(id);

                pj.DataDeletado = DateTime.Now;
                pj.UsuarioLogado = this.User.GetUserId();

                await _pj.Deletar(pj);
                return Json(new { success = true, detail = "Deletado com sucesso!", redirectUrl = Url.Action(nameof(Index)) });
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

    }
}
