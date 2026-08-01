using Microsoft.AspNetCore.Mvc;
using Z1.Model;
using Z2.Servicos;

namespace BOPE.Views.Shared.Components.DropEstados
{
    public class DropSetores : ViewComponent
    {
        private readonly ISetorServicos setor;
        public DropSetores(ISetorServicos setor)
        {
            this.setor = setor;
        }

        public async Task<IViewComponentResult> InvokeAsync(int? selecionado)
        {
            var setores = await setor.Listar();
            ViewBag.Selecionado = selecionado;
            return View("Default", setores);
        }
    }
}



/*

@await Component.InvokeAsync("DropSetores", new { selecionado = IdDoSelecionado })

*/