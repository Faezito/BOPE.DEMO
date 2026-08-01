using Microsoft.AspNetCore.Mvc;

namespace BOPE.Views.Shared.Components.TabelaDinamica
{
    public class TabelaDinamica : ViewComponent
    {
        public IViewComponentResult Invoke(List<dynamic> lst)
        {
            try
            {
                return View("Default", lst);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}