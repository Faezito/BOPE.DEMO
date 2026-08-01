using Amazon.Runtime.SharedInterfaces;
using BOPE.Libraries.Login;
using Microsoft.AspNetCore.Mvc;
using Z2.Servicos.Interno;

namespace BOPE.Controllers.Interno
{
    [Autorizacoes(Tipos = "-1, 1")]
    public class LogDeErroController : Controller
    {
        private ILogDeErroServicos _logs;
        public LogDeErroController(ILogDeErroServicos logs)
        {
            _logs = logs;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var logs = await _logs.Listar();
            return View(logs);
        }

        [HttpPost]
        public async Task<IActionResult> Deletar(int id)
        {
            await _logs.Deletar(id);
            return Json(new { success = true });
        }
    }
}
