using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Z3.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class CR_PROCEDURE_LISTAR_PESSOAS : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE [dbo].[listar_pessoas]
@PessoaID INT, 
@NomeCompleto VARCHAR(MAX), 
@CPF VARCHAR(MAX), 
@Bairro VARCHAR(MAX), 
@UF VARCHAR(2), 
@SituacaoID INT, 
@TipoID INT, 
@ProfessorID INT, 
@estudaEmCasa BIT = null

AS
BEGIN

--DECLARE 
-- @PessoaID INT = NULL,
-- @SituacaoID INT = NULL,
-- @NomeCompleto VARCHAR(MAX) = NULL,
-- @CPF VARCHAR(MAX) = NULL,
-- @Bairro VARCHAR(MAX) = NULL,
-- @UF VARCHAR(2) = NULL,
-- @TipoID INT = NULL,
-- @ProfessorID INT = NULL,
-- @estudaEmCasa BIT = null

--;WITH CTE_AGENDA AS (
--SELECT PessoaID,
--       [1] AS DOMINGO,
--       [2] AS SEGUNDA,
--       [3] AS TERCA,
--       [4] AS QUARTA,
--       [5] AS QUINTA,
--       [6] AS SEXTA,
--       [7] AS SABADO
--FROM (
--    SELECT PessoaID, DiaID, Horario 
--    FROM PessoasDiasDeEstudo
--) AS SourceTable
--PIVOT (
--    MAX(Horario)
--    FOR DiaID IN ([1], [2], [3], [4],[5],[6],[7])
--) AS PivotTable)

;WITH CTE_DIASSTRING AS (
    SELECT 
        PessoaID,
        STRING_AGG(
            CASE DiaID 
                WHEN 1 THEN 'Domingo' WHEN 2 THEN 'Segunda' WHEN 3 THEN 'Terça'
                WHEN 4 THEN 'Quarta'  WHEN 5 THEN 'Quinta'  WHEN 6 THEN 'Sexta' 
                WHEN 7 THEN 'Sábado' 
            END, ', '
        ) WITHIN GROUP (ORDER BY DiaID) AS DiasAtivos
    FROM (SELECT DISTINCT PessoaID, DiaID FROM PessoasDiasDeEstudo WHERE Horario IS NOT NULL) AS Sub
    GROUP BY PessoaID
)

, CTE_DIASINTSTRING AS (
    SELECT 
        PessoaID,
        STRING_AGG(
            CASE DiaID 
                WHEN 1 THEN '1' WHEN 2 THEN '2' WHEN 3 THEN '3'
                WHEN 4 THEN '4'  WHEN 5 THEN '5'  WHEN 6 THEN '6' 
                WHEN 7 THEN '7' 
            END, ', '
        ) WITHIN GROUP (ORDER BY DiaID) AS DiasAtivos
    FROM (SELECT DISTINCT PessoaID, DiaID FROM PessoasDiasDeEstudo WHERE Horario IS NOT NULL) AS Sub
    GROUP BY PessoaID
)

,CTE_LICAO AS (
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

SELECT P.PessoaID
      ,P.NomeCompleto
      ,P.Usuario
      ,P.Email
      ,P.Senha
      ,P.CPF
      ,P.Telefone
      ,CASE WHEN P.Genero = 'M' THEN 'Masculino'
            WHEN P.Genero = 'F' THEN 'Feminino'
            ELSE 'Outro' END AS GeneroTxt
      ,P.Genero
      ,[Tipo]
      ,P.TipoID
      ,P.DataNascimento
      ,E.ID
      ,E.Rua
      ,E.Numero
      ,E.Bairro
      ,E.Cidade
      ,E.Estado
      ,E.UF
      ,E.Complemento
      ,E.Regiao
      ,E.ID AS EnderecoID
      ,CASE 
          WHEN E.Complemento IS NOT NULL THEN (E.Rua + ', ' + E.Numero + ', ' + E.Complemento + ', ' + E.Bairro + ', ' + E.Cidade + ', ' + E.UF) 
          ELSE (E.Rua + ', ' + E.Numero + ', ' + E.Bairro + ', ' + E.Cidade + ' - ' + E.UF) 
      END
      AS EnderecoCompleto
      ,CASE 
          WHEN E.Complemento IS NOT NULL THEN (E.Rua + ', ' + E.Numero + ', ' + E.Complemento) 
          ELSE (E.Rua + ', ' + E.Numero) 
      END
      AS EnderecoReduzido
      ,P.DataAlteracao
      ,P.UsuarioLogado
      ,P.DataCriacao
      ,P.FotoPerfilURL
      ,P.FotoPerfilPublicID
      ,P.SituacaoID
      ,PS.Descricao AS Situacao
      ,PS.Cor AS SituacaoCor
      ,P.ProjetoIndicacaoID
      ,PR.Descricao AS Projeto
      ,PP.ProfessorID
      ,Prof.NomeCompleto AS Professor
      ,PS.Descricao AS Situacao
      ,ES.Descricao AS EstudoBiblico
      ,L.Licao
      ,DIAS.DiasAtivos AS DiasEstudo
      ,DIASS.DiasAtivos AS DiasEstudoIDsString
      ,P.SenhaTemporaria
      ,P.EstudaEmCasa
      ,P.EstudaRemoto
      ,P.CestaBasica
      ,P.StatusCivilID
      ,SC.Descricao AS StatusCivil
      ,P.EstudoID
FROM [dbo].[Pessoas] P WITH(NOLOCK)
LEFT JOIN UsuariosTipos T WITH(NOLOCK) ON T.ID = P.TipoID
LEFT JOIN PessoasEnderecos PE WITH(NOLOCK) ON PE.PessoaID = P.PessoaID AND PE.TipoID = 1
LEFT JOIN Enderecos E WITH(NOLOCK) ON E.ID = PE.EnderecoID
LEFT JOIN PessoasSituacoes PS WITH(NOLOCK) ON P.SituacaoID = PS.ID
LEFT JOIN Estudos ES WITH(NOLOCK) ON P.EstudoID = ES.ESTUDOID
LEFT JOIN CTE_DIASSTRING DIAS ON DIAS.PessoaID = P.PessoaID
LEFT JOIN CTE_DIASINTSTRING DIASS ON DIASs.PessoaID = P.PessoaID
LEFT JOIN StatusCivis SC WITH(NOLOCK) ON SC.ID = P.StatusCivilID
LEFT JOIN CTE_LICAO L ON L.PessoaID = P.PessoaID

LEFT JOIN PessoasProfessores PP WITH(NOLOCK) ON PP.PessoaID = P.PessoaID
LEFT JOIN Pessoas Prof WITH(NOLOCK) ON PP.ProfessorID = Prof.PessoaID
LEFT JOIN Projetos PR WITH(NOLOCK) ON P.ProjetoIndicacaoID = PR.PROJETOID
WHERE P.DataDeletado IS NULL
AND (@PessoaID IS NULL OR P.PessoaID = @PessoaID)
AND (@NomeCompleto IS NULL OR P.NomeCompleto LIKE CONCAT(@NomeCompleto, '%'))
AND (@Bairro IS NULL OR Bairro = @Bairro)
AND (@SituacaoID IS NULL OR P.SituacaoID = @SituacaoID)
AND (@TipoID IS NULL OR P.TipoID = @TipoID)
AND (@ProfessorID IS NULL OR PP.ProfessorID = @ProfessorID)
AND (@estudaEmCasa IS NULL OR P.EstudaEmCasa = @estudaEmCasa)

END
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
            DROP PROCEDURE [dbo].[sp_listar_pessoas];
            """);
        }
    }
}
