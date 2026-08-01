using Microsoft.AspNetCore.Mvc;
using Z1.Model;
using Z2.Servicos;

namespace BOPE.Views.Shared.Components.Navbar
{
    public class Navbar : ViewComponent
    {
        private readonly IDevUpdateServicos _servicos;
        public Navbar(IDevUpdateServicos servicos)
        {
            _servicos = servicos;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            NavbarModel model = new();
            var atualizacoes = await _servicos.Listar();
            if (atualizacoes.Count > 0)
            {
                model.ListaAtualizacoes = atualizacoes.OrderByDescending(x => x.dataAtualizacao).Take(2).ToList();
                model.ContagemAtualizacoes = model.ListaAtualizacoes.Count();
            }
            return View("Default", model);
        }

        /*
            @await Component.InvokeAsync("Navbar")
        */
    }
}
