using Z1.Model;
using Z1.Model.APIs;
using Z3.DataAccess.Database;

namespace Z3.DataAccess
{
    public interface IDevUpdateDataAccess
    {
        Task<int?> Inserir(DevToolsUpdateModel chamado);
        Task<int?> Atualizar(DevToolsUpdateModel chamado);
        Task<List<DevToolsUpdateModel>> Listar();
        Task Deletar(int id);
    }
    public class DevUpdateDataAccess : IDevUpdateDataAccess
    {
        private readonly IDapper _dapper;
        public DevUpdateDataAccess(IDapper dapper)
        {
            _dapper = dapper;
        }

        public async Task<int?> Inserir(DevToolsUpdateModel chamado)
        {
            try
            {
                string sql = @"
INSERT INTO [ti].[Atualizacoes] (
[Titulo]
,[Texto]
,[DataAtualizacao]
)
VALUES (
@Titulo
,@Texto
,@DataAtualizacao
)
";
                int? id = await _dapper.ExecuteAsync(sql: sql, System.Data.CommandType.Text, param: chamado);
                return id;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<int?> Atualizar(DevToolsUpdateModel chamado)
        {
            try
            {
                string sql = @"
UPDATE [ti].[Atualizacoes]
SET [titulo] = COALESCE(@titulo, [titulo]),
    [texto] = COALESCE(@texto, [texto]),
    [dataAtualizacao] = COALESCE(@dataAtualizacao, [dataAtualizacao])

OUTPUT INSERTED.id
WHERE id = @id
";
                int? id = await _dapper.ExecuteAsync(sql: sql, System.Data.CommandType.Text, param: chamado);
                return id;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<List<DevToolsUpdateModel>> Listar()
        {
            try
            {
                string sql = @"
SELECT [id]
      ,[titulo]
      ,[texto]
      ,[dataAtualizacao]
FROM [ti].[Atualizacoes]
ORDER BY dataAtualizacao DESC
";
                var chamados = await _dapper.QueryAsync<DevToolsUpdateModel>(sql: sql, System.Data.CommandType.Text);
                return chamados.ToList();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task Deletar(int id)
        {
            try
            {
                string sql = @"
DELETE FROM [ti].[Atualizacoes]
WHERE id = @id
";
                await _dapper.ExecuteAsync(sql: sql, System.Data.CommandType.Text, param: new { id });
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
