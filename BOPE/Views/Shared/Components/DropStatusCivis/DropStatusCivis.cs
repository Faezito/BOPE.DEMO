using Microsoft.AspNetCore.Mvc;
using Z2.Servicos;

namespace BOPE.Views.Shared.Components.DropStatusCivis
{
    public class DropStatusCivis : ViewComponent
    {
        private readonly IUsuarioTipoServicos _usuarioTipo;
        public DropStatusCivis(IUsuarioTipoServicos usuarioTipo)
        {
            _usuarioTipo = usuarioTipo;
        }

        public async Task<IViewComponentResult> InvokeAsync(int? statusId)
        {
            var lst = await _usuarioTipo.ListarStatusCivis();

            ViewBag.StatusCivil = statusId;
            return View("Default", lst);
        }
    }
}
