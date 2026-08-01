using Microsoft.Data.SqlClient;
using System.Data;
using Z1.Model;
using Z3.DataAccess.Database;

namespace Z3.DataAccess
{
    public interface IAtendimentoDataAccess
    {
        Task<List<AtendimentoModel>> ListarAtendimento(AtendimentoRQModel model);
        Task<List<AtendimentoModel>> ListarAtendimentos();
        Task<List<AtendimentoModel>> ListarAtendimentos(AtendimentoRQModel model);
        Task<List<Funcionamento>> ListarFuncionamento(AtendimentoModel model);
        Task<int?> Inserir(AtendimentoModel model);
        Task<int?> InserirPaciente(AtendimentoModel model);
        Task<int?> Atualizar(AtendimentoModel model);
        Task Deletar(AtendimentoModel model);
        Task DeletarAtendimentos(AtendimentoModel model);

        Task<PacienteConsultaModel> ObterPaciente(int PacienteID);
        Task<List<PacienteConsultaModel>> ListarPacientes();
        Task<List<ConsultaModel>> ListarAtendimentosPaciente(int PacienteID);
        Task DeletarPaciente(int PacienteID);
    }

    public class AtendimentoDataAccess : IAtendimentoDataAccess
    {
        private readonly IDapper _dapper;
        public AtendimentoDataAccess(IDapper dapper)
        {
            _dapper = dapper;
        }

        public async Task<int?> Atualizar(AtendimentoModel model)
        {
            try
            {
                string sql = @"
UPDATE [atendimentos].[Consultas]
SET
    [NomeCompleto]  = COALESCE(@NomeCompleto, [NomeCompleto]),
    [PacienteID]      = COALESCE(@PacienteID, [PacienteID]),
    [EspecialidadeID]  = COALESCE(@EspecialidadeID, [EspecialidadeID]),
    [EspecialistaID]  = COALESCE(@EspecialistaID, [EspecialistaID]),
    [AreaID]            = COALESCE(@AreaID, [AreaID]),
    [DataAtendimento]   = COALESCE(@DataAtendimento, [DataAtendimento]),
    [Telefone]          = COALESCE(@Telefone, [Telefone]),
    [DataNascimento]    = COALESCE(@DataNascimento, [DataNascimento]),
    [Custo]           = COALESCE(@Custo, [Custo]),
    [SituacaoID]      = COALESCE(@SituacaoID, [SituacaoID]),
    [Observacao]      = COALESCE(@Observacao, [Observacao]),
    [DataCriacao]     = COALESCE(@DataCriacao, [DataCriacao]),
    [UsuarioLogado]   = COALESCE(@UsuarioLogado, [UsuarioLogado])

OUTPUT      inserted.PacienteID
WHERE       (PacienteID = @ID OR ID = @ID);
";

                return await _dapper.ExecuteAsync(sql: sql, commandType: System.Data.CommandType.Text, param: model);
            }
            catch (SqlException ex)
            {
                TratarErrosSQL.TratarErroUnique(ex);
                throw;
            }
        }

        public async Task Deletar(AtendimentoModel model)
        {
            try
            {
                string sql = @"
UPDATE [atendimentos].[Consultas]
SET
NomeCompleto = NULL,
Telefone = NULL,
[Observacao] = NULL,
SituacaoID = 'E',
[DataDeletado] = @DataDeletado,
[UsuarioLogado] = @UsuarioLogado
WHERE ID = @ID;
";

                await _dapper.ExecuteAsync(sql: sql, commandType: System.Data.CommandType.Text, param: model);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task DeletarAtendimentos(AtendimentoModel model)
        {
            try
            {
                string sql = @"
DELETE FROM [atendimentos].[Consultas]
WHERE PacienteID = @PacienteID;
";

                await _dapper.ExecuteAsync(sql: sql, commandType: System.Data.CommandType.Text, param: model);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> Inserir(AtendimentoModel model)
        {
            try
            {
                string sql = @"
INSERT INTO [atendimentos].[Consultas]
      (
       PacienteID
      ,[Genero]
      ,[DataNascimento]
      ,EspecialidadeID
      ,EspecialistaID
      ,[AreaID]
      ,TipoID   
      ,[DataAtendimento]
      ,[Custo]
      ,[SituacaoID]
      ,[Observacao]
      ,[DataCriacao]
      ,[UsuarioLogado])
VALUES (
       @PacienteID
      ,@Genero
      ,@DataNascimento
      ,@EspecialidadeID
      ,@EspecialistaID
      ,@AreaID
      ,@TipoID
      ,@DataAtendimento
      ,@Custo
      ,@SituacaoID
      ,@Observacao
      ,@DataCriacao
      ,@UsuarioLogado
)
SELECT SCOPE_IDENTITY()
";

                return await _dapper.ExecuteAsync(sql: sql, commandType: System.Data.CommandType.Text, param: model);
            }
            catch (SqlException ex)
            {
                TratarErrosSQL.TratarErroUnique(ex);
                throw;
            }
        }

        public async Task<int?> InserirPaciente(AtendimentoModel model)
        {
            try
            {
                string sql = @"
INSERT INTO [atendimentos].[Pacientes]
      (
      [NomeCompleto]
      ,[Genero]
      ,[Telefone]
      ,DataNascimento
)
VALUES (
       @NomeCompleto
      ,@Genero
      ,@Telefone
      ,@DataNascimento
)
SELECT SCOPE_IDENTITY()
";

                return await _dapper.ExecuteAsync(sql: sql, commandType: System.Data.CommandType.Text, param: model);
            }
            catch (SqlException ex)
            {
                TratarErrosSQL.TratarErroUnique(ex);
                throw;
            }
        }

        public async Task<List<AtendimentoModel>> ListarAtendimento(AtendimentoRQModel model)
        {
            try
            {
                string sql = @"[dbo].[usp_listar_atendimentos]";

                var obj = new
                {
                    ID = model.ID,
                    DataIni = model.DataIni,
                    DataFim = model.DataFim,
                    EspecialidadeID = model.EspecialidadeID,
                    PacienteID = model.PacienteID
                };

                var ret = await _dapper.QueryAsync<AtendimentoModel>(sql: sql, commandType: CommandType.StoredProcedure, param: obj);
                return ret;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<List<AtendimentoModel>> ListarAtendimentos(AtendimentoRQModel model)
        {
            try
            {
                string sql = @"
SELECT 
        C.PacienteID
        ,C.ID
        ,C.[DataNascimento]
        ,C.[EspecialidadeID]
        ,E.Descricao AS Especialidade
        ,C.[AreaID]
        ,C.[DataAtendimento]
        ,C.[Custo]
        ,C.[SituacaoID]
        ,CASE
            WHEN SituacaoID = 'R' THEN 'Agendado'
            WHEN SituacaoID = 'C' THEN 'Confirmado'
            WHEN SituacaoID = 'E' THEN 'Excluído'
            WHEN SituacaoID = 'F' THEN 'Finalizado'
            WHEN SituacaoID = 'A' THEN 'Ausente'
            WHEN SituacaoID = 'J' THEN 'Justificado'
            END AS Situacao
        ,C.[Observacao]
        ,C.[TipoID]
    FROM [atendimentos].[Consultas] C
    INNER JOIN atendimentos.Especializacoes E ON E.ID = C.EspecialidadeID
    WHERE   C.DataDeletado IS NULL
    AND     ((@DataIni IS NULL AND @DataFim IS NULL) OR (C.DataAtendimento BETWEEN @DataIni AND @DataFim))
    AND     (@ID IS NULL OR C.ID = @ID)
    AND     (@EspecialidadeID IS NULL OR C.EspecialidadeID = @EspecialidadeID)
";

                var obj = new
                {
                    ID = model.ID,
                    DataIni = model.DataIni,
                    DataFim = model.DataFim,
                    EspecialidadeID = model.EspecialidadeID,
                    PacienteID = model.PacienteID
                };

                var ret = await _dapper.QueryAsync<AtendimentoModel>(sql: sql, commandType: CommandType.Text, param: obj);
                return ret;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<List<Funcionamento>> ListarFuncionamento(AtendimentoModel model)
        {
            try
            {
                string sql = @"
    SELECT [ID]
      ,[EspecialistaID]
      ,[DiaID]
      ,[ManhaAbertura]
      ,[ManhaFechamento]
      ,[TardeAbertura]
      ,[TardeFechamento]
        FROM [atendimentos].[PessoasJuridicasFuncionamento]
        WHERE EspecialistaID = @EspecialistaID
  AND(@PessoaJuridicaID IS NULL OR PessoaJuridicaID = @PessoaJuridicaID)
  AND DiaID = DATEPART(WEEKDAY, @Data)
  AND @Hora BETWEEN
          COALESCE(ManhaAbertura, TardeAbertura)
      AND
          COALESCE(TardeFechamento, ManhaFechamento)
  AND(
         ManhaFechamento IS NULL
      OR TardeAbertura IS NULL
      OR @Hora NOT BETWEEN ManhaFechamento AND TardeAbertura
  )
";

                var ret = await _dapper.QueryAsync<Funcionamento>(sql: sql, commandType: CommandType.Text, param: model);
                return ret;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<List<ConsultaModel>> ListarAtendimentosPaciente(int PacienteID)
        {
            try
            {
                string sql = @"usp_listar_atendimentos_paciente";

                var ret = await _dapper.QueryAsync<ConsultaModel>(sql: sql, commandType: CommandType.StoredProcedure, param: new { PacienteID = PacienteID });
                return ret;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<PacienteConsultaModel> ObterPaciente(int PacienteID)
        {
            try
            {
                string sql = @"
SELECT P.[PacienteID]
      ,P.[NomeCompleto]
      ,P.[Genero]
      ,P.[Telefone]
      ,P.DataNascimento
      ,MAX(C.DataAtendimento) AS UltimoAtendimento
  FROM [atendimentos].[Pacientes] P
  INNER JOIN atendimentos.Consultas C ON C.PacienteID = P.PacienteID
  WHERE P.PacienteID = @PacienteID
  AND   C.DataDeletado IS NULL
  GROUP BY
  P.[PacienteID]
      ,P.[NomeCompleto]
      ,P.[Genero]
      ,P.[Telefone]
      ,P.DataNascimento
";

                var ret = await _dapper.QuerySingleOrDefaultAsync<PacienteConsultaModel>(sql: sql, commandType: CommandType.Text, param: new { PacienteID = PacienteID });
                return ret;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task DeletarPaciente(int PacienteID)
        {
            try
            {
                string sql = @"DELETE FROM [atendimentos].[Pacientes] WHERE PacienteID = @PacienteID";
                await _dapper.ExecuteAsync(sql: sql, commandType: CommandType.Text, param: new { PacienteID = PacienteID });
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<List<PacienteConsultaModel>> ListarPacientes()
        {
            try
            {
                string sql = @"
SELECT P.[PacienteID]
      ,P.[NomeCompleto]
      ,P.[Genero]
      ,P.[Telefone]
      ,P.DataNascimento
      ,MAX(C.DataAtendimento) AS UltimoAtendimento
  FROM [atendimentos].[Pacientes] P
  INNER JOIN atendimentos.Consultas C ON C.PacienteID = P.PacienteID
  GROUP BY
  P.[PacienteID]
      ,P.[NomeCompleto]
      ,P.[Genero]
      ,P.[Telefone]
      ,P.DataNascimento
";

                var ret = await _dapper.QueryAsync<PacienteConsultaModel>(sql: sql, commandType: CommandType.Text);
                return ret;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<List<AtendimentoModel>> ListarAtendimentos()
        {
            try
            {
                string sql = @"
    SELECT
        C.PacienteID
        ,C.[DataNascimento]
        ,C.[EspecialidadeID]
        ,E.Descricao AS Especialidade
        , C.[AreaID]
        ,C.[DataAtendimento]
        ,C.[Custo]
        ,C.[SituacaoID]
        ,CASE
            WHEN SituacaoID = 'R' THEN 'Reservado'
            WHEN SituacaoID = 'C' THEN 'Confirmado'
            WHEN SituacaoID = 'E' THEN 'Excluído'
            WHEN SituacaoID = 'F' THEN 'Finalizado'
            WHEN SituacaoID = 'A' THEN 'Ausente'
            WHEN SituacaoID = 'J' THEN 'Justificado'
            END AS Situacao
        ,C.[Observacao]
        ,C.[TipoID]
    FROM[atendimentos].[Consultas] C
    INNER JOIN atendimentos.Especializacoes E ON E.ID = C.EspecialidadeID
";
                var ret = await _dapper.QueryAsync<AtendimentoModel>(sql: sql, commandType: CommandType.Text);
                return ret;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}