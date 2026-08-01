using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Z3.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class CR_VW_REL_CESTAS_ENTREGUES : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE VIEW [dbo].[vw_rel_cestas_entregues]
as

SELECT 
CestaID,
MONTH(DataEntrega) AS Mes,
COUNT(*) AS QtdEntregue
FROM CestasEntregas
GROUP BY CestaID, MONTH(DataEntrega)
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
            DROP VIEW [dbo].[vw_rel_cestas_entregues];
            """);
        }
    }
}
