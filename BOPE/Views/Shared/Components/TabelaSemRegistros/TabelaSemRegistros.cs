using Microsoft.AspNetCore.Mvc;

namespace BOPE.Views.Shared.Components.Tabela_NenhumRegistro
{
    public class TabelaSemRegistros : ViewComponent
    {

        //@await Component.InvokeAsync("TabelaSemRegistros")

        public IViewComponentResult Invoke()
        {
            try
            {
                return View("Default");
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
