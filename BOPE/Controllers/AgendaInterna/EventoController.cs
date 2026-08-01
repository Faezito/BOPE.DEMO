using BOPE.Extensions;
using BOPE.Libraries.Validacoes;
using Microsoft.AspNetCore.Mvc;
using Z1.Model.AgendaInterna;
using Z2.Servicos.AgendaInterna;

namespace BOPE.Controllers.AgendaInterna
{
    public class EventoController : Controller
    {
        private IEventoServicos _evento;
        public EventoController(IEventoServicos evento)
        {
            _evento = evento;
        }

        [HttpPost]
        public async Task<IActionResult> Cadastrar(EventoModel evento)
        {
            ModelStateHelper.ValidarModelState(ModelState);
            evento.UsuarioLogado = this.User.GetUserId();
            await _evento.Cadastro(evento);
            return Json(new { success = true, reloadPage = false });
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var evento = await _evento.ObterEventoPorId(id);
            return View(evento);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(EventoModel evento)
        {
            var data = evento.DataInicio;

            evento.DataInicio = data.Add(evento.Inicio.ToTimeSpan());
            evento.DataFim = data.Add(evento.Fim.ToTimeSpan());

            ModelState.Remove("DataFim");
            ModelStateHelper.ValidarModelState(ModelState);

            evento.UsuarioLogado = this.User.GetUserId();
            await _evento.Cadastro(evento);
            return Json(new { success = true, redirectUrl = Url.Action("Index", "Agenda") });
        }

        [HttpPost]
        public async Task<IActionResult> Deletar(int eventoId)
        {
            await _evento.Deletar(eventoId);
            return Json(new { success = true, reloadPage = false });
        }
    }
}
