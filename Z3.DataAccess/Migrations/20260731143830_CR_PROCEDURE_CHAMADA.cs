using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Z3.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class CR_PROCEDURE_CHAMADA : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE [dbo].[usp_chamada] @ID INT, @PessoaID INT,@ProfessorID INT, @Aluno VARCHAR(MAX), @Mes INT, @Ano INT
AS
BEGIN

--DECLARE @ProfessorID INT = NULL
--DECLARE @Aluno VARCHAR(MAX) = null --'MAR'
--DECLARE @Mes INT = NULL
--DECLARE @Ano INT = NULL
--DECLARE @DataEstudo2 DATE = null --'2026-02-01'
--DECLARE @ID INT = NULL --371
--DECLARE @PessoaID INT = 106

;WITH CTE_BASE AS (
SELECT ID
      ,C.ProfessorID
      ,PR.NomeCompleto AS Professor
      ,C.PessoaID
      ,A.NomeCompleto AS Aluno
      ,A.FotoPerfilURL
      ,ES.Descricao AS Estudo
      ,CAST(C.DataEstudo AS TIME(0)) AS Horario
      ,C.DataEstudo2 AS DataEstudo
      ,C.Presente
      ,CASE WHEN C.Presente = 1 THEN 'Presente' WHEN C.Presente = 0 THEN 'Ausente' ELSE 'Sem aula' END AS PresenteTxt
      ,CASE WHEN C.Presente = 1 THEN 'text-success' WHEN C.Presente = 0 THEN 'text-danger' ELSE 'text-secondary' END AS PresenteCor
      ,C.Licao
      ,C.Obs
      ,C.DataCriacao
      ,A.EstudaRemoto
  FROM [dbo].[Chamada] C WITH(NOLOCK)
  INNER JOIN Pessoas A WITH(NOLOCK) ON A.PessoaID = C.PessoaID
  INNER JOIN Pessoas PR WITH(NOLOCK) ON PR.PessoaID = C.ProfessorID
  LEFT JOIN Estudos ES WITH(NOLOCK) ON ES.ESTUDOID = A.EstudoID
  WHERE C.Deletado IS NULL
  AND (@ID IS NULL OR C.ID = @ID)
  AND (@PessoaID IS NULL OR C.PessoaID = @PessoaID)
  AND (@ProfessorID IS NULL OR ProfessorID = @ProfessorID)
  AND (@Aluno IS NULL OR A.NomeCompleto LIKE @Aluno + '%')
  AND (@Ano IS NULL OR LEFT(DataEstudo2,4) = @Ano)
  AND (@Mes IS NULL OR MONTH(DataEstudo2) = @Mes)
  )
  SELECT 
       ID
      ,ProfessorID
      ,Professor
      ,PessoaID
      ,Aluno
      ,FotoPerfilURL
      ,Estudo
      ,Horario
      ,DataEstudo
      ,EstudaRemoto
      ,Presente
      ,PresenteTxt
      ,PresenteCor
      ,Licao
      ,Obs
      ,DataCriacao
      ,CONCAT(LEFT(Horario,5),' - ',PresenteTxt ,' - ',Estudo,' (',Licao,')') AS Tooltip
  FROM CTE_BASE

END
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
            DROP PROCEDURE [dbo].[usp_chamada];
            """);
        }
    }
}
