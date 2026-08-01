using Microsoft.AspNetCore.Mvc;
using Z1.Model.AgendaInterna;
using Z2.Servicos.AgendaInterna;

namespace BOPE.Controllers.AgendaInterna
{
    public class AgendaController : Controller
    {
        private IAgendaServicos _agendaServicos;
        public AgendaController(IAgendaServicos agendaServicos)
        {
            _agendaServicos = agendaServicos;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Pesquisar(AgendaDTO pesquisa)
        {
            var agenda = await _agendaServicos.MontarAgenda(pesquisa);
            return PartialView("_agenda", agenda);
        }
    }
}
