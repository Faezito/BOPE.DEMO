using BOPE.Libraries.Login;
using Microsoft.AspNetCore.Mvc;
using Z1.Model.APIs;
using Z1.Model.Email;
using Z2.Services.Externo;

namespace BOPE.Controllers
{
    [Autorizacoes(Tipos = "-1")]
    public class ServicosExternosController(IAPIsServicos api, IEmailServicos email) : Controller
    {
        private readonly IAPIsServicos _api = api;
        private readonly IEmailServicos _email = email;

        public async Task<IActionResult> ListarAPIs()
        {
            var lst = await _api.Listar(null);
            return View(lst);
        }

        [HttpGet]
        public async Task<IActionResult> CadastroAPI(int? apiID)
        {
            APIModel api = new();
            if (apiID.HasValue)
                api = await _api.Obter(apiID.Value, null);

            return View(api);
        }

        [HttpPost]
        public async Task<IActionResult> CadastroAPI(APIModel model)
        {
            if (model.COD == 0 || string.IsNullOrWhiteSpace(model.Descricao))
                return BadRequest("Preencha todos os campos!");

            await _api.Cadastro(model);
            return Ok(new { success = true, redirectUrl = Url.Action("ListarAPIs", "ServicosExternos") });
        }

        public async Task<IActionResult> ListarEmails()
        {
            var lst = await _email.Listar(null);
            return View(lst);
        }

        [HttpGet]
        public async Task<IActionResult> CadastroEmail(int? emailID)
        {
            EmailConfig api = new();
            if (emailID.HasValue)
                api = await _email.Obter(emailID.Value);

            return View(api);
        }

        [HttpPost]
        public async Task<IActionResult> CadastroEmail(EmailConfig model)
        {
            await _email.Cadastro(model);
            return Ok(new { success = true, detail = "Cadastrado com sucesso!" });
        }

        [HttpPost]
        public async Task<IActionResult> Deletar(int id, string tipo)
        {
            switch (tipo)
            {
                case "api":
                    await _api.Deletar(id);
                    TempData["MSG_S"] = "Deletado com sucesso!";
                    return RedirectToAction(nameof(ListarAPIs));
                case "email":
                    await _email.Deletar(id);
                    TempData["MSG_S"] = "Deletado com sucesso!";
                    return RedirectToAction(nameof(ListarEmails));
                default:
                    throw new Exception("Erro ao designar exclusão, contate um administrador do sistema.");
            }
        }

        [HttpPost]
        public async Task<IActionResult> TestarSMTP(string destinatarioTeste)
        {
            await _email.EnviarEmailAsync(destinatarioTeste, "Teste", "E-mail enviado com sucesso!");
            return Ok(new { success = true });
        }
    }
}
