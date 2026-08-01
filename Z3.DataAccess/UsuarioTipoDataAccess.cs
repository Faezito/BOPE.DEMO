using Microsoft.Data.SqlClient;
using System.Data;
using Z1.Model;
using Z3.DataAccess.Database;

namespace Z3.DataAccess
{
    public interface IUsuarioTipoDataAccess
    {
        Task DeletarTipo(TiposModel model);
        Task InserirTipo(TiposModel model);
        Task<int?> NovaSituacao(TiposModel model);
        Task<List<TiposModel>> ListarTipos();
        Task<List<TiposModel>> ListarSituacoes();
        Task<int?> AtualizarSituacao(TiposModel model);
    }

    public class UsuarioTipoDataAccess : IUsuarioTipoDataAccess
    {
        private readonly IDapper _dapper;

        public UsuarioTipoDataAccess(IDapper dapper)
        {
            _dapper = dapper;
        }

        public async Task<List<TiposModel>> ListarTipos()
        {
            try
            {
                string sql = @"
SELECT [ID]
,[Tipo] AS Descricao
FROM [dbo].[UsuariosTipos]
";
                var ret = await _dapper.QueryAsync<TiposModel>(sql: sql, commandType: CommandType.Text);
                return ret;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<List<TiposModel>> ListarSituacoes()
        {
            try
            {
                string sql = @"
SELECT [ID]
      ,[Descricao]
      ,Cor
  FROM [dbo].[PessoasSituacoes]
";

                var ret = await _dapper.QueryAsync<TiposModel>(sql: sql, commandType: CommandType.Text);
                return ret;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task DeletarTipo(TiposModel model)
        {
            try
            {
                string sql = @"DELETE FROM  [dbo].[UsuariosTipos] WHERE ID = @ID";

                await _dapper.ExecuteAsync(sql: sql, commandType: CommandType.Text, param: model);
            }
            catch (SqlException ex)
            {
                TratarErrosSQL.TratarErroUnique(ex);
                throw;
            }
        }

        public async Task InserirTipo(TiposModel model)
        {
            try
            {
                string sql = @"
INSERT INTO [dbo].[UsuariosTipos] (
ID, Tipo
)
OUTPUT INSERTED.ID
VALUES (
@ID, @Descricao
)
";
                await _dapper.ExecuteAsync(sql: sql, commandType: CommandType.Text, param: model);
            }
            catch (SqlException ex)
            {
                TratarErrosSQL.TratarErroUnique(ex);
                throw;
            }
        }

        public async Task<int?> NovaSituacao(TiposModel model)
        {
            try
            {
                string sql = @"
INSERT INTO [dbo].[PessoasSituacoes] (
Descricao
,Cor
)
OUTPUT INSERTED.ID
VALUES (
@Descricao
,@Cor
)
";
                return await _dapper.ExecuteAsync(sql: sql, commandType: CommandType.Text, param: model);
            }
            catch (SqlException ex)
            {
                TratarErrosSQL.TratarErroUnique(ex);
                throw;
            }
        }

        public async Task<int?> AtualizarSituacao(TiposModel model)
        {
            try
            {
                string sql = @"
UPDATE [dbo].[PessoasSituacoes] SET
Descricao = @Descricao
,Cor = @Cor
OUTPUT INSERTED.ID
WHERE ID = @ID
";
                return await _dapper.ExecuteAsync(sql: sql, commandType: CommandType.Text, param: model);
            }
            catch (SqlException ex)
            {
                TratarErrosSQL.TratarErroUnique(ex);
                throw;
            }
        }
    }
}
