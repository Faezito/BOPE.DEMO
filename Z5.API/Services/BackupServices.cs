using Z5.API.Repository;
using System.Linq;
using Microsoft.Data.SqlClient;

namespace Z5.API.Services
{
    public interface IBackupServices
    {
        Task ExecutarBackup();
    }

    public class BackupServices : IBackupServices
    {
        private readonly IBackupRepository _backup;
        private readonly IProducaoRepository _producao;
        public BackupServices(IBackupRepository backup, IProducaoRepository producao)
        {
            _backup = backup;
            _producao = producao;
        }

        public async Task ExecutarBackup()
        {
            var tabelas = await _producao.ListarTabelas();
            foreach (var tabela in tabelas)
            {
                var dados = await _producao.LerTabela(tabela);

                if (!dados.Any())
                    continue;

                var sql = ObterSql(tabela, dados.First());

                try
                {
                    await _backup.TruncarTabela(tabela);
                    foreach (var dado in dados)
                    {
                        await _backup.InserirDados(sql, dado);
                    }
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 208)
                    {
                        continue;
                    }
                }
            }
        }

        private string ObterSql(string tabela, dynamic item)
        {
            var props = (IDictionary<string, object>)item;
            var colunas = string.Join(", ", props.Keys);
            var parametros = string.Join(", ", props.Keys.Select(k => "@" + k));

            string sql = @$"
IF OBJECTPROPERTY(OBJECT_ID('{tabela}'), 'TableHasIdentity') = 1
BEGIN
    SET IDENTITY_INSERT {tabela} ON
END

INSERT INTO {tabela} 
({colunas}) 
VALUES 
({parametros})

IF OBJECTPROPERTY(OBJECT_ID('{tabela}'), 'TableHasIdentity') = 1
BEGIN
    SET IDENTITY_INSERT {tabela} OFF
END
";
            return sql;
        }

    }
}
