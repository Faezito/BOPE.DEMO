using Microsoft.Data.SqlClient;
using System.Data;
using Z5.API.Repository.Database;

namespace Z5.API.Repository
{
    public interface IBackupRepository
    {
        Task<List<string>> ListarTabelas();
        Task<List<dynamic>> LerTabela(string tabela);
        Task TruncarTabela(string tabela);
        Task InserirDados(string sql, dynamic objeto);
    }

    public class BackupRepository : IBackupRepository
    {
        private readonly IBackupDapper _backup;

        public BackupRepository(IBackupDapper backup)
        {
            _backup = backup;
        }

        public async Task InserirDados(string sql, dynamic objeto)
        {
            try
            {
                await _backup.ExecuteAsync(
                    sql: sql,
                    param: objeto,
                    commandType: CommandType.Text);
            }
            catch (SqlException ex)
            {
                throw;
            }
        }

        public async Task<List<dynamic>> LerTabela(string tabela)
        {
            try
            {
                string sql = $"SELECT * FROM {tabela}";

                return await _backup.QueryAsync<dynamic>(
                    sql: sql,
                    commandType: CommandType.Text);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<string>> ListarTabelas()
        {
            try
            {
                string sql = @"
SELECT TABLE_SCHEMA + '.' + TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
";

                var tabelas = await _backup.QueryAsync<string>(sql: sql, commandType: System.Data.CommandType.Text);
                return tabelas.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task TruncarTabela(string tabela)
        {
            try
            {
                string sql = $"TRUNCATE TABLE {tabela}";

                await _backup.ExecuteAsync(
                    sql: sql,
                    commandType: CommandType.Text);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
