using Microsoft.AspNetCore.Mvc;
using Z1.Model;
using Z2.Servicos;

namespace BOPE.Views.Shared.Components.DropEstados
{
    public class DropProfessores : ViewComponent
    {
        private readonly IProfessorServicos _seProfessor;
        public DropProfessores(IProfessorServicos seProfessor)
        {
            _seProfessor = seProfessor;
        }
        public async Task<IViewComponentResult> InvokeAsync(int tipoId, int? selecionado)
        {
            UsuarioRQModel usuario = new();
            usuario.TipoID = 5;

            var lst = await _seProfessor.ListarProfessoresDrop();
            ViewBag.selecionado = selecionado;

            return View("Default", lst);
        }
    }
}



/*

@await Component.InvokeAsync("DropProfessores", new { tipoId = idprofessor })

*/