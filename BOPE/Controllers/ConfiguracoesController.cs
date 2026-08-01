using BOPE.Libraries.Login;
using Microsoft.AspNetCore.Mvc;

namespace BOPE.Controllers
{
    [Autorizacoes(Tipos = ("-1"))]
    public class ConfiguracoesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
