using BOPE.Libraries.Login;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices.Marshalling;
using System.Threading.Tasks;
using Z1.Model;
using Z2.Servicos;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;

namespace BOPE.Controllers
{
    [Autorizacoes]
    public class BairroController : Controller
    {
        private readonly IBairroServicos _bairro;
        public BairroController(IBairroServicos bairro)
        {
            _bairro = bairro;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var bairros = await _bairro.ListarBairrosDrop(1);
                return View(bairros);
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Cadastro(BairroModel model)
        {
            try
            {
                await _bairro.Cadastro(model);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Deletar(int ID)
        {
            try
            {
                await _bairro.Deletar(ID);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }
    }
}
