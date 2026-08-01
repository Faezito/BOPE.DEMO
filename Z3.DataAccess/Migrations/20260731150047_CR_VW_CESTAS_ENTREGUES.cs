using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Z3.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class CR_VW_CESTAS_ENTREGUES : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE VIEW [dbo].[vw_listar_cestas_entregas]
AS

SELECT 
PR.Id,
PR.PessoaId,
PE.NomeCompleto,
PE.Telefone,
(EN.Rua + ', ' + EN.Numero + ', ' + EN.Bairro) AS EnderecoReduzido,
(EN.Rua + ', ' + EN.Numero + ', ' + EN.Bairro + ', ' + EN.Cidade + ', ' + EN.Estado) AS EnderecoCompleto,
PR.Presencas,
PR.Faltas,
PR.DataAlteracao,
CASE 
	WHEN Presencas >= 4 THEN 'success' 
	WHEN (Presencas < 4 AND Faltas < 3) THEN 'secondary' 
	WHEN Faltas >= 3 THEN 'danger'
	ELSE 'secondary'
	END AS CestaCor,
PE.CestaBasica
FROM Presencas PR WITH(NOLOCK)
INNER JOIN Pessoas PE WITH(NOLOCK) ON PE.PessoaID = PR.PessoaId AND PE.DataDeletado IS NULL AND PE.CestaBasica = 1 AND PE.TipoID = 20 AND PE.SituacaoID < 9
LEFT JOIN PessoasEnderecos PEN WITH(NOLOCK) ON PEN.PessoaID = PR.PessoaId AND PEN.TipoID = 1
LEFT JOIN Enderecos EN WITH(NOLOCK) ON EN.ID = PEN.EnderecoID
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
            DROP VIEW [dbo].[vw_listar_cestas_entregas];
            """);
        }
    }
}
