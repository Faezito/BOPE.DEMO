using Microsoft.AspNetCore.Hosting;

namespace Z2.Services.Externo
{
    public interface IEmailTemplateRenderer
    {
        Task<string> RenderizarAsync(string nomeTemplate, Dictionary<string, string> valores);
    }

    public class EmailTemplateRenderer : IEmailTemplateRenderer
    {
        private readonly IWebHostEnvironment _environment;

        public EmailTemplateRenderer(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string> RenderizarAsync(string nomeTemplate, Dictionary<string, string> valores)
        {
            var caminho = Path.Combine(
                _environment.WebRootPath,
                "templates", "Email",
                $"{nomeTemplate}.html"
            );

            if (!File.Exists(caminho))
                throw new FileNotFoundException($"Template '{nomeTemplate}' não encontrado.");

            var html = await File.ReadAllTextAsync(caminho);

            foreach (var (chave, valor) in valores)
                html = html.Replace($"{{{{{chave}}}}}", valor ?? string.Empty);

            return html;
        }
    }
}