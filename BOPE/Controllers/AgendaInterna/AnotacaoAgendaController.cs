using BOPE.Libraries.Validacoes;
using Microsoft.AspNetCore.Mvc;
using Z1.Model.Entidades;
using Z2.Servicos.AgendaInterna;

namespace BOPE.Controllers.AgendaInterna
{
    public class AnotacaoAgendaController : Controller
    {
        private readonly IAnotacaoServicos anotacaoServicos;
        public AnotacaoAgendaController(IAnotacaoServicos anotacaoServicos)
        {
            this.anotacaoServicos = anotacaoServicos;
        }

        [HttpPost]
        public async Task<IActionResult> Inserir(AnotacaoAgenda dto)
        {
            ModelStateHelper.ValidarModelState(ModelState);

            await anotacaoServicos.Inserir(dto);
            return Json(new { success = true, reloadPage = false, redirectUrl = false });
        }

        [HttpPost]
        public async Task<IActionResult> Deletar(int Id)
        {
            await anotacaoServicos.Deletar(Id);
            return Json(new { success = true, reloadPage = false, detail = "Excluído com sucesso!", redirectUrl = false });
        }
    }
}
