using BOPE.Extensions;
using Microsoft.AspNetCore.Mvc;
using Z1.Model;
using Z2.Servicos;

namespace BOPE.Controllers
{
    public class EnderecoController : Controller
    {
        private readonly IEnderecoServicos _seEndereco;
        public EnderecoController(IEnderecoServicos seEndereco)
        {
            _seEndereco = seEndereco;
        }

        [HttpPost]
        public async Task<IActionResult> AdicionarEndereco(EnderecoModel model)
        {
            try
            {
                await _seEndereco.Cadastro(model);

                return Json(new
                {
                    success = true,
                    reloadPage = true
                });
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeletarEndereco(int enderecoId, int pessoaId)
        {
            try
            {
                await _seEndereco.DeletarEnderecoDoUsuario(enderecoId, pessoaId);
                var referer = Request.Headers["Referer"].ToString();

                if (!string.IsNullOrEmpty(referer))
                    return Redirect(referer);

                return Json(new
                {
                    success = true
                });
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }
    }
}
