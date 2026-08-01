using Microsoft.AspNetCore.Mvc;
using Z1.Model;
using Z2.Servicos;

namespace BOPE.Views.Shared.Components.DropUsuariosTipos
{
    public class DropUsuariosTipos : ViewComponent
    {
        private readonly IUsuarioTipoServicos _usuarioTipo;
        public DropUsuariosTipos(IUsuarioTipoServicos usuarioTipo)
        {
            _usuarioTipo = usuarioTipo;
        }
        public async Task<IViewComponentResult> InvokeAsync(int usuarioId, int? selecionado)
        {
            List<TiposModel> lst = await _usuarioTipo.ListarTipos(usuarioId);
            ViewBag.selecionado = selecionado;

            return View("Default", lst);
        }
    }
}
