using Microsoft.Data.SqlClient;
using System.Data;
using Z1.Model;
using Z3.DataAccess.Database;

namespace Z3.DataAccess
{
    public interface IInteressadoDataAccess
    {
        Task<List<InteressadoModel>> ListarInteressados(UsuarioRQModel model);
        Task<int?> Adicionar(InteressadoModel model);
        Task Deletar(int id, string? bairro);
        Task<EnderecoModel> ObterEndereco(int pessoaId);
        Task<int?> InserirEndereco(EnderecoModel model);
        Task DeletarEndereco(int pessoaId);
        Task<List<EnderecoModel>> ListarEnderecos();
    }

    public class InteressadoDataAccess(IDapper dapper) : IInteressadoDataAccess
    {
        private readonly IDapper _dapper = dapper;

        public async Task<List<InteressadoModel>> ListarInteressados(UsuarioRQModel model)
        {
            try
            {
                string sql = @"
SELECT * FROM VW_Interessados 
WHERE(@nome IS NULL OR NomeCompleto LIKE @nome + '%')
AND(@id IS NULL OR PessoaID = @id)
";

                var obj = new
                {
                    nome = model.NomeCompleto,
                    id = model.PessoaID
                };

                return await _dapper.QueryAsync<InteressadoModel>(sql: sql, commandType: CommandType.Text, param: obj);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<int?> Adicionar(InteressadoModel model)
        {
            try
            {
                string sql = @"
INSERT INTO [interessado].[PessoasInteressadas]
           ([NomeCompleto]
           ,[Email]
           ,[CPF]
           ,[Telefone]
           ,[Genero]
           ,[DataNascimento]
           ,[DataCriacao]
           ,[UsuarioLogado]
           ,[FotoPerfilURL]
           ,[FotoPerfilPublicID]
           ,[ProjetoIndicacaoID]
           ,[EstudoID]
           ,[Interessado]
           ,ProfessorID
           ,Usuario
           ,StatusCivilID
)
    OUTPUT INSERTED.PessoaID
    VALUES
        (
            @NomeCompleto
           ,@Email
           ,@CPF
           ,@Telefone
           ,@Genero
           ,@DataNascimento
           ,@DataCriacao
           ,@UsuarioLogado
           ,@FotoPerfilURL
           ,@FotoPerfilPublicID
           ,@ProjetoIndicacaoID
           ,@EstudoID
           ,@Interessado
           ,@ProfessorID
           ,@Usuario
           ,@StatusCivilID
        )
";
                return await _dapper.ExecuteAsync(sql: sql, commandType: System.Data.CommandType.Text, param: model);
            }
            catch (SqlException ex)
            {
                TratarErrosSQL.TratarErroUnique(ex);
                throw;
            }
        }

        public async Task Deletar(int id, string? bairro)
        {
            try
            {
                string sql = @"
UPDATE [interessado].[PessoasInteressadas] 
SET 
Email = null
,CPF = null
,Telefone = null
,FotoPerfilURL = null
,FotoPerfilPublicID = null
,Usuario = null
,Deletado = '*'
,DataDeletado = DATEADD(HOUR, -5, GETDATE())
WHERE PessoaID = @id";

                await _dapper.ExecuteAsync(sql: sql, commandType: System.Data.CommandType.Text, param: new { id = id });
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<EnderecoModel> ObterEndereco(int pessoaId)
        {
            try
            {
                string sql = @"
SELECT [ID]
      ,PessoaID
      ,[CEP]
      ,[Numero]
      ,[Rua]
      ,[Bairro]
      ,[Cidade]
      ,[UF]
      ,[Estado]
      ,[Pais]
      ,[Complemento]
      ,[Regiao]
      ,[Referencia]
  FROM  [interessado].[Enderecos] E WITH(NOLOCK)
  WHERE PessoaID = @pessoaId
  ORDER BY ID
";

                var ret = await _dapper.QueryFirstOrDefaultAsync<EnderecoModel>(sql: sql, param: new { pessoaId = pessoaId }, commandType: CommandType.Text);
                return ret;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<List<EnderecoModel>> ListarEnderecos()
        {
            try
            {
                string sql = @"
SELECT [ID]
      ,PessoaID
      ,[CEP]
      ,[Numero]
      ,[Rua]
      ,[Bairro]
      ,[Cidade]
      ,[UF]
      ,[Estado]
      ,[Pais]
      ,[Complemento]
      ,[Regiao]
      ,[Referencia]
  FROM  [interessado].[Enderecos] E WITH(NOLOCK)
";

                var ret = await _dapper.QueryAsync<EnderecoModel>(sql: sql, commandType: CommandType.Text);
                return ret;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> InserirEndereco(EnderecoModel model)
        {
            try
            {
                string sql = @"
INSERT INTO [interessado].[Enderecos] (
PessoaID
,[CEP]
,[Numero]
,[Rua]
,[Bairro]
,[Cidade]
,[UF]
,[Estado]
,[Pais]
,[Complemento]
,[Regiao]
,[Referencia]
)
OUTPUT INSERTED.ID
VALUES (
@PessoaID
,@CEP
,@Numero
,@Rua
,@Bairro
,@Cidade
,@UF
,@Estado
,'Brasil'
,@Complemento
,@Regiao
,@Referencia
)
";
                return await _dapper.ExecuteAsync(sql: sql, param: model, commandType: CommandType.Text);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task DeletarEndereco(int pessoaId)
        {
            try
            {
                string sql = @"UPDATE [interessado].[Enderecos] SET DataDeletado = DATEADD(HOUR, -5, GETDATE()) WHERE PessoaID = @pessoaId";
                await _dapper.ExecuteAsync(sql: sql, param: new { pessoaId = pessoaId }, commandType: CommandType.Text);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
