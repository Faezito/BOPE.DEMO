using BOPE.Libraries.Validacoes;
using Microsoft.AspNetCore.Mvc;
using Z1.Model;
using Z2.Servicos.AgendaInterna;
using Z2.Servicos.Externo;
using Z4.Bibliotecas;

namespace BOPE.Controllers.AgendaInterna
{
    public class DataEspecialController : Controller
    {
        private readonly IDataEspecialServicos _dataEspecialServicos;
        public DataEspecialController(IDataEspecialServicos dataEspecialServicos)
        {
            _dataEspecialServicos = dataEspecialServicos;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var datas = await _dataEspecialServicos.ListarDatasCompletas();
            return View(datas);
        }

        [HttpPost]
        public async Task<IActionResult> Cadastro(DataEspecialModel model)
        {
            ModelStateHelper.ValidarModelState(ModelState);
            await _dataEspecialServicos.Cadastro(model);
            return Json(new { success = true, reloadPage = true });
        }

        [HttpPost]
        public async Task<IActionResult> Deletar(int id)
        {
            await _dataEspecialServicos.Deletar(id);
            return Json(new { success = true, reloadPage = true });
        }
    }
}
