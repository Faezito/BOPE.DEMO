using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Z3.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class CR_VIEW_OBTER_PACIENTE : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE [dbo].[usp_obter_paciente] 
@PacienteID INT 

AS
BEGIN

--DECLARE @PacienteID INT = 1143

SELECT P.[PacienteID]
      ,P.[NomeCompleto]
      ,P.[Genero]
      ,P.[Telefone]
      ,P.DataNascimento
      ,MAX(C.DataAtendimento) AS DataAtendimento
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

END
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
            DROP PROCEDURE [dbo].[usp_obter_paciente];
            """);
        }
    }
}
