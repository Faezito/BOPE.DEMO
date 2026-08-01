using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Z3.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class CR_PROC_REL_INTERESSADOS : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE OR ALTER procedure [dbo].[usp_rel_interessados]
as


-- Contagem
DECLARE @QtdInteressados INT;
DECLARE @QtdDesinteressados INT;
DECLARE @QtdTotalPessoas INT;

SELECT @QtdInteressados = COUNT(*) FROM interessado.PessoasInteressadas WHERE Interessado = 1
SELECT @QtdDesinteressados = COUNT(*) FROM interessado.PessoasInteressadas WHERE Interessado = 0
SELECT @QtdTotalPessoas = COUNT(*) FROM interessado.PessoasInteressadas
SELECT
@QtdInteressados AS Interessados,
@QtdDesinteressados  AS Desinteressados,
@QtdTotalPessoas AS TotalPessoas


-- Por bairro
SELECT 
Bairro,
SUM(CASE WHEN Interessado = 1 THEN 1 ELSE 0 END) AS Interessados,
COUNT(*) AS Total
FROM interessado.PessoasInteressadas
GROUP BY Bairro

-- Por pesquisador
SELECT 
ProfessorID,
SUM(CASE WHEN Interessado = 1 THEN 1 ELSE 0 END) AS Interessados,
COUNT(*) AS Total
FROM interessado.PessoasInteressadas
GROUP BY ProfessorID

-- Por projeto
SELECT 
ProjetoIndicacaoID,
SUM(CASE WHEN Interessado = 1 THEN 1 ELSE 0 END) AS Interessados,
COUNT(*) AS Total
FROM interessado.PessoasInteressadas
GROUP BY ProjetoIndicacaoID

-- Por gênero
SELECT 
Genero,
SUM(CASE WHEN Interessado = 1 THEN 1 ELSE 0 END) AS Interessados,
COUNT(*) AS Total
FROM interessado.PessoasInteressadas
GROUP BY Genero

-- Por faixa etaria
;WITH CTE_IDADES AS (
SELECT PessoaID, Genero, YEAR(GETDATE()) - YEAR(DataNascimento) AS Idade FROM interessado.PessoasInteressadas
), CTE_FAIXAS AS 
(
SELECT 
PessoaID,
CASE 
	WHEN Idade < 20 THEN 'Jovem'
	WHEN Idade BETWEEN 20 AND 50 THEN 'Adulto'
	WHEN Idade > 51 THEN 'Idoso'
	END AS FaixaEtaria
FROM CTE_IDADES
)
SELECT
	SUM(CASE WHEN FaixaEtaria = 'Jovem' THEN 1 ELSE 0 END) AS Jovem,
	SUM(CASE WHEN FaixaEtaria = 'Adulto' THEN 1 ELSE 0 END) AS Adulto,
	SUM(CASE WHEN FaixaEtaria = 'Idoso' THEN 1 ELSE 0 END) AS Idoso
	FROM CTE_FAIXAS
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE usp_rel_interessados");
        }
    }
}
