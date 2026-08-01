using Z1.Model;
using Z3.DataAccess.Database;

namespace Z3.DataAccess
{
    public interface IPresencaDataAccess
    {
        Task AdicionarPresenca(PresencaModel presenca);
        Task AdicionarFalta(PresencaModel presenca);
        Task<List<CestaBasicaBeneficiarioModel>> ListarPresencas();
        Task<PresencaModel?> ObterPresencaPorPessoaID(int pessoaID);
        Task InserirRegistro(PresencaModel presenca);
        Task AtualizarRegistro(PresencaModel presenca);
        Task RemoverRegistro(int pessoaID);
        Task ZerarPresencas(PresencaModel presenca);
        Task ZerarFaltas(PresencaModel presenca);
        Task AtualizarDesclassificado(PresencaModel presenca);
    }

    public class PresencaDataAccess : IPresencaDataAccess
    {
        private readonly IDapper _db;
        public PresencaDataAccess(IDapper db)
        {
            _db = db;
        }
        public async Task AdicionarFalta(PresencaModel presenca)
        {
            try
            {
                string sql = @"
UPDATE dbo.Presencas SET 
Faltas = Faltas + 1,
UsuarioLogado = @UsuarioLogado,
DataAlteracao = @DataAlteracao
WHERE PessoaID = @PessoaID
";
                await _db.ExecuteAsync(sql, System.Data.CommandType.Text, presenca);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task AdicionarPresenca(PresencaModel presenca)
        {
            try
            {
                string sql = @"
UPDATE dbo.Presencas SET 
Presencas = Presencas + 1,
UsuarioLogado = @UsuarioLogado,
DataAlteracao = @DataAlteracao
WHERE PessoaID = @PessoaID
";
                await _db.ExecuteAsync(sql, System.Data.CommandType.Text, presenca);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task AtualizarRegistro(PresencaModel presenca)
        {
            try
            {
                string sql = @"
UPDATE dbo.Presencas SET 
Presencas = COALESCE(@Presencas, Presencas),
Faltas = COALESCE(@Faltas, Faltas),
UsuarioLogado = @UsuarioLogado,
DataAlteracao = @DataAlteracao,
DataDesclassificado = COALESCE(@DataDesclassificado, DataDesclassificado)
WHERE PessoaID = @PessoaID
";
                await _db.ExecuteAsync(sql, System.Data.CommandType.Text, presenca);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task InserirRegistro(PresencaModel presenca)
        {
            try
            {
                string sql = @"
INSERT INTO dbo.Presencas (PessoaID, Presencas, Faltas, UsuarioLogado, DataAlteracao, DataCriacao)
VALUES (@PessoaID, @Presencas, @Faltas, @UsuarioLogado, @DataAlteracao, @DataCriacao)
";
                await _db.ExecuteAsync(sql, System.Data.CommandType.Text, presenca);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<CestaBasicaBeneficiarioModel>> ListarPresencas()
        {
            try
            {
                string sql = @"
SELECT 
PR.Id,
PR.PessoaId,
PE.NomeCompleto,
PE.Telefone,
(EN.Rua + ', ' + EN.Numero + ', ' + EN.Bairro) AS EnderecoReduzido,
(EN.Rua + ', ' + EN.Numero + ', ' + EN.Bairro + ', ' + EN.Cidade + ', ' + EN.Estado) AS EnderecoCompleto,
PR.Presencas,
PR.Faltas,
PR.DataAlteracao,
PE.TipoID,
CASE 
	WHEN Presencas >= 4 THEN 'success' 
	WHEN (Presencas < 4 AND Faltas < 3) THEN 'secondary' 
	WHEN Faltas >= 3 THEN 'danger'
	ELSE 'secondary'
	END AS CestaCor,
PE.CestaBasica
FROM Presencas PR WITH(NOLOCK)
INNER JOIN Pessoas PE WITH(NOLOCK) ON PE.PessoaID = PR.PessoaId AND PE.DataDeletado IS NULL AND PE.CestaBasica = 1 AND PE.TipoID = 20 AND PE.SituacaoID < 9
LEFT JOIN PessoasEnderecos PEN WITH(NOLOCK) ON PEN.PessoaID = PR.PessoaId AND PEN.TipoID = 1
LEFT JOIN Enderecos EN WITH(NOLOCK) ON EN.ID = PEN.EnderecoID
";
                return await _db.QueryAsync<CestaBasicaBeneficiarioModel>(sql, System.Data.CommandType.Text);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<PresencaModel?> ObterPresencaPorPessoaID(int pessoaID)
        {
            try
            {
                string sql = @"
SELECT 
Id, 
PessoaID, 
Presencas, 
Faltas, 
CASE 
    WHEN Presencas >= 4 THEN 1 
    ELSE 0 
    END AS RecebeCesta 
FROM dbo.Presencas
WHERE PessoaID = @PessoaID
";
                return await _db.QuerySingleOrDefaultAsync<PresencaModel>(sql: sql, commandType: System.Data.CommandType.Text, param: new { PessoaID = pessoaID });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task AtualizarDesclassificado(PresencaModel presenca)
        {
            try
            {
                string sql = @"
UPDATE dbo.Presencas SET 
DataDesclassificado = @DataDesclassificado
WHERE PessoaID = @PessoaID
";
                await _db.ExecuteAsync(sql, System.Data.CommandType.Text, presenca);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task RemoverRegistro(int pessoaID)
        {
            try
            {
                string sql = @"
DELETE FROM dbo.Presencas
WHERE PessoaID = @PessoaID
";
                await _db.ExecuteAsync(sql, System.Data.CommandType.Text, pessoaID);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task ZerarFaltas(PresencaModel presenca)
        {
            try
            {
                string sql = @"
UPDATE dbo.Presencas SET
Faltas = 0,
DataAlteracao = @DataAlteracao,
UsuarioLogado = @UsuarioLogado
WHERE PessoaID = @PessoaID
";
                await _db.ExecuteAsync(sql, System.Data.CommandType.Text, presenca);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task ZerarPresencas(PresencaModel presenca)
        {
            try
            {
                string sql = @"
UPDATE dbo.Presencas SET
Presencas = 0,
DataAlteracao = @DataAlteracao,
UsuarioLogado = @UsuarioLogado
WHERE PessoaID = @PessoaID
";
                await _db.ExecuteAsync(sql, System.Data.CommandType.Text, presenca);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
