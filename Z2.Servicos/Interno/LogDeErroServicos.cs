using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using Z1.Model.Interno;
using Z2.Services.Externo;
using Z3.DataAccess.Interno;

namespace Z2.Servicos.Interno
{
    public interface ILogDeErroServicos
    {
        Task LogarErro(Exception ex, string path);
        Task<List<LogDeErroModel>> Listar();
        Task<LogDeErroModel?> Obter(int id);
        Task Deletar(int id);
    }

    public class LogDeErroServicos : ILogDeErroServicos
    {
        private ILogDeErroRepository _repo;
        private IEmailServicos _emailServicos;
        private IWebHostEnvironment _webHostEnvironment;
        public LogDeErroServicos(ILogDeErroRepository repo, IEmailServicos emailServicos,
            IWebHostEnvironment webHostEnvironment)
        {
            _repo = repo;
            _emailServicos = emailServicos;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task Deletar(int id)
        {
            var erro = await Obter(id);
            if (erro == null) return;
            await _repo.Deletar(erro);
        }

        public async Task<List<LogDeErroModel>> Listar()
        {
            var logs = await _repo.Listar();
            return logs;
        }

        public async Task LogarErro(Exception ex, string path)
        {
            LogDeErroModel log = new LogDeErroModel
            {
                Erro = ex.Message,
                ErroUrl = path,
                ErroJson = JsonConvert.SerializeObject(ex)
            };
            await _repo.LogarErro(log);

            if (_webHostEnvironment.IsProduction())
                _emailServicos.EnviarEmailAsync("matheusmfae@gmail.com", "Novo erro registrado no BOPE", ex.Message);
        }

        public async Task<LogDeErroModel?> Obter(int id)
        {
            return await _repo.Obter(id);
        }
    }
}
