using BOPE.Libraries.Login;
using Microsoft.AspNetCore.Mvc;
using Z1.Model;
using Z2.Servicos;

namespace BOPE.Controllers
{
    [Autorizacoes]
    public class AtendimentoAreaController : Controller
    {
        private readonly IEspecialidadeServicos _seEspecialidade;
        public AtendimentoAreaController(IEspecialidadeServicos seEspecialidade) 
            => _seEspecialidade = seEspecialidade;


        [HttpGet]
        public async Task<IActionResult> Areas()
        {
            try
            {
                var lst = await _seEspecialidade.ListarAreas();
                return View(lst);
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> EditarArea(int? id)
        {
            try
            {
                TiposModel model = new();
                var lst = await _seEspecialidade.ListarAreas();
                model = lst.Where(x => x.ID == id).FirstOrDefault();

                return PartialView("_modalArea", model);
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CadastroArea(TiposModel model)
        {
            try
            {
                await _seEspecialidade.Cadastro(model);
                return Ok(new { success = true, redirectUrl = Url.Action("Areas", "AtendimentoArea") });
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
                await _seEspecialidade.Deletar(id);
                return Ok(new { success = true, detail = "Excluído com sucesso!" });
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }
    }
}
