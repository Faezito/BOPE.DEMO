using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Z3.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class CREATE_VIEW_LISTA_INTERESSADOS : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                @"
CREATE VIEW VW_Interessados
    AS
    SELECT P.[PessoaID]
          ,P.[NomeCompleto]
          ,P.Usuario
          ,P.[Email]
          ,P.[Telefone]
          ,P.[Genero]
          ,CASE WHEN P.Genero = 'M' THEN 'Masculino' ELSE 'Feminino' END AS GeneroTxt
          ,P.[DataNascimento]
          ,P.[DataCriacao]
          ,P.[UsuarioLogado]
          ,P.[FotoPerfilURL]
          ,P.[FotoPerfilPublicID]
          ,P.[ProjetoIndicacaoID]
          ,PR.Descricao AS Projeto
          ,P.[EstudoID]
          ,E.Descricao AS EstudoBiblico
          ,[Interessado]
          ,ProfessorID
          ,P.StatusCivilID
          ,SC.Descricao AS StatusCivil
          ,PE.NomeCompleto AS Professor
          ,CASE WHEN [Interessado] = 1 THEN 'Interessado' ELSE 'Não interessado' END AS InteressadoTxt
      FROM [interessado].[PessoasInteressadas] P
      LEFT JOIN Pessoas PE ON PE.PessoaID = P.ProfessorID
      LEFT JOIN Estudos E ON E.ESTUDOID = P.EstudoID
      LEFT JOIN Projetos PR ON PR.PROJETOID = P.ProjetoIndicacaoID
      LEFT JOIN StatusCivis SC ON SC.ID = P.StatusCivilID
    WHERE Deletado IS NULL
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW VW_Interessados");
        }
    }
}
