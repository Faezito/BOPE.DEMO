using BOPE.Extensions;
using Microsoft.AspNetCore.Mvc;
using System.Transactions;
using Z1.Model;
using Z2.Services.Externo;
using Z2.Servicos;
using Z4.Bibliotecas;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;

namespace BOPE.Controllers
{
    public class RelPresencasController : Controller
    {
        private readonly IProfessorServicos _prof;
        private readonly IUsuarioServicos _usuario;
        private readonly IInteressadoServicos _interessado;
        private readonly IAtendimentoServicos _atendimentos;
        private readonly IEmailServicos _email;

        public RelPresencasController(IProfessorServicos prof,
            IUsuarioServicos usuario,
            IInteressadoServicos interessado,
            IAtendimentoServicos atendimentos,
            IEmailServicos email)
        {
            _prof = prof;
            _usuario = usuario;
            _interessado = interessado;
            _atendimentos = atendimentos;
            _email = email;
        }

        [HttpGet]
        public IActionResult Presencas()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ListarPresencas(ChamadaRQModel model)
        {
            try
            {
                var lst = await _prof.ListarPresenca(model);

                List<DateTime?> dias = lst.OrderBy(x => x.DataEstudo).Select(x => x.DataEstudo).Distinct().ToList();
                var alunos = lst.GroupBy(x => x.PessoaID)
                                    .Select(g => new AlunoModel
                                    {
                                        PessoaID = g.Key,
                                        NomeCompleto = g.First().Aluno,
                                        FotoPerfilURL = g.First().FotoPerfilURL,
                                        Estudo = g.First().Estudo
                                    })
                                    .ToList();

                ViewBag.Alunos = alunos;
                ViewBag.Dias = dias;

                return PartialView("_TabelaPresencas", lst);
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeletarPresenca(int ID)
        {
            try
            {
                await _prof.DeletarChamada(ID);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

    }
}
