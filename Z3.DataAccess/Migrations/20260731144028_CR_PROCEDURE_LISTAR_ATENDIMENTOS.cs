using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Z3.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class CR_PROCEDURE_LISTAR_ATENDIMENTOS : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE [dbo].[usp_listar_atendimentos] @ID INT, @DataIni DATETIME, @DataFim DATETIME, @EspecialidadeID INT = NULL, @PacienteID INT
    AS

    BEGIN
    --DECLARE  @ID INT = null
    --        ,@DataIni DATETIME = '2026-05-01 00:00:00'
    --        ,@DataFim DATETIME = '2026-05-31 23:59:59'
    --        ,@EspecialidadeID INT = NULL
    --        ,@PacienteID INT = NULL

;WITH CTE_BASE AS (
SELECT 
        P.PacienteID
        ,P.[NomeCompleto]
        ,CASE WHEN C.[Genero] = 'M' THEN 'Masculino' ELSE 'Feminino' END AS Genero
        ,P.[Telefone]
        ,C.[DataNascimento]
        ,C.[EspecialidadeID]
        ,E.Descricao AS Especialidade
        ,C.[AreaID]
        ,C.[DataAtendimento]
        ,C.[Custo]
        ,C.[SituacaoID]
        ,CASE
            WHEN SituacaoID = 'R' THEN 'Reservado'
            END AS Situacao
        ,C.[Observacao]
        ,C.[TipoID]
    FROM [atendimentos].[Consultas] C
    INNER JOIN atendimentos.Especializacoes E ON E.ID = C.EspecialidadeID
    INNER JOIN atendimentos.Pacientes P ON P.PacienteID = C.PacienteID
    WHERE   C.DataDeletado IS NULL
    AND     ((@DataIni IS NULL AND @DataFim IS NULL) OR (C.DataAtendimento BETWEEN @DataIni AND @DataFim))
    AND     (@ID IS NULL OR C.ID = @ID)
    AND     (@EspecialidadeID IS NULL OR C.EspecialidadeID = @EspecialidadeID)
    AND     C.SituacaoID NOT IN ('F', 'A', 'J', 'E')
)     
SELECT 
     PacienteID
    ,[NomeCompleto]
    ,[Genero]
    ,[Telefone]
    ,[DataNascimento]
    ,STRING_AGG([EspecialidadeID], ',') AS EspecialidadeIDs
    ,STRING_AGG(Especialidade, ',') AS Especialidade
    ,STRING_AGG([AreaID], ',') AS AreaIDs
    ,[DataAtendimento]
    ,[Custo]
    ,[SituacaoID]
    ,Situacao
    ,[Observacao]
    ,[TipoID]
FROM CTE_BASE
GROUP BY
     PacienteID
    ,[NomeCompleto]
    ,[Genero]
    ,[Telefone]
    ,[DataNascimento]
    ,[DataAtendimento]
    ,[Custo]
    ,[SituacaoID]
    ,Situacao
    ,[Observacao]
    ,[TipoID]
ORDER BY DataAtendimento, NomeCompleto

END
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
            DROP PROCEDURE [dbo].[usp_listar_atendimentos];
            """);
        }
    }
}
