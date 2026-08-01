using Z1.Model;
using Z1.Model.Relatorios;
using Z3.DataAccess.Database;

namespace Z3.DataAccess.Relatorios
{
    public interface IRelAlunosDataAccess
    {
        Task<List<AlunoRelModel>> ListarAlunos();

    }

    public class RelAlunosDataAccess : IRelAlunosDataAccess
    {
        private readonly IDapper _db;
        public RelAlunosDataAccess(IDapper db)
        {
            _db = db;
        }

        public async Task<List<AlunoRelModel>> ListarAlunos()
        {
            try
            {
                string sql = @"usp_rel_alunos";

                return await _db.QueryAsync<AlunoRelModel>(sql: sql, commandType: System.Data.CommandType.StoredProcedure);
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
