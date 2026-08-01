using System.Data;
using Z5.API.Repository.Database;

namespace Z5.API.Repository
{
    public interface IProducaoRepository
    {
        Task<List<string>> ListarTabelas();
        Task<IEnumerable<dynamic>> LerTabela(string tabela);
    }

    public class ProducaoRepository : IProducaoRepository
    {
        private readonly IProducaoDapper _producao;

        public ProducaoRepository(IProducaoDapper producao)
        {
            _producao = producao;
        }

        public async Task<IEnumerable<dynamic>> LerTabela(string tabela)
        {
            try
            {
                string sql = $"SELECT * FROM {tabela}";

                return await _producao.QueryAsync<dynamic>(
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

                var tabelas = await _producao.QueryAsync<string>(sql: sql, commandType: System.Data.CommandType.Text);
                return tabelas.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
