using BOPE.Extensions;
using BOPE.Libraries.Login;
using Microsoft.AspNetCore.Mvc;
using Z1.Model;
using Z2.Servicos;
using Z4.Bibliotecas;

namespace BOPE.Controllers
{
    [Autorizacoes(Tipos = "-1,1,2,3")]
    public class TipoController : Controller
    {
        private readonly IUsuarioServicos _usuario;
        private readonly IEnderecoServicos _endereco;
        private readonly IMovimentacaoFinanceiraServicos _movimentacaoFinanceira;
        private readonly IUsuarioTipoServicos _usuarioTipo;

        public TipoController(IEnderecoServicos endereco, IUsuarioServicos usuario, IMovimentacaoFinanceiraServicos movimentacaoFinanceira, IUsuarioTipoServicos usuarioTipo)
        {
            _endereco = endereco;
            _usuario = usuario;
            _movimentacaoFinanceira = movimentacaoFinanceira;
            _usuarioTipo = usuarioTipo;
        }

        #region Usuario
        public async Task<IActionResult> Lista(int rotaId)
        {
            try
            {
                var usuario = this.User.ObterUsuario();
                ViewBag.Rota = rotaId;
                List<TiposModel> lst = new List<TiposModel>();
                switch (rotaId)
                {
                    case 1:
                        lst = await _usuarioTipo.ListarTipos(usuario.PessoaID.Value);
                        break;
                    case 2:
                        lst = await _endereco.ListarTipos();
                        break;
                    case 3:
                        lst = await _usuarioTipo.ListarSituacoes();
                        break;
                    case 4:
                        lst = await _movimentacaoFinanceira.ListarMotivos();
                        break;
                }

                return View(lst);
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            try
            {
                var situacoes = await _usuarioTipo.ListarSituacoes();
                var situacao = situacoes.Where(x => x.ID == id).FirstOrDefault();
                situacao.Selecao = 3;

                return View("Cadastro", situacao);
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Cadastro(TiposModel model)
        {
            try
            {
                int usuarioId = this.User.GetUserId();

                if (string.IsNullOrWhiteSpace(model.Descricao) || model.ID == 0)
                    return Problem(title: "Erro", detail: "Preencha todos os campos");

                switch (model.Selecao)
                {
                    case 1:
                        var tipoExiste = await _usuarioTipo.ObterTipo(model.ID.Value);
                        if (tipoExiste != null) return Problem(title: "Erro", detail: "Este ID já está em uso.");
                        await _usuarioTipo.CadastrarTipo(model);
                        break;
                    case 2:
                        await _endereco.CadastrarTipo(model);
                        break;
                    case 3:
                        await _usuarioTipo.CadastroSituacao(model);
                        break;
                    case 4:
                        await _movimentacaoFinanceira.InserirMotivo(model);
                        break;
                }

                return Json(
                    new 
                    { 
                        success = true, 
                        detail = "Cadastrado com sucesso!",
                        redirectUrl = Url.Action("Lista", "Tipo",
                        new { rotaId = model.Selecao }) 
                    });
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Deletar(TiposModel model)
        {
            try
            {
                switch (model.Selecao)
                {
                    case 1:
                        await _usuarioTipo.DeletarTipo(model);
                        break;
                    case 4:
                        await _movimentacaoFinanceira.DeletarMotivo(model.ID.Value);
                        break;
                    default:
                        break;
                }

                return Json(new { success = true, detail = "Deletado com sucesso!" });
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }
        #endregion
    }
}
