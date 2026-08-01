using BOPE.Extensions;
using BOPE.Libraries.Login;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Z1.Model;
using Z2.Servicos;
using Z4.Bibliotecas;

namespace BOPE.Controllers
{
    [Autorizacoes]
    public class AtendimentoController : Controller
    {
        private readonly IAtendimentoServicos _seAtendimento;
        private readonly IEspecialidadeServicos _seEspecialidade;
        public AtendimentoController(IAtendimentoServicos seAtendimento, IEspecialidadeServicos seEspecialidade)
        {
            _seAtendimento = seAtendimento;
            _seEspecialidade = seEspecialidade;
        }


        [HttpGet]
        public async Task<IActionResult> Index(int id)
        {
            try
            {
                var lst = await _seEspecialidade.ListarAreas();
                TiposModel area = lst.Where(x => x.ID == id).SingleOrDefault();

                return View(area);
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpGet]
        public IActionResult Agendamento()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpGet]
        public IActionResult Agendar()
        {
            AtendimentoModel atendimento = new AtendimentoModel();
            return View(atendimento);
        }

        [HttpPost]
        public async Task<IActionResult> Agendar(AtendimentoModel model)
        {
            try
            {
                model.UsuarioLogado = this.User.GetUserId();
                await _seAtendimento.Cadastrar(model);
                return Json(new { success = true, redirectUrl = Url.Action(nameof(Agenda)) });
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edicao(int id)
        {
            try
            {
                var paciente = await _seAtendimento.ObterPaciente(id);
                return View(paciente);
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Editar(AtendimentoModel model)
        {
            try
            {
                model.UsuarioLogado = this.User.GetUserId();

                await _seAtendimento.Atualizar(model);

                return Json(new { success = true, redirectUrl = Url.Action(nameof(Agenda)) });
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpGet]
        public IActionResult Agenda()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> PesquisarAgenda(AtendimentoRQModel pesquisa, int Mes, int Ano)
        {
            try
            {
                DateTime hoje = DateTime.Now;
                pesquisa.DataIni = new DateTime(Ano, Mes, 1);
                pesquisa.DataFim = pesquisa.DataIni.UltimoDiaDoMes();

                List<PacienteConsultaModel> pacientes = await _seAtendimento.ListarPacientes(pesquisa);

                return PartialView("_tabelaAgenda", pacientes);
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GerarPDF(AtendimentoRQModel pesquisa, int Mes, int Ano)
        {
            try
            {
                DateTime hoje = DateTime.Now;
                pesquisa.DataIni = new DateTime(Ano, Mes, 1);
                pesquisa.DataFim = pesquisa.DataIni.UltimoDiaDoMes();

                var atendimentos = await _seAtendimento.ListarPacientes(pesquisa);

                var pdf = PDFExtensions.GerarTabelaPDF(
                        atendimentos,
                        $"Atendimentos - {Mes.ObterMesCompleto()}",
                        colunas:
                        [
                            ("Paciente", x => x.NomeCompleto!),
                            ("Telefone", x => x.Telefone.FormatarTelefone()),
                            ("Especialidade", x => string.Join("\n", x.Consultas.Select(c => c.Especialidade))),
                            ("Data", x => x.Consultas
                                            .OrderBy(c => c.DataAtendimento)
                                            .Select(c => c.DataAtendimento)
                                            .FirstOrDefault()
                                            ?.ToString("dd/MM/yyyy HH:mm"))
                        ]
                    );

                return File(pdf, "application/pdf", $"Atendimentos_{Mes.ObterMesCompleto()}.pdf");
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Deletar(int ID)
        {
            try
            {
                AtendimentoModel atendimento = new()
                {
                    DataDeletado = DateTime.Now,
                    UsuarioLogado = this.User.GetUserId(),
                    ID = ID
                };

                await _seAtendimento.Deletar(atendimento);
                return Json(new { success = true, detail = "Excluído com sucesso!" });
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Cancelar(AtendimentoModel model)
        {
            try
            {
                model.UsuarioLogado = this.User.GetUserId();
                model.DataAlteracao = DateTime.Now;
                model.ID = model.ID;

                await _seAtendimento.FinalizarCancelarAtendimento(model);
                return Json(new { success = true, detail = "Cancelado com sucesso!" });
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Confirmar(AtendimentoModel model)
        {
            try
            {
                model.UsuarioLogado = this.User.GetUserId();
                model.ID = model.ID;
                model.SituacaoID = "F";

                await _seAtendimento.FinalizarCancelarAtendimento(model);
                return Json(new { success = true, detail = "Atendimento encerrado com sucesso!" });
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> BuscarPacientes(string nome)
        {
            try
            {
                var pacientes = await _seAtendimento.ListarPacientes();

                if (!string.IsNullOrWhiteSpace(nome))
                {
                    pacientes = pacientes
                        .Where(x => x.NomeCompleto != null &&
                                    x.NomeCompleto.Contains(nome, StringComparison.OrdinalIgnoreCase))
                        .Take(20)
                        .ToList();
                }

                var resultado = pacientes.Select(x => new
                {
                    id = x.PacienteID,
                    text = x.NomeCompleto,
                    telefone = x.Telefone,
                    genero = x.Genero,
                    dataNascimento = x.DataNascimento?.ToString("dd/MM/yyyy"),
                    consultas = JsonConvert.SerializeObject(x.Consultas),
                });
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro", detail: ex.Message);
            }
        }
    }
}