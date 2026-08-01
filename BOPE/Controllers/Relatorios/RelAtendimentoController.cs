using Microsoft.AspNetCore.Mvc;
using Z2.Servicos.Relatorios;

namespace BOPE.Controllers.Relatorios
{
    public class RelAtendimentoController : Controller
    {
        private readonly IRelAtendimentoServicos _servicos;
        public RelAtendimentoController(IRelAtendimentoServicos servicos)
        {
            _servicos = servicos;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Pesquisar(int mes, int ano)
        {
            try
            {
                var lst = await _servicos.DashboardAtendimentos(mes, ano);
                return PartialView("_body", lst);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }
    }
}
