using BOPE.Libraries.Login;
using Microsoft.AspNetCore.Mvc;
using Z1.Model;
using Z2.Servicos;
using Z4.Bibliotecas;

namespace BOPE.Controllers
{
    [Autorizacoes]
    public class MedicoController : Controller
    {
        private readonly IUsuarioServicos _usuarios;
        private readonly IAtendimentoServicos _atendimentos;
        public MedicoController(IUsuarioServicos usuarios, IAtendimentoServicos atendimentos)
        {
             _usuarios = usuarios; 
            _atendimentos = atendimentos;
        }
        public async Task<IActionResult> Index()
        {
            DateTime hoje = DateTime.Now;
            int ultimoDia = DateTime.DaysInMonth(hoje.Year, hoje.Month);

            var diasSemana = DateTimeExt.ListarDiasDaSemana();
            List<AtendimentoModel> atendimentos = await _atendimentos.ListarAtendimentos(new AtendimentoRQModel 
            { 
                DataIni = new DateTime(hoje.Year, hoje.Month, 1),
                DataFim = new DateTime(hoje.Year, hoje.Month, ultimoDia)
            });

            return View(atendimentos);
        }
    }
}
