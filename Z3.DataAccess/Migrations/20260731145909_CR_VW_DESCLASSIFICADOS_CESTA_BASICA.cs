using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Z3.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class CR_VW_DESCLASSIFICADOS_CESTA_BASICA : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE VIEW [dbo].[vw_desclassificados_prog_cesta_basica]
AS

SELECT 
P.PessoaID,
P.NomeCompleto,
PR.Faltas,
(EN.Rua + ', ' + EN.Numero + ', ' + EN.Bairro) AS EnderecoReduzido,
(EN.Rua + ', ' + EN.Numero + ', ' + EN.Bairro + ', ' + EN.Cidade + ', ' + EN.Estado) AS EnderecoCompleto,
P.Telefone,
P.CestaBasica
FROM Presencas PR
INNER JOIN Pessoas P ON P.PessoaID = PR.PessoaID
LEFT JOIN PessoasEnderecos PE ON PE.PessoaID = P.PessoaID AND PE.TipoID = 1
LEFT JOIN Enderecos EN ON EN.ID = PE.EnderecoID
WHERE PR.DataDesclassificado IS NOT NULL
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
            DROP VIEW [dbo].[vw_desclassificados_prog_cesta_basica];
            """);
        }
    }
}
