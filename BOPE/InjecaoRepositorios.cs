using Z3.DataAccess;
using Z3.DataAccess.Externo;
using Z3.DataAccess.Interno;
using Z3.DataAccess.Relatorios;

namespace BOPE
{
    public static class InjecaoRepositorios
    {
        public static IServiceCollection Repositorio(this IServiceCollection services)
        {
            services.AddScoped<IAPIsDataAccess, APIsDataAccess>();
            services.AddScoped<IUsuarioDataAccess, UsuarioDataAccess>();
            services.AddScoped<IEnderecoDataAccess, EnderecoDataAccess>();
            services.AddScoped<IEmailDataAccess, EmailDataAccess>();
            services.AddScoped<IEstudoDataAccess, EstudoDataAccess>();
            services.AddScoped<IProjetoDataAccess, ProjetoDataAccess>();
            services.AddScoped<IProfessorDataAccess, ProfessorDataAccess>();
            services.AddScoped<IAtendimentoDataAccess, AtendimentoDataAccess>();
            services.AddScoped<IInteressadoDataAccess, InteressadoDataAccess>();
            services.AddScoped<IEspecialidadeDataAccess, EspecialidadeDataAccess>();
            services.AddScoped<IPessoaJuridicaDataAccess, PessoaJuridicaDataAccess>();
            services.AddScoped<IMovimentacaoFinanceiraDataAccess, MovimentacaoFinanceiraDataAccess>();
            services.AddScoped<ICestaBasicaDataAccess, CestaBasicaDataAccess>();
            services.AddScoped<ILimparTabelas, LimparTabelas>();
            services.AddScoped<IChamadoDataAccess, ChamadoDataAccess>();
            services.AddScoped<IBairroDataAccess, BairroDataAccess>();
            services.AddScoped<IRelAtendimentoDataAccess, RelAtendimentoDataAccess>();
            services.AddScoped<IRelAlunosDataAccess, RelAlunosDataAccess>();
            services.AddScoped<IPresencaDataAccess, PresencaDataAccess>();
            services.AddScoped<IDevUpdateDataAccess, DevUpdateDataAccess>();
            services.AddScoped<IUsuarioTipoDataAccess, UsuarioTipoDataAccess>();

            services.AddScoped<ILogDeErroRepository, LogDeErroRepository>();

            return services;
        }
    }
}
