using BOPE.Extensions;
using Microsoft.AspNetCore.Mvc;
using Z1.Model.APIs;
using Z2.Services.Externo;
using Z2.Servicos;
using Z2.Servicos.Externo;

namespace BOPE.Controllers
{
    public class DevToolsController : Controller
    {
        private readonly IDevToolsServicos _dev;
        private readonly IDevUpdateServicos _devUpdate;
        private readonly IEmailServicos _email;
        public DevToolsController(IDevToolsServicos dev, IDevUpdateServicos devUpdate, IEmailServicos email)
        {
            _dev = dev;
            _devUpdate = devUpdate;
            _email = email;
        }


        #region Chamados
        public IActionResult Chamado()
        {
            DevToolsChamadoModel model = new();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Cadastro(DevToolsChamadoModel model)
        {
            try
            {
                model.usuarioId = this.User.GetUserId();
                model.usuarioLogado = this.User.GetUserId();
                model.sistemaId = 2;

                await _dev.InserirChamado(model);
                return Json(new { success = true, detail = "Chamado criado com sucesso. Vamos trabalhar para atendê-lo o mais rápido possível." });
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }


        [HttpGet]
        public IActionResult Chamados()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Listar()
        {
            var chamados = await _dev.ListarChamados();
            return PartialView("_listaChamados", chamados);
        }
        #endregion

        #region Atualizações
        [HttpGet]
        public async Task<IActionResult> CadastroUpdate(int? id)
        {
            try
            {
                DevToolsUpdateModel model = new();

                if (id.HasValue)
                {
                    var lst = await _devUpdate.Listar();
                    model = lst.FirstOrDefault(x => x.id == id.Value) ?? new DevToolsUpdateModel();
                }

                return View(model);
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CadastrarAtualizacao(DevToolsUpdateModel model)
        {
            try
            {
                await _devUpdate.Cadastrar(model);

                return Json(new { success = true, redirectUrl = nameof(Atualizacoes) });
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Atualizacoes()
        {
            var lst = await _devUpdate.Listar() ?? new List<DevToolsUpdateModel>();
            return View(lst);
        }

        [HttpPost]
        public async Task<IActionResult> DeletarAtualizacao(int id)
        {
            try
            {
                await _devUpdate.Deletar(id);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }
        #endregion

    }
}
