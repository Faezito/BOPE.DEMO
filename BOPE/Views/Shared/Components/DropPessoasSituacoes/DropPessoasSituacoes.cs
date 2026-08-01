using Microsoft.AspNetCore.Mvc;
using Z1.Model;
using Z2.Servicos;

namespace BOPE.Views.Shared.Components.DropPessoasSituacoes
{
    public class DropPessoasSituacoes : ViewComponent
    {
        private readonly IUsuarioTipoServicos _usuarioTipo;
        public DropPessoasSituacoes(IUsuarioTipoServicos usuarioTipo)
        {
            _usuarioTipo = usuarioTipo;
        }
        public async Task<IViewComponentResult> InvokeAsync(int usuarioId, int? selecionado)
        {
            List<TiposModel> lst = await _usuarioTipo.ListarSituacoes();
            ViewBag.selecionado = selecionado;

            return View("Default", lst);
        }
    }
}
