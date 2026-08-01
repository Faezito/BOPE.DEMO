using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Z3.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class CR_PROCEDURE_LISTAR_PESSOAS_PAGINADO : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE [dbo].[listar_pessoas_paginado] 
@PessoaID INT, 
@NomeCompleto VARCHAR(MAX), 
@CPF VARCHAR(MAX), 
@Bairro VARCHAR(MAX), 
@UF VARCHAR(2), 
@SituacaoID INT, 
@TipoID INT, 
@TipoIDs VARCHAR(MAX), 
@ProfessorID INT, 
@Pagina INT = 1, 
@Quantidade INT = 10, 
@UsuarioTipoID INT, 
@estudaEmCasa BIT = null, 
@CestaBasica BIT = null, 
@Email VARCHAR(MAX) = NULL
AS
BEGIN

--DECLARE 
-- @PessoaID INT = null,
-- @SituacaoID INT = NULL,
-- @NomeCompleto VARCHAR(MAX) = NULL,
-- @CPF VARCHAR(MAX) = NULL,
-- @Bairro VARCHAR(MAX) = NULL,
-- @UF VARCHAR(2) = NULL,
-- @TipoID INT = null,
-- @TipoIDs VARCHAR(MAX) = null,
-- @ProfessorID INT = NULL,
-- @UsuarioTipoID INT = null,
-- @Pagina INT = 1,
-- @Quantidade INT = 30,
-- @estudaEmCasa BIT = null,
-- @CestaBasica BIT = null,
-- @Email VARCHAR(MAX) = null

SET NOCOUNT ON;
DECLARE @offset INT = (@Pagina - 1) * @Quantidade;

;WITH CTE_LICAO AS (
SELECT
C.PessoaID,
C.Licao,
C.DataEstudo
FROM Chamada C
INNER JOIN
(
    SELECT
    PessoaID,
    MAX(DataEstudo) AS UltimaData
    FROM Chamada
    GROUP BY PessoaID
) U
    ON U.PessoaID = C.PessoaID
   AND U.UltimaData = C.DataEstudo
)


SELECT
      COUNT(1) OVER() AS TotalRegistros
      ,P.PessoaID
      ,P.NomeCompleto
      ,P.Usuario
      ,P.Email
      ,P.CPF
      ,P.Telefone
      ,CASE WHEN P.Genero = 'M' THEN 'Masculino'
            WHEN P.Genero = 'F' THEN 'Feminino'
            ELSE 'Outro' END AS GeneroTxt
      ,P.Genero
      ,[Tipo]
      ,P.TipoID
      ,P.DataNascimento
      ,P.DataAlteracao
      ,P.UsuarioLogado
      ,P.DataCriacao
      ,P.FotoPerfilURL
      ,P.FotoPerfilPublicID
      ,P.SituacaoID
      ,PS.Descricao AS Situacao
      ,P.ProjetoIndicacaoID
      ,PR.Descricao AS Projeto
      ,PP.ProfessorID
      ,Prof.NomeCompleto AS Professor
      ,PS.Descricao AS Situacao
      ,PS.Cor AS SituacaoCor
      ,ES.Descricao AS EstudoBiblico
      ,L.Licao
      ,P.SenhaTemporaria
      ,P.EstudaEmCasa
      ,P.EstudaRemoto
      ,P.CestaBasica
      ,P.StatusCivilID
      ,P.EstudoID
      ,SC.Descricao AS StatusCivil
FROM [dbo].[Pessoas] P WITH(NOLOCK)
LEFT JOIN UsuariosTipos T WITH(NOLOCK) ON T.ID = P.TipoID
LEFT JOIN PessoasSituacoes PS ON P.SituacaoID = PS.ID
LEFT JOIN Estudos ES ON P.EstudoID = ES.ESTUDOID
LEFT JOIN StatusCivis SC ON SC.ID = P.StatusCivilID
LEFT JOIN CTE_LICAO L ON L.PessoaID = P.PessoaID

LEFT JOIN PessoasProfessores PP ON PP.PessoaID = P.PessoaID
LEFT JOIN Pessoas Prof ON PP.ProfessorID = Prof.PessoaID AND Prof.TipoID = 5
LEFT JOIN Projetos PR ON P.ProjetoIndicacaoID = PR.PROJETOID
WHERE P.DataDeletado IS NULL
AND (@PessoaID IS NULL OR P.PessoaID = @PessoaID)
AND (@NomeCompleto IS NULL OR P.NomeCompleto LIKE CONCAT(@NomeCompleto, '%'))
AND (@SituacaoID IS NULL OR P.SituacaoID = @SituacaoID)
AND (@TipoID IS NULL OR P.TipoID = @TipoID)
AND (@TipoIDs IS NULL OR P.TipoID IN (SELECT TRY_CAST(value AS INT) FROM STRING_SPLIT(@TipoIDs, ',')))
AND (@ProfessorID IS NULL OR PP.ProfessorID = @ProfessorID)
AND (@estudaEmCasa IS NULL OR P.EstudaEmCasa = @estudaEmCasa)
AND (@CestaBasica IS NULL OR P.CestaBasica = @CestaBasica)
AND (@UsuarioTipoID IS NULL OR P.TipoID >= @UsuarioTipoID)
AND (@Email IS NULL OR P.Email = @Email)
ORDER BY NomeCompleto
OFFSET @offset ROWS
FETCH NEXT @Quantidade ROWS ONLY

END
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
            DROP PROCEDURE [dbo].[sp_listar_pessoas_paginado];
            """);
        }
    }
}
