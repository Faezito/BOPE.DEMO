using Microsoft.AspNetCore.Mvc;
using Z2.Servicos.Relatorios;

namespace BOPE.Controllers.Relatorios
{
    public class RelAlunoController : Controller
    {
        private readonly IRelAlunoServicos _relAlunoServices;
        public RelAlunoController(IRelAlunoServicos relAlunoServices)
        {
            _relAlunoServices = relAlunoServices;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Pesquisar(int mes, int ano)
        {
            try
            {
                var lst = await _relAlunoServices.Dashboard();
                return PartialView("_body", lst);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }
    }
}
