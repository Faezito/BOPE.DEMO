using BOPE.Libraries.Filtros;
using BOPE.Libraries.Login;
using Microsoft.AspNetCore.Mvc;
using Z1.Model;
using Z2.Servicos;

namespace BOPE.Controllers
{
    [Autorizacoes(Tipos = "-1,1")]
    [ValidateHttpRefererAttributes]
    public class SetorController : Controller
    {
        private readonly ISetorServicos setorServicos;
        public SetorController(ISetorServicos setorServicos)
        {
            this.setorServicos = setorServicos;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        
        {
            var setores = await setorServicos.ListarSetores();
            return View(setores);
        }

        [HttpPost]
        public async Task<IActionResult> Cadastro(SetorModel dto)
        {
            await setorServicos.Cadastro(dto);
            return Json(new { success = true, reloadPage = true });
        }

        [HttpPost]
        public async Task<IActionResult> Deletar(int id)
        {
            await setorServicos.Deletar(id);
            return Json(new { success = true, reloadPage = true });
        }
    }
}
