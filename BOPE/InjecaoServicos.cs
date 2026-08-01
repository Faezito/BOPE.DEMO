using Z1.Model;
using Z2.Services.Externo;
using Z2.Servicos;
using Z2.Servicos.AgendaInterna;
using Z2.Servicos.Externo;
using Z2.Servicos.Interno;
using Z2.Servicos.Lib;
using Z2.Servicos.Relatorios;

namespace BOPE
{
    public static class InjecaoServicos
    {
        public static IServiceCollection Servicos(this IServiceCollection services)
        {
            services.AddHostedService<UpdatesBackgroundService>();
            services.AddScoped<IAPIsServicos, APIsServicos>();
            services.AddScoped<IGeminiServicos, GeminiServicos>();
            services.AddScoped<IUsuarioServicos, UsuarioServicos>();
            services.AddScoped<IEnderecoServicos, EnderecoServicos>();
            services.AddScoped<IEmailServicos, EmailServicos>();
            services.AddScoped<IAmazonS3Servicos, AmazonS3Servicos>();
            services.AddScoped<ICloudinaryServicos, CloudinaryServicos>();
            services.AddScoped<IEstudoServicos, EstudoServicos>();
            services.AddScoped<IProjetoServicos, ProjetoServicos>();
            services.AddScoped<IProfessorServicos, ProfessorServicos>();
            services.AddScoped<IAtendimentoServicos, AtendimentoServicos>();
            services.AddScoped<IInteressadoServicos, InteressadoServicos>();
            services.AddScoped<IEspecialidadeServicos, EspecialidadeServicos>();
            services.AddScoped<IPessoaJuridicaServicos, PessoaJuridicaServicos>();
            services.AddScoped<IMovimentacaoFinanceiraServicos, MovimentacaoFinanceiraServicos>();
            services.AddScoped<ICestaBasicaServicos, CestaBasicaServicos>();
            services.AddScoped<IViaCepServicos, ViaCepServicos>();
            services.AddScoped<IDevToolsServicos, DevToolsServicos>();
            services.AddScoped<IClientFactoryPost, ClientFactoryPost>();
            services.AddScoped<IClientFactoryGet, ClientFactoryGet>();
            services.AddScoped<IClientFactoryPut, ClientFactoryPut>();
            services.AddScoped<IClientFactoryDelete, ClientFactoryDelete>();
            services.AddScoped<IChamadoServicos, ChamadoServicos>();
            services.AddScoped<IBairroServicos, BairroServicos>();
            services.AddScoped<IRelAtendimentoServicos, RelAtendimentoServicos>();
            services.AddScoped<IRelAlunoServicos, RelAlunoServicos>();
            services.AddScoped<IPresencaServicos, PresencaServicos>();
            services.AddScoped<IDevUpdateServicos, DevUpdateServicos>();
            services.AddScoped<IUsuarioTipoServicos, UsuarioTipoServicos>();
            services.AddScoped<IEmailTemplateRenderer, EmailTemplateRenderer>();

            services.AddScoped<ILogDeErroServicos, LogDeErroServicos>();
            services.AddScoped(typeof(ICRUDGenerico<>), typeof(CRUDGenerico<>));
            services.AddScoped<IDataEspecialServicos, DataEspecialServicos>();
            services.AddScoped<IFeriadosAPI, FeriadosAPI>();
            services.AddScoped<ISetorServicos, SetorServicos>();
            services.AddScoped<IEventoServicos, EventoServicos>();
            services.AddScoped<IAgendaServicos, AgendaServicos>();
            services.AddScoped<IAnotacaoServicos, AnotacaoServicos>();

            return services;
        }
    }
}
