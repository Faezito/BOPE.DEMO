using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Z3.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class CR_USP_REL_ATENDIMENTOS : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE [dbo].[sp_rel_atendimentos] 
@Mes INT, 
@Ano INT
AS

--DECLARE @Mes INT = 3, @Ano INT = 2026

;WITH CTE_BASE AS (
SELECT
C.DataAtendimento
,C.Genero
,CASE WHEN Genero = 'M' THEN 'Masculino' WHEN C.Genero = 'F' THEN 'Feminino' ELSE 'Não Informado' END AS GeneroTxt
,C.DataNascimento
,(YEAR(GETDATE()) - YEAR(C.DataNascimento)) AS Idade
,C.EspecialidadeID
,E.Descricao AS Especialidade
,C.AreaID
,A.Descricao AS Area
,C.SituacaoID
,CASE 
	WHEN C.SituacaoID = 'R' THEN 'Reservado'
	WHEN C.SituacaoID = 'C' THEN 'Confirmado'
	WHEN C.SituacaoID = 'E' THEN 'Excluido'
	WHEN C.SituacaoID = 'F' THEN 'Finalizado'
	WHEN C.SituacaoID = 'A' THEN 'Ausente'
	WHEN C.SituacaoID = 'J' THEN 'Justificado'
END AS Situacao
,CASE 
	WHEN C.SituacaoID = 'R' THEN 'info'
	WHEN C.SituacaoID = 'C' THEN 'primary'
	WHEN C.SituacaoID = 'E' THEN 'secondary'
	WHEN C.SituacaoID = 'F' THEN 'success'
	WHEN C.SituacaoID = 'A' THEN 'danger'
	WHEN C.SituacaoID = 'J' THEN 'warning'
END AS SituacaoCor
FROM atendimentos.Consultas C
INNER JOIN atendimentos.Especializacoes E ON E.ID = C.EspecialidadeID
INNER JOIN atendimentos.Areas A ON A.ID = C.AreaID
WHERE MONTH(DataAtendimento) = @Mes
AND   YEAR(DataAtendimento) = @Ano
)

SELECT 
DataAtendimento
,Genero
,GeneroTxt
,DataNascimento
,Idade
,CASE
	WHEN Idade BETWEEN 0 AND 3 THEN 'Bebê'
	WHEN Idade BETWEEN 4 AND 12 THEN 'Criança'
	WHEN Idade BETWEEN 13 AND 18 THEN 'Adolescente'
	WHEN Idade BETWEEN 19 AND 39 THEN 'Jovem-adulto'
	WHEN Idade BETWEEN 40 AND 59 THEN 'Adulto'
	WHEN Idade BETWEEN 60 AND 80 THEN 'Idoso'
	WHEN Idade >= 80 THEN 'Ancião'
	ELSE 'Não informado'
	END AS EtapaVida
,CASE
	WHEN Idade BETWEEN 0 AND 3 THEN '0 a 3 anos'
	WHEN Idade BETWEEN 4 AND 12 THEN '4 a 12 anos'
	WHEN Idade BETWEEN 13 AND 18 THEN '13 a 18 anos'
	WHEN Idade BETWEEN 19 AND 39 THEN '19 a 39 anos'
	WHEN Idade BETWEEN 40 AND 59 THEN '40 a 59 anos'
	WHEN Idade BETWEEN 60 AND 80 THEN '60 a 80 anos'
	WHEN Idade >= 80 THEN '80+'
	ELSE 'Não informado'
	END AS FaixaEtaria
,EspecialidadeID
,Especialidade
,AreaID
,Area
,SituacaoID
,Situacao
,SituacaoCor
FROM CTE_BASE
ORDER BY Idade DESC
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
			migrationBuilder.Sql("DROP PROCEDURE [dbo].[sp_rel_atendimentos]");
        }
    }
}
