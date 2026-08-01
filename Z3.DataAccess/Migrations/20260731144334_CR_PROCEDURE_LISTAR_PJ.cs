using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Z3.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class CR_PROCEDURE_LISTAR_PJ : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE [dbo].[usp_listar_pessoas_juridicas] 
@PessoaJuridicaID INT, 
@PessoaID INT, 
@NomeFantasia VARCHAR(MAX), 
@AreaID INT, 
@EspecializacaoID INT, 
@Ativo BIT

AS
BEGIN

--DECLARE @PessoaJuridicaID INT = NULL
--DECLARE @PessoaID INT = NULL
--DECLARE @NomeFantasia VARCHAR(MAX) = NULL
--DECLARE @AreaID INT = NULL
--DECLARE @EspecializacaoID INT = NULL
--DECLARE @Ativo BIT = 1

SELECT DISTINCT PJ.PessoaJuridicaID
      ,PE.EspecializacaoID AS EspecialidadeID
      ,E.Descricao AS Especialidade
      ,PJ.NomeFantasia
      ,PJ.NomeEmpresarial AS RazaoSocial
      ,PJ.Registro
      ,PJ.CNPJ
      ,PJ.Telefone
      ,PJ.Email
      ,PJ.AreaID
      ,A.Descricao AS Area
      ,Endereco
      ,Bairro
      ,Cidade
      ,Estado
      ,UF
      ,Regiao
      ,CEP
      ,CONCAT(Endereco,', ', Bairro) AS EnderecoReduzido
      ,CONCAT(Endereco,', ' ,Bairro,', ', Cidade,' - ', Estado) AS EnderecoCompleto
      ,PJ.Ativo
      ,CASE WHEN PJ.Ativo = 1 THEN 'Ativo' ELSE 'Inativo' END AS Situacao
      ,CASE WHEN PJ.Ativo = 1 THEN 'text-success' WHEN PJ.Ativo = 0 THEN 'text-danger' ELSE 'text-secondary' END AS SituacaoCor
      ,PJ.DataAlteracao
      ,PJ.UsuarioLogado
      ,PJ.DataDeletado
  FROM [dbo].[PessoasJuridicas] PJ
  LEFT JOIN atendimentos.Areas A ON A.ID = PJ.AreaID
  LEFT JOIN atendimentos.PessoasEspecialidades PE ON PE.PessoaID = PJ.PessoaJuridicaID
  LEFT JOIN atendimentos.Especializacoes E ON E.ID = PE.EspecializacaoID
WHERE DataDeletado IS NULL
AND   (@PessoaJuridicaID IS NULL OR PJ.PessoaJuridicaID = @PessoaJuridicaID)
AND   (@NomeFantasia IS NULL OR PJ.NomeFantasia LIKE '%' + @NomeFantasia + '%')
AND   (@AreaID IS NULL OR PJ.AreaID = @AreaID)
AND   (@Ativo IS NULL OR PJ.Ativo = @Ativo)

END
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
            DROP PROCEDURE [dbo].[usp_listar_pessoas_juridicas];
            """);
        }
    }
}
