using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Z3.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class ALT_EVENTOS_ADD_COLUNAS_DE_APURACAO : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UsuarioLogadoString",
                table: "Setores");

            migrationBuilder.AddColumn<DateTime>(
                name: "DataAlteracao",
                table: "Eventos",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataCriacao",
                table: "Eventos",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataDeletado",
                table: "Eventos",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UsuarioLogado",
                table: "Eventos",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DataAlteracao",
                table: "Eventos");

            migrationBuilder.DropColumn(
                name: "DataCriacao",
                table: "Eventos");

            migrationBuilder.DropColumn(
                name: "DataDeletado",
                table: "Eventos");

            migrationBuilder.DropColumn(
                name: "UsuarioLogado",
                table: "Eventos");

            migrationBuilder.AddColumn<string>(
                name: "UsuarioLogadoString",
                table: "Setores",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
