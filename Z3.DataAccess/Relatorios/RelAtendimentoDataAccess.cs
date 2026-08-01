using Z1.Model.Relatorios;
using Z3.DataAccess.Database;

namespace Z3.DataAccess.Relatorios
{
    public interface IRelAtendimentoDataAccess
    {
        Task<List<RelAtendimentoModel>> Listar(int mes, int ano);
    }

    public class RelAtendimentoDataAccess : IRelAtendimentoDataAccess
    {
        private readonly IDapper _dapper;
        public RelAtendimentoDataAccess(IDapper dapper)
        {
            _dapper = dapper;
        }

        public async Task<List<RelAtendimentoModel>> Listar(int mes, int ano)
        {
            try
            {
                string sql = @"sp_rel_atendimentos";
                var obj = new { Mes = mes, Ano = ano };
                return await _dapper.QueryAsync<RelAtendimentoModel>(sql: sql, commandType: System.Data.CommandType.StoredProcedure, param: obj);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
