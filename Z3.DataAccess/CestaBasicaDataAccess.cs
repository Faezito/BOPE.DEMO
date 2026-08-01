using Microsoft.Data.SqlClient;
using System.Web.Razor.Parser.SyntaxTree;
using Z1.Model;
using Z3.DataAccess.Database;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Z3.DataAccess
{
    public interface ICestaBasicaDataAccess
    {
        public Task<int?> Inserir(CestaBasicaModel model);
        public Task<int?> Atualizar(CestaBasicaModel model);
        public Task<int?> AdicionarEstoque(CestaBasicaModel model);
        public Task<int?> RemoverEstoque(CestaBasicaModel model);
        public Task<List<CestaBasicaModel>> Listar();
        public Task<CestaBasicaModel> Obter(int id);
        public Task DeletarCesta(int id);
        public Task DeletarEntrega(int id);


        public Task<List<CestaBasicaBeneficiarioModel>> ListarCestasEntregues(int? tipoId = null);
        public Task<List<CestaBasicaBeneficiarioModel>> ListarDesclassificados();
        public Task<List<CestaBasicaBeneficiarioModel>> ListarBeneficiariosPJ();
        public Task<int?> RegistrarSaida(CestaEntregaModel model);
    }
    public class CestaBasicaDataAccess : ICestaBasicaDataAccess
    {
        private readonly IDapper _dapper;

        public CestaBasicaDataAccess(IDapper dapper)
        {
            _dapper = dapper;
        }


        public async Task<int?> Atualizar(CestaBasicaModel model)
        {
            try
            {
                string sql = @"
UPDATE [dbo].[CestasBasicas] SET
Descricao = COALESCE(@Descricao, Descricao),
Itens = COALESCE(@Itens, Itens),
Custo = COALESCE(@Custo, Custo),
Quantidade = COALESCE(@Quantidade, Quantidade),
EstoqueMin = COALESCE(@EstoqueMin, EstoqueMin),
DataAlteracao = COALESCE(@DataAlteracao, DataAlteracao),
UsuarioLogado = COALESCE(@UsuarioLogado, UsuarioLogado)
OUTPUT INSERTED.ID
WHERE ID = @ID
";

                return await _dapper.ExecuteAsync(sql: sql, commandType: System.Data.CommandType.Text, param: model);
            }
            catch (SqlException ex)
            {
                TratarErrosSQL.TratarErroUnique(ex);
                throw;
            }
        }

        public async Task<int?> Inserir(CestaBasicaModel model)
        {
            try
            {
                string sql = @"
INSERT INTO dbo.CestasBasicas
(
Descricao,
Itens,
Custo,
Quantidade,
EstoqueMin,
DataAlteracao,
UsuarioLogado
)
OUTPUT INSERTED.ID
VALUES(
@Descricao,
@Itens,
@Custo,
@Quantidade,
@EstoqueMin,
@DataAlteracao,
@UsuarioLogado
);
";

                return await _dapper.ExecuteAsync(sql: sql, commandType: System.Data.CommandType.Text, param: model);
            }
            catch (SqlException ex)
            {
                TratarErrosSQL.TratarErroUnique(ex);
                throw;
            }
        }

        public async Task<List<CestaBasicaModel>> Listar()
        {
            try
            {
                string sql = @"SELECT * FROM dbo.CestasBasicas";

                return await _dapper.QueryAsync<CestaBasicaModel>(sql: sql, commandType: System.Data.CommandType.Text);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<CestaBasicaModel> Obter(int id)
        {
            try
            {
                string sql = @"
SELECT * FROM dbo.CestasBasicas
WHERE ID = @id
";

                return await _dapper.QuerySingleOrDefaultAsync<CestaBasicaModel>(param: new { id = id }, sql: sql, commandType: System.Data.CommandType.Text);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<int?> RegistrarSaida(CestaEntregaModel model)
        {
            try
            {
                string sql = @"
INSERT INTO dbo.CestasEntregas
(
PessoaID,
EntregadorID,
CestaID,
DataEntrega,
DataAlteracao,
UsuarioLogado
)
OUTPUT INSERTED.ID
VALUES(
@PessoaID,
@EntregadorID,
@CestaID,
@DataEntrega,
@DataAlteracao,
@UsuarioLogado
);
";

                return await _dapper.ExecuteAsync(sql: sql, commandType: System.Data.CommandType.Text, param: model);
            }
            catch (SqlException ex)
            {
                TratarErrosSQL.TratarErroUnique(ex);
                throw;
            }
        }

        public async Task<int?> AdicionarEstoque(CestaBasicaModel model)
        {
            try
            {
                string sql = @"
UPDATE dbo.CestasBasicas 
SET 
Quantidade += @Quantidade, 
UsuarioLogado = @UsuarioLogado,
DataAlteracao = @DataAlteracao 
OUTPUT INSERTED.ID
WHERE ID = @ID
";

                return await _dapper.ExecuteAsync(sql: sql, commandType: System.Data.CommandType.Text, param: model);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<int?> RemoverEstoque(CestaBasicaModel model)
        {
            try
            {
                string sql = @"
UPDATE dbo.CestasBasicas 
SET 
Quantidade -= 1, 
UsuarioLogado = @UsuarioLogado,
DataAlteracao = @DataAlteracao 
OUTPUT INSERTED.ID
WHERE ID = @ID
";

                return await _dapper.ExecuteAsync(sql: sql, commandType: System.Data.CommandType.Text, param: model);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<List<CestaBasicaBeneficiarioModel>> ListarBeneficiariosPJ()
        {
            try
            {
                string sql = @"
SELECT 
P.PessoaID,
P.NomeCompleto,
P.Telefone,
P.FotoPerfilURL,
CONCAT(E.Rua, ', ', E.Numero, ', ', E.Bairro) AS EnderecoReduzido,
CONCAT(E.Rua, ', ', E.Numero, ', ', E.Bairro, ', ', E.Cidade) AS EnderecoCompleto,
CE.DataEntrega,
CE.EntregadorID,
P.TipoID,
PS.NomeCompleto AS Entregador,
CASE WHEN CE.DataEntrega IS NULL THEN 0 ELSE 1 END AS Entregue
FROM [dbo].[Pessoas] P
LEFT JOIN PessoasEnderecos PE ON PE.PessoaID = P.PessoaID AND PE.TipoID = 1
LEFT JOIN Enderecos E ON E.ID = PE.EnderecoID
LEFT JOIN CestasEntregas CE ON CE.PessoaID = P.PessoaID
LEFT JOIN Pessoas PS ON PS.PessoaID = CE.EntregadorID
WHERE P.DataDeletado IS NULL
AND P.TipoID BETWEEN 0 AND 19
AND P.CestaBasica = 1
AND (CE.DataEntrega IS NULL OR MONTH(CE.DataEntrega) = MONTH(GETDATE()))
";

                return await _dapper.QueryAsync<CestaBasicaBeneficiarioModel>(sql: sql, commandType: System.Data.CommandType.Text);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task DeletarCesta(int id)
        {
            try
            {
                string sql = @"DELETE FROM dbo.CestasBasicas WHERE ID = @ID";

                await _dapper.ExecuteAsync(sql: sql, commandType: System.Data.CommandType.Text, param: new { ID = id });
            }
            catch (SqlException ex)
            {
                throw;
            }
        }

        public async Task<List<CestaBasicaBeneficiarioModel>> ListarCestasEntregues(int? tipoId = null)
        {
            try
            {
                string sql = @"
SELECT TOP 10
CE.ID,
CE.CestaID,
CB.Descricao AS NomeCesta,
CE.PessoaID,
PE.NomeCompleto,
PE.Telefone,
(EN.Rua + ', ' + EN.Numero + ', ' + EN.Bairro) AS EnderecoReduzido,
(EN.Rua + ', ' + EN.Numero + ', ' + EN.Bairro + ', ' + EN.Cidade + ', ' + EN.Estado) AS EnderecoCompleto,
CE.EntregadorID,
ENTREGADOR.NomeCompleto AS Entregador,
CE.DataEntrega,
PE.TipoID
FROM CestasEntregas CE
INNER JOIN Pessoas PE WITH(NOLOCK) ON PE.PessoaID = CE.PessoaID AND PE.DataDeletado IS NULL
INNER JOIN Pessoas ENTREGADOR WITH(NOLOCK) ON ENTREGADOR.PessoaID = CE.EntregadorID
INNER JOIN CestasBasicas CB ON CB.ID = CE.CestaID
LEFT JOIN PessoasEnderecos PEN WITH(NOLOCK) ON PEN.PessoaID = CE.PessoaID AND PEN.TipoID = 1
LEFT JOIN Enderecos EN WITH(NOLOCK) ON EN.ID = PEN.EnderecoID
WHERE(CE.Deletado IS NULL OR CE.Deletado = 0)
ORDER BY DataEntrega DESC
";

                return await _dapper.QueryAsync<CestaBasicaBeneficiarioModel>(sql: sql, commandType: System.Data.CommandType.Text, param: new { tipoId }) ?? new List<CestaBasicaBeneficiarioModel>();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<List<CestaBasicaBeneficiarioModel>> ListarDesclassificados()
        {
            try
            {
                string sql = @"
SELECT
    P.PessoaID,
    P.NomeCompleto,
    PR.Faltas,
    (EN.Rua + ', ' + EN.Numero + ', ' + EN.Bairro) AS EnderecoReduzido,
    (EN.Rua + ', ' + EN.Numero + ', ' + EN.Bairro + ', ' + EN.Cidade + ', ' + EN.Estado) AS EnderecoCompleto,
    P.Telefone,
    P.CestaBasica
FROM Presencas PR
INNER JOIN Pessoas P ON P.PessoaID = PR.PessoaID
LEFT JOIN PessoasEnderecos PE ON PE.PessoaID = P.PessoaID AND PE.TipoID = 1
LEFT JOIN Enderecos EN ON EN.ID = PE.EnderecoID
WHERE PR.DataDesclassificado IS NOT NULL
                    ";

                return await _dapper.QueryAsync<CestaBasicaBeneficiarioModel>(sql: sql, commandType: System.Data.CommandType.Text) ?? new List<CestaBasicaBeneficiarioModel>();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task DeletarEntrega(int id)
        {
            try
            {
                string sql = @"UPDATE dbo.CestasEntregas SET Deletado = 1 WHERE ID = @ID";

                await _dapper.ExecuteAsync(sql: sql, commandType: System.Data.CommandType.Text, param: new { ID = id });
            }
            catch (SqlException ex)
            {
                throw;
            }
        }
    }
}
