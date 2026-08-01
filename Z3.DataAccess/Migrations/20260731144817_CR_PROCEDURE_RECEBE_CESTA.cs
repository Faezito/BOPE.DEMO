using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Z3.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class CR_PROCEDURE_RECEBE_CESTA : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE [dbo].[usp_recebe_cesta_basica] 
@data DATE = NULL 

--@PessoaID INT = NULL

AS
SET NOCOUNT ON

--DECLARE @PessoaID INT = NULL
--DECLARE @data DATE = NULL

IF @data IS NULL
	SET @data = GETDATE()

;WITH CTE_FALTAS AS (
SELECT
C.PessoaID
,SUM(CASE WHEN Presente = 0 THEN 1 ELSE 0 END) AS Faltas
FROM dbo.Chamada c WITH(NOLOCK)
INNER JOIN dbo.Pessoas P ON P.PessoaID = C.PessoaID AND P.CestaBasica = 1
WHERE LEFT(C.DataEstudo2, 7) = LEFT(@data, 7)
AND C.Deletado IS NULL
GROUP BY C.PessoaID
), 

CTE_PRESENCAS AS (
SELECT
C.PessoaID
,LEFT(DataEstudo2, 4) AS Ano
,SUM(CASE WHEN Presente = 1 THEN 1 ELSE 0 END) AS Presencas
FROM dbo.Chamada c WITH(NOLOCK) 
INNER JOIN dbo.Pessoas P ON P.PessoaID = C.PessoaID AND P.CestaBasica = 1
WHERE LEFT(C.DataEstudo2, 7) = LEFT(@data, 7)
AND C.Deletado IS NULL
GROUP BY C.PessoaID,LEFT(C.DataEstudo2, 4)
),

CTE_PESSOAS AS (
SELECT 
P.PessoaID
,P.NomeCompleto
,P.Telefone
,P.FotoPerfilURL
,(E.Rua + ', ' + E.Numero + ', ' + E.Bairro) AS EnderecoReduzido
,(E.Rua + ', ' + E.Numero + ', ' + E.Bairro + ', ' + E.Cidade + ', ' + E.Estado) AS EnderecoCompleto
,Presencas
,C.Faltas
,CASE WHEN Presencas >= 4 THEN 'Sim' ELSE 'Não' END AS RecebeCesta
,CASE 
	WHEN Presencas >= 4 THEN 'success' 
	WHEN (Presencas < 4 AND Faltas < 3) THEN 'secondary' 
	WHEN Faltas >= 3 THEN 'danger'
	ELSE 'secondary'
	END AS CestaCor
,P.CestaBasica
FROM dbo.Pessoas P WITH(NOLOCK)
INNER JOIN dbo.PessoasEnderecos PE WITH(NOLOCK) ON PE.PessoaID = P.PessoaID
INNER JOIN dbo.Enderecos E WITH(NOLOCK) ON E.ID = PE.EnderecoID AND PE.TipoID = 1
LEFT JOIN CTE_FALTAS C WITH(NOLOCK) ON C.PessoaID = P.PessoaID
LEFT JOIN CTE_PRESENCAS PR WITH(NOLOCK) ON PR.PessoaID = P.PessoaID
WHERE P.CestaBasica = 1
AND P.DataDeletado IS NULL
AND   P.TipoID = 20
AND   P.SituacaoID < 9
)

SELECT 
 P.PessoaID
,P.NomeCompleto
,P.Telefone
,P.FotoPerfilURL
,P.EnderecoReduzido
,P.EnderecoCompleto
,ISNULL(P.Presencas, 0) AS Presencas
,ISNULL(P.Faltas, 0) AS Faltas
,P.RecebeCesta
,CASE WHEN CE.DataEntrega IS NULL THEN 0 ELSE 1 END AS Entregue
,CE.DataEntrega
,CE.EntregadorID
,PE.NomeCompleto AS Entregador
,P.CestaBasica
,CestaCor
FROM CTE_PESSOAS P WITH(NOLOCK)
LEFT JOIN CestasEntregas CE WITH(NOLOCK) ON CE.PessoaID = P.PessoaID
LEFT JOIN Pessoas PE WITH(NOLOCK) ON PE.PessoaID = CE.EntregadorID
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
            DROP PROCEDURE [dbo].[usp_recebe_cesta_basica];
            """);
        }
    }
}
