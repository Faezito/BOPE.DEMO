using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using MimeKit;
using Z1.Model;
using Z1.Model.Email;
using Z3.DataAccess;
using Microsoft.Extensions.Logging;

namespace Z2.Services.Externo
{
    public interface IEmailServicos
    {
        Task EnviarEmailAsync(string destinatario, string assunto, string corpoHtml);
        Task EnviarSenhaPorEmail(bool cadastro, UsuarioModel model);
        Task EnviarInteressadoPorEmail(InteressadoCadastroModel model);
        Task EnviarCestaPorEmail(CestaEntregaModel model);
        Task EnviarCestaPorEmail(CestaBasicaModel model, string? alteracoes);
        Task EnviarMovimentacaoPorEmail(MovimentacaoFinanceiraModel model);
        Task EnviarChamadaPorEmail(ChamadaEmailModel model);
        Task<EmailConfig> Obter(int id);
        Task<int?> Cadastro(EmailConfig model);
        Task Deletar(int id);
        Task<List<EmailConfig>> Listar(int? id);
    }

    public class EmailServicos : IEmailServicos
    {
        private string _email = "bope.jesus2@gmail.com";

        private readonly IEmailDataAccess _daEmail;
        private readonly IEmailTemplateRenderer _templateRenderer;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<EmailServicos> _logger;

        public EmailServicos(IEmailDataAccess daEmail, IWebHostEnvironment environment, IEmailTemplateRenderer templateRenderer, ILogger<EmailServicos> logger)
        {
            _daEmail = daEmail;
            _templateRenderer = templateRenderer;
            _environment = environment;
            _logger = logger;
        }

        public async Task EnviarEmailAsync(string destinatario, string assunto, string corpoHtml)
        {
            if (!_environment.IsProduction())
                destinatario = "matheusfae@gmail.com";

            var mensagem = new MimeMessage();
            EmailConfig model = await _daEmail.Obter(1);

            mensagem.From.Add(new MailboxAddress(
                model.FromName,
                model.Remetente
            ));

            mensagem.To.Add(MailboxAddress.Parse(destinatario));
            mensagem.Subject = assunto;

            mensagem.Body = new TextPart("html")
            {
                Text = corpoHtml
            };

            using var client = new SmtpClient();

            try
            {
                if (model.UseStartTls)
                {
                    await client.ConnectAsync(model.Server, model.Port, SecureSocketOptions.StartTls);
                }
                else if (model.UseSSL)
                {
                    await client.ConnectAsync(model.Server, model.Port, SecureSocketOptions.SslOnConnect);
                }
                else
                {
                    await client.ConnectAsync(model.Server, model.Port, SecureSocketOptions.None);
                }

                await client.AuthenticateAsync(model.Username, model.Password);
                await client.SendAsync(mensagem);
            }
            catch (Exception ex)
            {
                _logger.LogError("0000: ERRO DE EMAIL - Erro ao conectar ao serviço de email. Contate um administrador.", ex);

                // TODO: Implementar um mecanismo de retry ou fallback para garantir que o email seja enviado mesmo em caso de falhas temporárias no serviço de email.
                // TODO: Caso não seja possível enviar o email, considerar armazenar a mensagem em um banco de dados para tentar enviar posteriormente e notificar um administrador por email.
            }
            finally
            {
                await client.DisconnectAsync(true);
            }
        }

        public async Task<int?> Cadastro(EmailConfig model)
        {
            if (model.ID.HasValue)
            {
                return await _daEmail.Atualizar(model);
            }
            return await _daEmail.Inserir(model);
        }

        public async Task Deletar(int id)
        {
            await _daEmail.Deletar(id);
        }

        public async Task<List<EmailConfig>> Listar(int? id)
        {
            return await _daEmail.Listar(id);
        }

        public async Task<EmailConfig> Obter(int id)
        {
            return await _daEmail.Obter(id);
        }

        public async Task EnviarSenhaPorEmail(bool cadastro, UsuarioModel model)
        {
            string primeiroNome = model.NomeCompleto.Split(" ")[0];
            string assunto = cadastro ? "Bem-vindo ao BOPE irmão, sua conta está pronta!" : "Recuperação de senha - BOPE";
            string template = cadastro ? "CadastroUsuario" : "RecuperacaoSenha";

            var corpo = await _templateRenderer.RenderizarAsync(template, new Dictionary<string, string>
                    {
                        { "primeiroNome", primeiroNome },
                        { "Usuario",      model.Usuario },
                        { "Senha",        model.Senha },
                        { "Link",         "bope.runasp.net" }
                    });
            await EnviarEmailAsync(model.Email.Trim(), assunto, corpo);
        }

        public async Task EnviarInteressadoPorEmail(InteressadoCadastroModel model)
        {
            if (model.Interessado == null || model.Interessado == false)
                return;

            string assunto = string.Empty;
            string corpo = string.Empty;

            assunto = "Novo interessado! - Portal do BOPE";
            corpo = $@"
Um novo interessado foi cadastrado no sistema: <br/>
Nome: {model.NomeCompleto}<br/>
Bairro: {model.Bairro}<br/>
Quem cadastrou: {model.Professor}
                    ";

            await EnviarEmailAsync(_email, assunto, corpo);
        }

        public async Task EnviarCestaPorEmail(CestaEntregaModel model)
        {
            string assunto = string.Empty;
            string corpo = string.Empty;

            assunto = "Nova entrega de Cesta Básica! - Portal do BOPE";
            corpo = $@"
<h3>Uma cesta básica foi entregue: </h3><br/>
Cesta Básica: {model.Cesta}<br/>
Quem entregou: {model.Entregador}<br/>
Quantidade restante: {model.Quantidade}
                    ";

            await EnviarEmailAsync(_email, assunto, corpo);
        }

        public async Task EnviarCestaPorEmail(CestaBasicaModel model, string? alteracoes)
        {
            string assunto = string.Empty;
            string corpo = string.Empty;

            assunto = "Alteração em uma cesta básica! - Portal do BOPE";
            corpo = $@"
Uma alteração foi feita em uma cesta básica: <br/>
Nome: {model.Descricao}<br/>
Quem alterou: {model.UsuarioAlteracao} <br/>
Alterações: {alteracoes} 

                    ";

            await EnviarEmailAsync(_email, assunto, corpo);
        }

        public async Task EnviarChamadaPorEmail(ChamadaEmailModel model)
        {
            string assunto = string.Empty;
            string corpo = string.Empty;

            assunto = "Novo relatório de estudo bíblico! - Portal do BOPE";
            corpo = $@"
<h3>Resumo do estudo:</h3> <br/>
<b>Professor</b>: {model.Professor}<br/>
<b>Aluno(s)</b>: {model.Alunos}<br/>
<b>Estudo</b>: {model.Estudo}<br/>
<b>Lição</b>: {model.LicaoID}<br/>
<b>Data</b>: {model.DataEstudo}<br/>
";

            await EnviarEmailAsync(_email, assunto, corpo);
        }

        public async Task EnviarMovimentacaoPorEmail(MovimentacaoFinanceiraModel model)
        {
            string assunto = string.Empty;
            string corpo = string.Empty;

            assunto = $"Nova {model.Tipo} Financeira Cadastrada! - Portal do BOPE";
            corpo = $@"
<h3>Resumo da Movimentação financeira:</h3> <br/>
<b>Quem realizou</b>: {model.Usuario}<br/>
<b>Tipo</b>: {model.Tipo}<br/>
<b>Valor</b>: {model.Valor}<br/>
<b>Lição</b>: {model.Motivo} - {model.Descricao}<br/>";

            await EnviarEmailAsync(_email, assunto, corpo);
        }
    }
}
