using System.Data;
using Z1.Model;
using Z3.DataAccess.Database;

namespace Z3.DataAccess
{
    public interface IBairroDataAccess
    {
        Task<List<BairroModel>> ListarBairrosDrop(int congregacaoId);
        Task<int?> Inserir(BairroModel model);
        Task Atualizar(BairroModel model);
        Task Deletar(int id);
    }

    public class BairroDataAccess : IBairroDataAccess
    {
        private readonly IDapper _dapper;
        public BairroDataAccess(IDapper dapper)
        {
            _dapper = dapper;
        }

        public async Task Atualizar(BairroModel model)
        {
            try
            {
                string sql = @"
UPDATE [dbo].[Bairros]
SET 
    Nome = COALESCE(@Nome, Nome),
    CongregacaoID = COALESCE(@CongregacaoID, CongregacaoID)
WHERE ID = @ID
";

                await _dapper.ExecuteAsync(param: model,
                    sql: sql,
                    commandType: CommandType.Text);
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
DELETE FROM [dbo].[Bairros]
WHERE ID = @ID
";

                await _dapper.ExecuteAsync(param: new { ID = @id },
                    sql: sql,
                    commandType: CommandType.Text);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<int?> Inserir(BairroModel model)
        {
            {
                try
                {
                    string sql = @"
INSERT INTO [dbo].[Bairros]
(Nome, CongregacaoID)
VALUES
(
@Nome
,@CongregacaoID)

SELECT SCOPE_IDENTITY()
";

                    var ret = await _dapper.ExecuteAsync(param: model,
                        sql: sql,
                        commandType: CommandType.Text);

                    return ret;
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
        }

        public async Task<List<BairroModel>> ListarBairrosDrop(int congregacaoId)
        {
            {
                try
                {
                    string sql = @"
SELECT [ID]
      ,[Nome]
      ,CongregacaoID
  FROM [dbo].[Bairros]
WHERE CongregacaoID = @congregacaoId
";

                    var ret = await _dapper.QueryAsync<BairroModel>(param: new { congregacaoId = congregacaoId },
                        sql: sql,
                        commandType: CommandType.Text);
                    return ret;
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
        }
    }
}
