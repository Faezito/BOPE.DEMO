using BOPE.Extensions;
using BOPE.Libraries.Login;
using BOPE.Libraries.Sessao;
using Microsoft.AspNetCore.Mvc;
using Z1.Model;
using Z2.Servicos;
using Z2.Servicos.Externo;

namespace BOPE.Controllers
{
    [Autorizacoes]
    public class MenuController : Controller
    {
        private readonly IEspecialidadeServicos _especialidade;
        private readonly IUsuarioServicos _usuario;
        private readonly IDevToolsServicos _dev;
        private readonly Sessao _sessao;
        public MenuController(IEspecialidadeServicos especialidade, IDevToolsServicos dev, IUsuarioServicos usuario, Sessao sessao)
        {
            _especialidade = especialidade;
            _dev = dev;
            _usuario = usuario;
            _sessao = sessao;
        }

        [Autorizacoes]
        public async Task<IActionResult> Index()
        {
            List<UsuarioModel> aniversariantes = await _usuario.ListarAniversariantes();
            ViewBag.aniversariantes = aniversariantes;
            var tipoId = this.User.GetUserTipoId();

            switch (tipoId)
            {
                case 5:
                    return RedirectToAction("Professor", "Menu");
                case 9:
                    return RedirectToAction("Entrega", "CestaBasica");
                case 10:
                    return RedirectToAction("Cadastro", "Interessado");
                case 12:
                    return RedirectToAction("Index", "Agenda");
                case 15:
                    return RedirectToAction("Agenda", "Atendimento");
                case 30:
                    return RedirectToAction("AtendimentosSociais", "Menu");
                default:
                    return View();
            }

        }

        [Autorizacoes(Tipos = "-1,1,2,3,4")]
        public IActionResult Cadastros()
        {
            return View();
        }

        [Autorizacoes(Tipos = "-1,1,2,3,4")]
        public IActionResult CestaBasica()
        {
            return View();
        }

        [Autorizacoes(Tipos = "-1,1,2,3,4")]
        public IActionResult Relatorios()
        {
            return View();
        }

        [Autorizacoes(Tipos = "-1,1,2,3,4,5")]
        public IActionResult Professor()
        {
            return View();
        }

        [Autorizacoes(Tipos = "-1,1,2,3,4,15,16")]
        public async Task<IActionResult> AtendimentosSociais()
        {
            var lst = await _especialidade.ListarAreas();
            return View(lst);
        }

        [Autorizacoes(Tipos = "-1")]
        public IActionResult Configuracoes()
        {
            return View();
        }
    }
}
