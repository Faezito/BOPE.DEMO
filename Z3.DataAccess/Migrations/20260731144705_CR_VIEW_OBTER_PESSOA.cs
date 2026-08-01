using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Z3.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class CR_VIEW_OBTER_PESSOA : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE [dbo].[usp_obter_pessoa] 
@PessoaID INT, 
@Login VARCHAR(MAX)

AS
BEGIN
--DECLARE @PessoaID INT = NULL,
--        @Login VARCHAR(MAX) = 'admin'

SELECT P.PessoaID
      ,[NomeCompleto]
      ,[Usuario]
      ,[Email]
      ,[Senha]
      ,[CPF]
      ,[Telefone]
      ,CASE 
            WHEN Genero = 'M' THEN 'Masculino'
            WHEN Genero = 'F' THEN 'Feminino'
            ELSE 'Outro'
        END AS Genero
      ,[Tipo]
      ,P.TipoID
      ,[DataNascimento]
      ,PE.PessoaID
      ,E.Rua
      ,E.Numero
      ,E.Bairro
      ,E.Cidade
      ,E.Estado
      ,E.UF
      ,CASE 
          WHEN E.Complemento IS NOT NULL THEN (E.Rua + ', ' + E.Numero + ', ' + E.Complemento + ', ' + E.Bairro + ', ' + E.Cidade + ', ' + E.UF) 
          ELSE (E.Rua + ', ' + E.Numero + ', ' + E.Bairro + ', ' + E.Cidade + ' - ' + E.UF) 
      END
      AS EnderecoCompleto
      ,CASE 
          WHEN E.Complemento IS NOT NULL THEN (E.Rua + ', ' + E.Numero + ', ' + E.Complemento + ', ' + E.Bairro) 
          ELSE (E.Rua + ', ' + E.Numero + ', ' + E.Bairro) 
      END
      AS EnderecoReduzido
      ,(E.Rua + ', ' + E.Numero + ', ' + E.Bairro + ', ' + E.Cidade + ' - ' + E.UF) AS EnderecoEncoded
      ,[DataAlteracao]
      ,[UsuarioLogado]
      ,[FotoPerfilURL]
      ,[FotoPerfilPublicID]
      ,SituacaoID
      ,PS.Descricao AS Situacao
      ,PS.Cor AS SituacaoCor
      ,P.SenhaTemporaria
      ,P.EstudaEmCasa
      ,P.EstudaRemoto
      ,P.CestaBasica
      ,P.StatusCivilID
      ,SC.Descricao AS StatusCivil
      ,P.EstudoID
FROM [dbo].[Pessoas] P WITH(NOLOCK)
LEFT JOIN UsuariosTipos T WITH(NOLOCK) ON T.ID = P.TipoID
INNER JOIN PessoasEnderecos PE WITH(NOLOCK) ON PE.PessoaID = P.PessoaID
INNER JOIN Enderecos E WITH(NOLOCK) ON PE.EnderecoID = E.ID
LEFT JOIN PessoasSituacoes PS ON P.SituacaoID = PS.ID
LEFT JOIN StatusCivis SC ON SC.ID = P.StatusCivilID
WHERE DataDeletado IS NULL
AND PE.TipoID = 1
AND (@PessoaID IS NULL OR P.PessoaID = @PessoaID)
AND ((Usuario = @Login)
OR (Email = @Login)
OR (CPF = @Login)
)

END
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
            DROP PROCEDURE [dbo].[usp_obter_pessoa];
            """);
        }
    }
}
