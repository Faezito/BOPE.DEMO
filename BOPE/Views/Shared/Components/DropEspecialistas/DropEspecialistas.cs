using Microsoft.AspNetCore.Mvc;
using Z1.Model;
using Z2.Servicos;

namespace BOPE.Views.Shared.Components.DropEspecialistas
{
    public class DropEspecialistas : ViewComponent
    {
        private readonly IEspecialidadeServicos _seEspecialidade;
        private readonly IPessoaJuridicaServicos _pj;

        public DropEspecialistas(IEspecialidadeServicos seEspecialidade, IPessoaJuridicaServicos pj)
        {
            _seEspecialidade = seEspecialidade;
            _pj = pj;
        }
        public async Task<IViewComponentResult> InvokeAsync(int? areaId, int? especialidadeId, int? especialistaId)
        {
            //PessoaJuridicaModel model = new PessoaJuridicaRQModel { AreaID = areaId };
            //List<PessoaJuridicaModel> especialistas = await _pj.Listar(model);
            EspecialistaDropModel model = new EspecialistaDropModel();
            List<PessoaJuridicaModel> pj = await _pj.Listar(new PessoaJuridicaRQModel { AreaID = areaId, EspecialidadeID = null, PessoaJuridicaID = especialistaId });
            List<EspecialidadeModel> especialidades = await _seEspecialidade.Listar(new EspecialidadeModel());

            model.Pj = pj;
            model.Especialidades = especialidades;

            return View("Default", model);
        }
    }
}
