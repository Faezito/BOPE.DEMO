using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Z3.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class CR_PROCEDURE_REL_ALUNOS : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE[dbo].[usp_rel_alunos] AS

; WITH CTE_PESSOAS AS (
SELECT 
P.PessoaID,
P.NomeCompleto,
P.Genero,
CASE WHEN P.Genero = 'M' THEN 'Masculino' WHEN P.Genero = 'F' THEN 'Feminino' ELSE 'Não Informado' END AS GeneroTxt,
P.DataNascimento,
(YEAR(GETDATE()) - YEAR(P.DataNascimento)) AS Idade,
P.DataCriacao,
P.DataAlteracao,
P.SituacaoID,
PS.Descricao AS Situacao,
ISNULL(PS.Cor, 'text-dark') AS SituacaoCor,
ISNULL(P.ProjetoIndicacaoID, 0) ProjetoIndicacaoID,
ISNULL(PR.Descricao, 'Não informado') AS ProjetoIndicacaoNome,
P.EstudoID,
E.Descricao AS Estudo,
ISNULL(P.CestaBasica, 0) AS CestaBasica,
SC.Descricao AS StatusCivil,
P.EstudaEmCasa,
CASE WHEN P.EstudaEmCasa = 1 THEN 'SIM' ELSE 'NÃO' END AS EstudaEmCasaTxt,
EN.Bairro
FROM Pessoas P
INNER JOIN PessoasSituacoes PS ON PS.ID = P.SituacaoID
INNER JOIN StatusCivis SC ON SC.ID = P.StatusCivilID
INNER JOIN Estudos E ON E.ESTUDOID = P.EstudoID
LEFT JOIN Projetos PR ON PR.PROJETOID = P.ProjetoIndicacaoID
LEFT JOIN PessoasEnderecos PE ON PE.PessoaID = P.PessoaID AND PE.TipoID = 1
LEFT JOIN Enderecos EN ON EN.ID = PE.EnderecoID
WHERE P.TipoID = 20 
AND P.DataDeletado IS NULL
)
SELECT
PessoaID,
NomeCompleto,
Genero,
GeneroTxt,
DataNascimento,
DataAlteracao,
Idade,
CASE
	WHEN Idade BETWEEN 0 AND 3 THEN 'Bebê'
	WHEN Idade BETWEEN 4 AND 12 THEN 'Criança'
	WHEN Idade BETWEEN 13 AND 18 THEN 'Adolescente'
	WHEN Idade BETWEEN 19 AND 39 THEN 'Jovem-adulto'
	WHEN Idade BETWEEN 40 AND 59 THEN 'Adulto'
	WHEN Idade BETWEEN 60 AND 80 THEN 'Idoso'
	WHEN Idade >= 80 THEN 'Ancião'
	ELSE 'Não informado'
	END AS EtapaVida,
CASE
	WHEN Idade BETWEEN 0 AND 3 THEN '0 a 3 anos'
	WHEN Idade BETWEEN 4 AND 12 THEN '4 a 12 anos'
	WHEN Idade BETWEEN 13 AND 18 THEN '13 a 18 anos'
	WHEN Idade BETWEEN 19 AND 39 THEN '19 a 39 anos'
	WHEN Idade BETWEEN 40 AND 59 THEN '40 a 59 anos'
	WHEN Idade BETWEEN 60 AND 80 THEN '60 a 80 anos'
	WHEN Idade >= 80 THEN '80+'
	ELSE 'Não informado'
	END AS FaixaEtaria,
DataCriacao,
SituacaoID,
Situacao,
SituacaoCor,
ProjetoIndicacaoID,
ProjetoIndicacaoNome,
EstudoID,
Estudo,
CestaBasica,
StatusCivil,
EstudaEmCasa,
EstudaEmCasaTxt,
Bairro
FROM CTE_PESSOAS
ORDER BY Idade DESC

");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
            DROP PROCEDURE [dbo].[usp_rel_alunos];
            """);
        }
    }
}

