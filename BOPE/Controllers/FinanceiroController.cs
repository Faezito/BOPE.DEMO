using BOPE.Extensions;
using BOPE.Libraries.Login;
using BOPE.Libraries.Validacoes;
using Microsoft.AspNetCore.Mvc;
using Z1.Model;
using Z2.Servicos;

namespace BOPE.Controllers
{
    [Autorizacoes(Tipos = "-1,1,2,3,4")]
    public class FinanceiroController : Controller
    {
        private readonly IMovimentacaoFinanceiraServicos _seMov;

        public FinanceiroController(IMovimentacaoFinanceiraServicos seMov)
        {
            _seMov = seMov;
        }

        public IActionResult Index() => View();

        [HttpGet]
        public IActionResult MovimentacoesFinanceiras() => View();

        [HttpPost]
        public async Task<IActionResult> NotaFiscal(int id)
        {
            var movimentacao = await _seMov.Obter(id);
            if (string.IsNullOrWhiteSpace(movimentacao.NotaFiscalURL)) throw new Exception("Essa movimentação não possui imagem da nota fiscal cadastrada.");
            return PartialView("_modalNotaFiscal", movimentacao);
        }

        [HttpPost]
        public async Task<IActionResult> MovimentacoesFinanceiras(int mes, int ano, string? tipo)
        {
            var lst = await _seMov.Listar(mes, ano, tipo);
            return PartialView("_Movimentacoes", lst);
        }

        [HttpGet]
        public async Task<IActionResult> CadastroMovimentacao()
        {
            var motivos = await _seMov.ListarMotivos();
            ViewBag.motivos = motivos;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> NovaMovimentacao(MovimentacaoFinanceiraModel model)
        {
            ModelStateHelper.ValidarModelState(ModelState);
            model.Normalizar();
            model.UsuarioLogado = this.User.GetUserId();
            await _seMov.Inserir(model);
            return Json(new { success = true, message = "Cadastrado com sucesso!", redirectUrl = Url.Action("MovimentacoesFinanceiras", "Financeiro") });
        }

        [HttpPost]
        public async Task<IActionResult> Deletar(int id)
        {
            await _seMov.DeletarPagamento(id);
            return Json(new { 
                success = true,
                detail = "Deletado com sucesso!", 
                redirectUrl = Url.Action(nameof(MovimentacoesFinanceiras)) 
            });
        }

    }
}
