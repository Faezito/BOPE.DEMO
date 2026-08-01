using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Z3.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class CR_PROCEDURE_LISTAR_ATENDIMENTOS_PACIENTE : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE [dbo].[usp_listar_atendimentos_paciente] 
@PacienteID INT 

AS
BEGIN

--DECLARE @PacienteID INT = 1144

SELECT C.[ID]
      ,C.PacienteID
      ,C.[EspecialistaID]
      ,P.NomeFantasia AS Especialista
      ,C.[EspecialidadeID]
      ,CASE WHEN C.EspecialistaID IS NULL THEN C.EspecialidadeID ELSE C.EspecialistaID END AS EspecialidadeLista
      ,E.Descricao AS Especialidade
      ,C.[AreaID]
      ,A.Descricao AS Area
      ,C.[DataAtendimento]
      ,C.[Custo]
      ,C.[SituacaoID]
      ,C.[Observacao]
      ,C.[TipoID]
      ,C.DataDeletado
  FROM [atendimentos].[Consultas] C
  INNER JOIN atendimentos.Areas A ON A.ID = C.AreaID
  INNER JOIN atendimentos.Especializacoes E ON E.ID = C.EspecialidadeID
  LEFT JOIN atendimentos.PessoasEspecialidades PE ON PE.PessoaID = C.EspecialistaID
  LEFT JOIN PessoasJuridicas P ON P.PessoaJuridicaID = PE.PessoaID
  WHERE PacienteID = @PacienteID
  AND   C.DataDeletado IS NULL
  AND   C.SituacaoID NOT IN ('F', 'A', 'J', 'E')

END
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
            DROP PROCEDURE [dbo].[usp_listar_atendimentos_paciente];
            """);
        }
    }
}
