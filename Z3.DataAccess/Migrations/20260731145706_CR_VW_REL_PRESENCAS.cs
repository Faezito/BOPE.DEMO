using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Z3.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class CR_VW_REL_PRESENCAS : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE VIEW vw_rel_presencas
AS

SELECT 
MONTH(DataEstudo) AS Mes,
SUM(CASE WHEN Presente = 1 THEN 1 ELSE 0 END) AS Presencas,
SUM(CASE WHEN Presente = 0 THEN 1 ELSE 0 END) AS Ausencas
FROM Chamada
WHERE Deletado IS NULL
GROUP BY MONTH(DataEstudo)
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
DROP VIEW vw_rel_presencas
");
        }
    }
}
